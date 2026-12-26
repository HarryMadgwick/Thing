import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.economy import settle
from Backend.everling.persistence import Store


class GiftTests(unittest.TestCase):
    def test_gift_survives_restart_without_duplicate_or_allowance_change(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            with TestClient(create(path,interval=60)) as client:
                state=client.get("/v1/state").json()
                gift=dict(identity=state["identity"],gift_count=0,amount=100)
                receipt=client.post("/v1/gift",json=gift).json()
                self.assertEqual(receipt["coins"],100)
                self.assertEqual(receipt["gift_count"],1)
                self.assertIn("+100",receipt["ledger"][0])
                self.assertIn("can buy",receipt["plan"])
            with TestClient(create(path,interval=60)) as client:
                self.assertEqual(client.post("/v1/gift",json=gift).status_code,409)
                self.assertEqual(client.get("/v1/state").json()["purse"],receipt)
                gift.update(gift_count=1,amount=17)
                self.assertEqual(client.post("/v1/gift",json=gift).json()["coins"],117)
            store=Store(path)
            s=store.state
            settle(s)
            settle(s)
            self.assertEqual((s.purse.coins,s.purse.spent),(125,0))
            store.db.dispose()

    def test_reject_invalid_gifts(self):
        with TemporaryDirectory() as tmp:
            with TestClient(create(Path(tmp)/"saves/life.sqlite",interval=60)) as client:
                s=client.get("/v1/state").json()
                gift=dict(identity=s["identity"],gift_count=0,amount=10)
                for amount in (0,-5,1.5,True,"20",1000000):
                    self.assertEqual(client.post("/v1/gift",json=dict(gift,amount=amount)).status_code,422)
                self.assertEqual(client.post("/v1/gift",json=dict(gift,identity="other")).status_code,409)
                self.assertEqual(client.get("/v1/state").json()["purse"],s["purse"])
