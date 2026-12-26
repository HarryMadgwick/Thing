import unittest
from tempfile import TemporaryDirectory
from pathlib import Path
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.simulation import State, step, choose
from Backend.everling.persistence import Store


class Life(unittest.TestCase):
    def test_first_observer(self):
        import time
        with TestClient(create(self.path,.01,hatch_grace=3)) as c:
            time.sleep(.12)
            self.assertEqual(c.get("/v1/state").json()["seq"],0)
            with c.websocket_connect("/v1/live") as ws:
                self.assertEqual(ws.receive_json()["state"]["action"],"hatch")
                self.assertGreater(ws.receive_json()["seq"],0)

    def setUp(self):
        folder = TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.path = Path(folder.name)/"test.db"

    def test_restart(self):
        with TestClient(create(self.path,.01)) as c:
            with c.websocket_connect("/v1/live?delta=true") as ws:
                first = ws.receive_json()
                self.assertEqual(first["type"], "snapshot")
                for i in range(10):
                    msg = ws.receive_json()
                    self.assertEqual(msg["type"], "delta")
                    self.assertGreater(msg["seq"], first["seq"])
            self.assertTrue(c.get("/v1/history").json())
            old = c.get("/v1/state").json()
        with TestClient(create(self.path)) as c:
            with c.websocket_connect("/v1/live") as ws:
                new = ws.receive_json()["state"]
                self.assertGreaterEqual(new["seq"],old["seq"])
                self.assertEqual(new["identity"], old["identity"])
                self.assertTrue(new["name"])
                self.assertNotEqual(new["action"], "hatch")

    def test_registry(self):
        with TestClient(create(self.path)) as c:
            for data in [{"action":"exec"},{"action":"play","path":"file"}]:
                self.assertEqual(c.post("/v1/actions",json=data).status_code,422)
            self.assertEqual(c.post("/v1/actions",json={"action":"play"}).status_code,202)
            self.assertEqual(c.post("/v1/actions",json={"action":"drink"}).status_code,429)
            self.assertEqual(c.get("/v1/history?limit=-1").status_code,422)
            self.assertEqual(c.get("/health",headers={"host":"example.org"}).status_code,400)

    def test_urgent(self):
        s = State(remaining=1)
        s.needs["thirst"] = 95
        step(s, "play")
        self.assertEqual(s.action,"drink")

    def test_conflict(self):
        a,b = Store(self.path), Store(self.path)
        for db in (a,b):
            self.addCleanup(db.db.dispose)
        s = a.state.model_copy(deep=True)
        step(s)
        a.commit(s,False)
        with self.assertRaises(RuntimeError):
            b.commit(s,False)

    def test_offline_and_backup(self):
        from Backend.backup import backup
        a = Store(self.path)
        with a.db.begin() as conn:
            conn.exec_driver_sql("UPDATE clock SET saved=saved-1000")
        backup(self.path,self.path.with_name("copy.db"))
        a.db.dispose()
        b = Store(self.path.with_name("copy.db"),30)
        self.addCleanup(b.db.dispose)
        self.assertEqual(b.state.seq,30)
        self.assertEqual(a.state.identity,b.state.identity)
        self.assertGreater(len(b.history(10)),0)
        with self.assertRaises(FileExistsError):
            backup(self.path,self.path.with_name("copy.db"))

    def test_landmarks(self):
        from Backend.everling.navigation import NODES, route, position, plan, WORLD
        from math import hypot
        for start in NODES:
            for end in NODES:
                key = start
                for link in route(start,end):
                    self.assertIn(link,NODES[key]["links"])
                    self.assertLessEqual(hypot(*position(link)),WORLD["radius"])
                    key = link
                self.assertEqual(key,end)
        s = State(action="drink",remaining=9)
        plan(s)
        while s.route:
            before = s.needs["thirst"]
            step(s)
            self.assertGreater(s.needs["thirst"], before)
            self.assertEqual(s.remaining,9)
            s = State.model_validate_json(s.model_dump_json())
        self.assertEqual((s.x,s.z), position("pond"))
        step(s)
        self.assertLess(s.needs["thirst"],before)
