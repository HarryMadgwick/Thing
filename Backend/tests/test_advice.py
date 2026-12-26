import asyncio
import json
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
import httpx
from fastapi.testclient import TestClient
from Backend.everling.api import create
from Backend.everling.advice import decide, direct, interpret, Proposal
from Backend.everling.persistence import Store
from Backend.everling.simulation import State,step
from Backend.everling.workshop import furniture,Spot,START

MESSAGE="Could you move the bed back inside the house so it doesn't get wet?"


def outside():
    s=State(seed=73,seq=70,action="rest",remaining=1)
    s.home.workshop.furniture=[Spot(kind="bed",x=3,z=-10,near="beach")]
    s.island.bench=True
    return s


class AdviceTests(unittest.TestCase):
    def test_commit_before_reply_restart_mid_carry_and_keep_dry(self):
        with TemporaryDirectory() as root:
            path=Path(root)/"saves/life.sqlite"
            db=Store(path)
            db.commit(outside(),False)
            db.db.dispose()
            with TestClient(create(path,interval=100)) as client:
                r=client.post("/v1/chat",json={"message":MESSAGE}).json()
                self.assertIn("dry",r["reply"])
                self.assertIn("move my bed inside",r["reply"])
            db=Store(path)
            s=db.state.model_copy(deep=True)
            self.assertEqual(s.advice.request.item,"bed")
            self.assertEqual(db.visitor.recent[-1]["message"],MESSAGE)
            for _ in range(100):
                step(s)
                if s.home.workshop.cargo:break
            self.assertEqual(s.home.workshop.cargo,"bed")
            db.commit(s,False)
            db.db.dispose()
            db=Store(path)
            s=db.state.model_copy(deep=True)
            db.db.dispose()
            for _ in range(200):
                step(s)
                if not s.advice:break
            self.assertIsNone(s.advice)
            self.assertIn("safe inside",s.advice_result)
            for _ in range(10000):step(s)
            p=furniture(s.home.workshop,"bed")
            self.assertEqual((p.x,p.z,p.near),START["bed"])
            self.assertIn("dry",decide(s,direct("Move your bed outside")))

    def test_clear_room_and_take_care_of_needs(self):
        s=outside()
        s.needs["thirst"]=94
        s.home.workshop.furniture.append(Spot(kind="bench",x=-6.1,z=8.4,near="bedroom"))
        reply=decide(s,direct(MESSAGE))
        self.assertIn("bench",reply)
        step(s)
        self.assertEqual(s.action,"drink")
        for _ in range(500):
            step(s)
            if not s.advice:break
        self.assertEqual(furniture(s.home.workshop,"bed").near,"bedroom")
        self.assertNotEqual(furniture(s.home.workshop,"bench").near,"bedroom")

    def test_reasoning_and_destinations(self):
        s=outside()
        self.assertIn("ripe",decide(s,direct("Harvest the carrots")))
        self.assertIsNone(s.advice)
        self.assertIsNone(direct("Don't move my bed inside"))
        self.assertEqual(direct("Bring your bed from the beach into the cottage").place,"inside")
        self.assertIn("visit",decide(s,direct("Please visit the pond")))
        step(s)
        self.assertEqual((s.action,s.destination),("explore","pond"))
        self.assertTrue(s.advice.running)

    def test_model_interprets_but_does_not_control_the_world(self):
        def classify(obj):
            def answer(req):
                return httpx.Response(200,json={"message":{"content":json.dumps(obj)}})
            return asyncio.run(interpret("The bed would stay dry in the cottage.","qwen3:8b",httpx.MockTransport(answer)))
        s=outside()
        self.assertIsNone(classify(dict(action="invent",x=4000)))
        q=classify(dict(action="move",item="bed",place="cottage",reason="dry"))
        self.assertIn("inside",decide(s,q))
        self.assertEqual(furniture(s.home.workshop,"bed").near,"beach")
        self.assertIn("aside",decide(s,Proposal(action="cancel")))
        self.assertIsNone(s.advice)

