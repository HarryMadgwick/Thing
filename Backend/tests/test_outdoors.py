import unittest
from tempfile import TemporaryDirectory
from pathlib import Path
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.persistence import Store
from Backend.everling.simulation import State,utilities
from Backend.everling.navigation import plan,walk,direction
from Backend.everling.island import complete,advance
from Backend.everling.economy import GOODS


class OutdoorTests(unittest.TestCase):
    def test_pond_bridge(self):
        s=State(seq=100)
        s.island.wood=4
        s.action="bridge"
        plan(s)
        for _ in range(140):
            if not s.route:break
            walk(s)
            s=State.model_validate_json(s.model_dump_json())
        self.assertFalse(s.route)
        self.assertEqual(s.section,0)
        self.assertEqual(s.destination,"pond")
        complete(s)
        self.assertEqual((s.island.bridges,s.island.wood),(1,0))
        self.assertIn("bridge",s.home.workshop.fulfilled)
        self.assertFalse({"bridge","map","snow"}&set(GOODS))

    def test_activities(self):
        s=State(seq=100)
        w=s.island
        self.assertNotIn("roll_snow",utilities(s))
        w.season="Winter"
        w.weather="Snow"
        for _ in range(3):
            self.assertIn("roll_snow",utilities(s))
            s.action="roll_snow"
            complete(s)
        self.assertIn("snowman",utilities(s))
        s.action="snowman"
        complete(s)
        self.assertEqual((w.snowballs,w.snowmen),(0,1))
        s.seq=800
        advance(s)
        self.assertEqual(w.snowmen,0)
        s.action="fish"
        s.destination="pier"
        complete(s)
        self.assertEqual(w.fish,0)
        s.purse.owned=["fishing"]
        complete(s)
        self.assertEqual((w.fish,w.food),(1,4))
        s.home.visits={"garden":3,"cottage":9,"pier":4,"grove":1}
        s.home.memories["grove"]=1
        s.action="draw_map"
        complete(s)
        self.assertEqual(w.markers[0],"grove")
        self.assertTrue({"map","fishing","snow"}<=set(s.home.workshop.fulfilled))

    def test_visitor_range_and_cooldown(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            db=Store(path)
            s=db.state.model_copy(deep=True)
            s.seq=50
            s.action="rest"
            db.commit(s,False)
            db.db.dispose()
            with TestClient(create(path,interval=60)) as client:
                def post(**data):
                    return client.post("/v1/visit",json=dict({"section":0,"x":0,"z":0,"action":"hug"},**data)).status_code
                self.assertEqual(post(action="gold"),422)
                self.assertEqual(post(section=1),409)
                self.assertEqual(post(x=6),409)
                self.assertEqual(post(),200)
                self.assertEqual(post(action="wave"),409)
                self.assertLess(client.get("/v1/state").json()["needs"]["loneliness"],s.needs["loneliness"])

    def test_oven_swim_swing_and_telescope(self):
        from Backend.everling.advice import direct
        s=State(seq=100)
        w=s.island
        self.assertFalse({"baking","swim","swing"}&set(GOODS))
        self.assertIn("stars",GOODS)
        # Oven & baking
        self.assertNotIn("bake",utilities(s))
        self.assertNotIn("build_oven",utilities(s))
        w.wood=3
        self.assertIn("build_oven",utilities(s))
        s.action="build_oven"
        complete(s)
        self.assertTrue(w.oven)
        self.assertEqual(w.wood,0)
        self.assertIn("bake",utilities(s))
        s.action="bake"
        complete(s)
        self.assertEqual((w.loaves,w.food),(1,4))
        # Swim (not during snow)
        self.assertIn("swim",utilities(s))
        s.action="swim"
        complete(s)
        self.assertEqual(w.swims,1)
        w.season,w.weather="Winter","Snow"
        self.assertNotIn("swim",utilities(s))
        # Swing
        self.assertIn("swing",utilities(s))
        s.action="swing"
        complete(s)
        self.assertEqual(w.swings,1)
        # Telescope & stargaze
        w.season,w.weather="Spring","Clear"
        w.minute=1200
        self.assertNotIn("stargaze",utilities(s))
        s.purse.owned.append("stars")
        self.assertIn("stargaze",utilities(s))
        s.action="stargaze"
        complete(s)
        self.assertEqual(w.stargazed,1)
        self.assertTrue({"baking","swim","swing","stars"}<=set(s.home.workshop.fulfilled))
        # Advice parsing
        self.assertEqual(direct("build an oven").action,"build_oven")
        self.assertEqual(direct("bake bread").action,"bake")
        self.assertEqual(direct("swim in the pond").action,"swim")
        self.assertEqual(direct("swing from a tree branch").action,"swing")
        self.assertEqual(direct("watch the stars").action,"stargaze")
