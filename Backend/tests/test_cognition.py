import asyncio
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
import httpx
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.dialogue import Visitor, respond
from Backend.everling.persistence import Store
from Backend.everling.simulation import State, step, choose


class Cognition(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.path = Path(tmp.name)/"life.db"
        db = Store(self.path)
        for i in range(8):
            state = db.state.model_copy(deep=True)
            db.commit(state,step(state))
        db.db.dispose()

    def test_recall_after_restart(self):
        with TestClient(create(self.path)) as c:
            for message in ("My name is Fern","I like rain"):
                self.assertEqual(c.post("/v1/chat",json=dict(message=message)).status_code,200)
        with TestClient(create(self.path)) as c:
            reply=c.post("/v1/chat",json=dict(message="Hello")).json()
            self.assertIn("Fern",reply["reply"])
            self.assertIn("rain",reply["reply"])
            self.assertEqual(reply["source"],"Offline")
            for i in range(10):
                c.post("/v1/chat",json=dict(message="Thanks friend"))
            who=c.get("/v1/mind").json()["visitor"]
            self.assertEqual(len(who["recent"]),8)
            self.assertEqual(who["visits"],13)
            self.assertGreater(who["trust"],.25)
            self.assertEqual(who["name"],"Fern")

    def test_chat_boundary(self):
        with TestClient(create(self.path)) as c:
            for payload in [dict(message=" "),dict(message="x"*401),dict(message="hi",action="eat")]:
                self.assertEqual(c.post("/v1/chat",json=payload).status_code,422)
            self.assertEqual(c.post("/v1/model",json=dict(model="bad model")).status_code,422)
            self.assertEqual(c.post("/v1/model",json=dict(model="local:1b")).status_code,200)
        with TestClient(create(self.path)) as c:
            self.assertEqual(c.get("/v1/mind").json()["visitor"]["model"],"local:1b")

    def test_local_provider(self):
        for content,source in [({"reply":"Hi!"},"Ollama"),({"reply":"Hi","action":"eat"},"Offline")]:
            def handler(request):
                self.assertEqual(str(request.url),"http://127.0.0.1:11434/api/chat")
                self.assertFalse(json.loads(request.content)["stream"])
                return httpx.Response(200,json={"message":{"content":json.dumps(content)}})
            v=Visitor(model="local")
            s=State(action="explore")
            reply=asyncio.run(respond(s,v,"hello",httpx.MockTransport(handler)))
            self.assertEqual(reply[1],source)
            self.assertEqual(s.action,"explore")

    def test_growth(self):
        s=State(seed=73)
        for _ in range(12000):
            step(s)
        self.assertEqual(len(s.mind.episodes),12)
        self.assertTrue(s.mind.reflection)
        self.assertGreater(s.mind.ambitions_met,1)
        self.assertGreater(len(s.mind.discoveries),3)
        self.assertTrue(any(value>0 for value in s.mind.preferences.values()))
        self.assertEqual(State.model_validate_json(s.model_dump_json()).mind,s.mind)

    def test_social_effect_applied_once(self):
        from Backend.everling.cognition import acknowledge
        s=State(action="sing")
        v=Visitor(visits=1)
        before=s.needs.copy()
        acknowledge(s,v)
        self.assertLess(s.needs["loneliness"],before["loneliness"])
        self.assertGreater(s.needs["social"],before["social"])
        saved=State.model_validate_json(s.model_dump_json())
        acknowledge(saved,v)
        self.assertEqual(saved.needs,s.needs)

    def test_qwen_context_and_followup(self):
        from Backend.everling.cognition import Episode
        s = State(action="play",seq=120,name="Luma")
        s.mind.episodes = [Episode(seq=10, activity="drink",place="pond",feeling="peaceful",benefit=.3)]
        s.mind.episodes.extend(Episode(seq=i,activity="sing",place="grove",feeling="curious",benefit=.4)
                               for i in range(100,109))
        v = Visitor(model="qwen3:8b",recent=[dict(message="I like rain.",reply="Me too!")])
        def handler(request):
            data = json.loads(request.content)
            self.assertIs(data["think"],False)
            self.assertEqual(data["options"]["num_ctx"],4096)
            messages = data["messages"]
            self.assertEqual(messages[-1]["content"],"What about the pond?")
            self.assertEqual(messages[-2]["role"],"assistant")
            self.assertEqual(messages[-3]["content"],"I like rain.")
            self.assertIn("pond",messages[0]["content"])
            self.assertIn("playing at the clearing",messages[0]["content"])
            return httpx.Response(200,json={"message":{"content":'{"reply":"A nice drink!"}'}})
        reply=asyncio.run(respond(s,v,"What about the pond?",httpx.MockTransport(handler)))
        self.assertEqual(reply,("A nice drink!","Ollama"))
