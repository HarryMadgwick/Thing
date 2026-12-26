import io
import unittest
import wave
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile
from PIL import Image
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.persistence import Store
from Backend.everling.simulation import State,step
from Backend.everling.island import complete


class WorldTests(unittest.TestCase):
    def setUp(self):
        tmp=TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.path=Path(tmp.name)/"saves/life.sqlite"

    def test_resource_conservation(self):
        s=State(action="plant")
        w=s.island
        complete(s)
        complete(s)
        self.assertEqual(w.seeds,1)
        s.action="harvest"
        complete(s)
        self.assertEqual(w.food,2)
        w.growth=100
        complete(s)
        self.assertEqual((w.food,w.harvests,w.seeds),(6,1,3))
        s.action="build"
        complete(s)
        self.assertFalse(w.bench)
        w.wood=4
        complete(s)
        complete(s)
        self.assertTrue(w.bench)
        self.assertEqual(w.wood,1)

    def test_archive_offline_restart(self):
        db=Store(self.path)
        with db.db.begin() as conn:
            conn.exec_driver_sql("UPDATE clock SET saved=saved-20000")
        db.db.dispose()
        db=Store(self.path,18000)
        self.assertEqual(db.state.seq,18000)
        w=db.state.island
        self.assertTrue(w.bench)
        self.assertGreater(w.harvests,0)
        self.assertEqual(len(db.works(99999,100)),w.completed)
        db.db.dispose()
        with TestClient(create(self.path)) as client:
            items=client.get("/v1/gallery?limit=50").json()["items"]
            kinds={i["kind"]:i["seq"] for i in items}
            self.assertTrue({"Music","Painting","Diary","Poem","Story","Letter","Book"}<=set(kinds))
            def read(kind,ext):
                return client.get(f"/v1/gallery/{kinds[kind]}/{ext}").content
            Image.open(io.BytesIO(read("Painting","png"))).verify()
            self.assertEqual(read("Music","mid")[:4],b"MThd")
            with wave.open(io.BytesIO(read("Music","wav"))) as wav:
                self.assertGreater(wav.getnframes(),22050*6)
            self.assertTrue(client.get("/v1/dashboard").json()["scores"])
            self.assertEqual(client.post("/v1/backup",json={}).status_code,200)
            self.assertEqual(client.post("/v1/backup",json={}).status_code,429)
            self.assertEqual(client.get("/v1/export",headers={"origin":"https://example.org"}).status_code,403)
            from Backend.archive import restore_new
            exported=self.path.parent/"traveller.zip"
            exported.write_bytes(client.get("/v1/export").content)
            restored=self.path.parent/"new"/"life.sqlite"
            restore_new(exported,restored.parent)
            with self.assertRaises(FileExistsError):
                restore_new(exported,restored.parent)
            restored_db=Store(restored)
            self.assertEqual(restored_db.state.identity,db.state.identity)
            self.assertEqual(restored_db.works(99999,50),items)
            self.assertEqual(restored_db.state.home,db.state.home)
            restored_db.db.dispose()

    def test_old_save_and_live_commit(self):
        s=State.model_validate(State().model_dump(exclude={"island"}))
        self.assertEqual(s.island.completed,0)
        db=Store(self.path)
        try:
            s=db.state.model_copy(deep=True)
            s.action="paint"
            s.remaining=1
            db.commit(s,step(s))
            self.assertEqual(db.find(1)["kind"],"Painting")
            self.assertNotIn("work",s.model_dump()["island"])
        finally:
            db.db.dispose()

    def test_observer(self):
        with TestClient(create(self.path)) as c:
            c.post("/v1/chat",json={"message":"My name is TestSecret"})
            response=c.get("/observe")
            self.assertIn("LOCAL OBSERVER",response.text)
            self.assertNotIn("TestSecret",response.text)
            self.assertIn("no-store",response.headers["cache-control"])
            self.assertEqual(c.post("/v1/actions",json={"action":"build"}).status_code,409)
