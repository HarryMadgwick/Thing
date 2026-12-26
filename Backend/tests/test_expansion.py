import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.remote import Gateway,pairing_key
from Backend.everling.simulation import State
from Backend.everling.economy import purchase,budget
from Backend.everling.navigation import plan,walk,position
from Backend.everling.homestead import change


class ExpansionTests(unittest.TestCase):
    def test_enlarge_island_and_placement(self):
        from math import hypot
        from Backend.everling.island import radius
        from Backend.everling.workshop import find_space
        s=State(action="shop",destination="path",seq=100)
        self.assertEqual(radius(s),13.1)
        s.purse.coins=99
        budget(s)
        purchase(s)
        self.assertEqual(s.purse.expansions,0)
        s.purse.coins=300
        for i in range(1,4):
            budget(s)
            purchase(s)
            self.assertEqual((s.purse.expansions,s.purse.coins),(i,300-i*100))
            self.assertEqual(radius(s),13.1+3.0*i)
        s.x,s.z=position("path")
        s.action="explore"
        plan(s)
        for _ in range(80):
            if not s.route:break
            walk(s)
            s=State.model_validate_json(s.model_dump_json())
        self.assertFalse(s.route)
        self.assertEqual(s.section,0)
        # Expanded island allows placing items beyond the original 12.7m radius
        outer=any((spot:=find_space(State(seed=k,purse=s.purse),"earth",1.0)) and hypot(spot.x,spot.z)>13.0 for k in range(40))
        self.assertTrue(outer)
        # Pier moves south with expansions and A* pathfinding reaches it
        self.assertEqual(position("pier",s),(0.0,-14.65-9.0))
        s.action="fish"
        s.purse.owned.append("fishing")
        plan(s)
        for _ in range(120):
            if not s.route:break
            walk(s)
        self.assertFalse(s.route)
        self.assertEqual((round(s.x,2),round(s.z,2)),(0.0,-23.65))
        # A* pathfinding enters cottage through door to reach studio without preset graph hops
        s.x,s.z=0.0,0.0
        s.destination="clearing"
        s.action="write"
        plan(s)
        self.assertTrue(s.waypoints)
        for _ in range(80):
            if not s.route:break
            walk(s)
        self.assertFalse(s.route)
        self.assertEqual(s.destination,"studio")

    def test_gateway(self):
        with TemporaryDirectory() as tmp:
            root=Path(tmp)
            key=pairing_key(root)
            self.assertEqual(pairing_key(root),key)
            app=create(root/"saves/life.sqlite")
            with TestClient(app):
                client=TestClient(Gateway(app,key),base_url="http://other")
                self.assertEqual(client.get("/v1/state").status_code,401)
                client.headers["authorization"]="Bearer wrong"
                self.assertEqual(client.get("/v1/paired").status_code,401)
                client.headers["authorization"]="Bearer "+key
                self.assertEqual(client.get("/v1/paired").json()["version"],1)
                self.assertEqual(client.get("/v1/state").status_code,200)
                for target in ("backup","export","model","actions","gift"):
                    self.assertEqual(client.post("/v1/"+target).status_code,403)
                # Web companion shell loads without auth, API calls require Bearer and allow Origin via Gateway
                self.assertEqual(client.get("/").status_code,200)
                self.assertIn("Everling",client.get("/web").text)
                self.assertEqual(TestClient(app).get("/web").status_code,200)
                self.assertNotEqual(client.post("/v1/visit",json={"action":"wave","section":0,"x":0,"z":0},headers={"origin":"https://example.com"}).status_code,403)
                # WebGL static serving with MIME types, gzip encoding, and path traversal guard
                from Backend.everling.remote import serve_webgl
                with TemporaryDirectory() as wdir:
                    wpath=Path(wdir)
                    (wpath/"index.html").write_text("<html>Unity WebGL</html>")
                    (wpath/"Build").mkdir()
                    (wpath/"Build/app.wasm.gz").write_bytes(b"wasmdata")
                    r_idx=serve_webgl("/",wpath)
                    self.assertEqual(r_idx.media_type,"text/html")
                    r_wasm=serve_webgl("/Build/app.wasm.gz",wpath)
                    self.assertEqual(r_wasm.media_type,"application/wasm")
                    self.assertEqual(r_wasm.headers["content-encoding"],"gzip")
                    self.assertIsNone(serve_webgl("/../secret.txt",wpath))
                # Livestream key validation and status endpoint
                self.assertEqual(client.get("/v1/livestream").status_code,200)
                self.assertFalse(client.get("/v1/livestream").json()["configured"])
                self.assertEqual(client.post("/v1/livestream",json={"action":"save_key","key":"bad key!"}).status_code,422)
                r_save=client.post("/v1/livestream",json={"action":"save_key","key":"abcd-1234-efgh-5678"})
                self.assertEqual(r_save.status_code,200)
                self.assertTrue(r_save.json()["configured"])
                self.assertNotIn("abcd-1234-efgh-5678",r_save.text)
                self.assertEqual(client.post("/v1/livestream",json={"action":"stop"}).status_code,200)
