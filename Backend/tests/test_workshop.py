import asyncio
import json
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
import httpx
from Backend.everling.dialogue import inspiration
from Backend.everling.simulation import State,step
from Backend.everling.persistence import Store
from Backend.everling.workshop import ROADS, segment, RADII, furniture
from Backend.everling.navigation import plan, walk


class WorkshopTests(unittest.TestCase):
    def test_move_restart_and_use(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            db=Store(path)
            s=State(seed=73,identity=db.state.identity)
            for _ in range(9000):
                step(s)
                if s.action=="arrange" and s.route: break
            self.assertEqual(s.action,"arrange")
            p=s.home.workshop.target
            self.assertTrue(all(segment(p.x,p.z,a,b)>=RADII[p.kind]+.35 for a,b in ROADS))
            db.commit(s,False)
            db.db.dispose()
            db=Store(path)
            s=db.state.model_copy(deep=True)
            db.db.dispose()
            self.assertEqual(s.home.workshop.cargo,p.kind)
            for _ in range(120):
                step(s)
                if not s.home.workshop.cargo: break
            self.assertEqual(furniture(s.home.workshop,p.kind),p)
            s.action={"bed":"sleep","bench":"rest","piano":"compose","desk":"write"}[p.kind]
            plan(s)
            while s.route: walk(s)
            self.assertEqual(s.destination,p.near)
            if p.kind=="bed": self.assertEqual((s.x,s.z),(p.x,p.z))

    def test_construction_and_terrain(self):
        s=State(seed=73)
        resumed=False
        for _ in range(18000):
            step(s)
            if s.action=="assemble" and s.remaining==2:
                self.assertGreater(s.island.wood,0)
                s=State.model_validate_json(s.model_dump_json())
                resumed=True
        w=s.home.workshop
        self.assertTrue(resumed)
        self.assertEqual(sum(w.batches),len(w.parts)+len(w.pending) if s.action!="design" else len(w.parts))
        self.assertTrue(any(p.height<0 for p in w.earth))
        self.assertTrue(any(p.height>0 for p in w.earth))
        self.assertTrue({"post","rail"}<={p.kind for p in w.parts})
        self.assertGreater(len(w.requests),1)
        self.assertEqual(len(w.requests),len(set(w.requests)))
        self.assertEqual(w,State.model_validate_json(s.model_dump_json()).home.workshop)

    def test_wish_needs_a_real_outcome(self):
        from Backend.everling.homestead import change
        from Backend.everling.wishes import wish,clean_board
        from Backend.everling.workshop import reflect
        s=State(seed=73,seq=100,action="decorate",destination="mural")
        h=s.home
        w=h.workshop
        w.requests=[wish("boat"),wish("art"),wish("chimes")]
        h.painting=50
        change(s)
        change(s)
        self.assertIn(wish("art"),w.requests)
        self.assertFalse(w.fulfilled)
        s.purse.owned.append("art")
        h.painting=90
        s.seq+=1
        change(s)
        self.assertEqual((h.companion_picture,h.mural),(50,90))
        self.assertEqual(w.fulfilled,{"art":101})
        self.assertEqual(w.requests,[wish("boat"),wish("chimes")])
        self.assertIn("wish came true",h.surprise)
        self.assertEqual(clean_board([wish("art")]+w.requests,w.fulfilled),w.requests)
        w.requests.append(wish("art"))
        restored=State.model_validate_json(s.model_dump_json())
        restored.seq+=2000
        reflect(restored)
        board=restored.home.workshop
        self.assertNotIn(wish("art"),board.requests)
        self.assertFalse(board.fulfill("art",restored.seq))
        self.assertEqual(board.fulfilled["art"],101)

    def test_delayed_model_wish_and_different_wording(self):
        from Backend.everling.wishes import wish
        from Backend.everling.homestead import record
        s=State(seed=73,seq=55)
        w=s.home.workshop
        w.requests=["I wish I could sail a little boat out to the sunset.",wish("rain")]
        record(s,"I made a plan to sail.")
        self.assertEqual(len(w.requests),2)
        record(s,"I sailed beyond the shore.",fulfills="boat")
        self.assertEqual(w.requests,[wish("rain")])
        def mock(request):
            return httpx.Response(200,json={"message":{"content":json.dumps({"reply":wish("boat")})}})
        self.assertIsNone(asyncio.run(inspiration(s,"qwen3:8b",httpx.MockTransport(mock))))

    def test_old_requests_become_missing_activities(self):
        from Backend.everling.workshop import Workshop
        w=Workshop(requests=["May I have permission?", "Can I move my bed?",
                             "Can I sail a little boat?", "Please let me sail."])
        self.assertEqual(w.requests,["I wish I could sail a little boat beyond the shore."])
        self.assertEqual(Workshop.model_validate_json(w.model_dump_json()),w)

    def test_requests_are_text_only(self):
        s=State(seed=73)
        def draft(text):
            def mock(request):
                self.assertEqual(request.url.host,"127.0.0.1")
                self.assertNotIn("tools",json.loads(request.content))
                return httpx.Response(200,json={"message":{"content":json.dumps({"reply":text})}})
            return asyncio.run(inspiration(s,"qwen3:8b",httpx.MockTransport(mock)))
        wish="I wish I could swing from a tree by the shore."
        self.assertIsNone(draft("Can I have permission to go fishing?"))
        self.assertIsNone(draft("I wish I could get permission to swing."))
        self.assertIsNone(draft("I wish I could move my bed."))
        from Backend.everling.wishes import GAPS,allowed,wish as make_wish,clean_board
        for topic in GAPS:
            self.assertTrue(allowed(make_wish(topic)),topic)
        self.assertEqual(clean_board(["Can I have permission?", "Can I have a swing?"]),[make_wish("swing")])
        self.assertEqual(draft(wish),wish)
        self.assertIsNone(draft("<b>move my bed?</b>"))
        self.assertIsNone(draft("x"*150+"?"))
        self.assertEqual(s.home.workshop.furniture,[])

