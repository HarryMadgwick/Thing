import unittest
from tempfile import TemporaryDirectory
from pathlib import Path
from Backend.everling.simulation import State,step
from Backend.everling.persistence import Store
from Backend.everling.economy import budget,purchase,can_buy
from Backend.everling.advice import decide,direct
from Backend.everling.wishes import wish
from Backend.everling.family import advance,project


class HouseholdTests(unittest.TestCase):
    def test_wish_and_preparation(self):
        s=State(seed=7,action="shop",destination="path")
        s.home.workshop.requests=["I wish I could befriend an animal companion and take it on walks."]
        s.purse.coins=100
        budget(s)
        self.assertEqual(s.purse.goal,"friend")
        self.assertFalse(can_buy(s))
        purchase(s)
        self.assertEqual(s.purse.coins,100)
        self.assertEqual(project(s),"reclaim")
        self.assertIn("bed",decide(s,direct("Please buy another egg")))
        self.assertIn("room",decide(s,direct("Expand the house")))
        self.assertNotIn("friend",s.home.workshop.fulfilled)

    def test_autonomous_build_and_mid_egg_restart(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            db=Store(path)
            s=State(seed=73,identity=db.state.identity)
            s.purse.coins=100
            s.home.workshop.requests=[wish("friend")]
            for _ in range(3000):
                step(s)
                if s.family.hatch_at:break
            f=s.family
            self.assertTrue(f.bed and f.hatch_at)
            self.assertEqual((f.land,f.rooms,s.purse.expansions),(1,1,0))
            self.assertIn("friend",s.purse.owned)
            self.assertNotIn("friend",s.home.workshop.fulfilled)
            self.assertEqual(s.purse.spent,50)
            db.commit(s,False)
            db.db.dispose()
            db=Store(path)
            s=db.state.model_copy(deep=True)
            db.db.dispose()
            while s.seq<s.family.hatch_at-1:step(s)
            self.assertFalse(s.family.name)
            step(s)
            self.assertTrue(s.family.name)
            self.assertNotIn(wish("friend"),s.home.workshop.requests)
            self.assertIn("friend",s.home.workshop.fulfilled)
            for _ in range(4500):step(s)
            self.assertGreaterEqual(s.family.bond,2)
            self.assertEqual((s.family.rooms,s.family.land),(2,2))
            self.assertEqual(s.purse.owned.count("friend"),1)
            self.assertEqual(State.model_validate_json(s.model_dump_json()).family,s.family)

    def test_room_request_does_not_order_an_egg(self):
        s=State()
        decide(s,direct("Extend the shoreline"))
        self.assertEqual(project(s),"reclaim")
        budget(s)
        self.assertNotEqual(s.purse.goal,"friend")

    def test_sleep_meal_and_walk(self):
        s=State(action="rest",seq=200)
        f=s.family
        s.purse.owned=["friend"]
        f.planned=f.bed=True
        f.rooms=f.land=1
        f.name="Moss"
        f.energy=10
        advance(s)
        self.assertEqual(f.activity,"sleeping")
        f.energy=100
        f.hunger=90
        for _ in range(30):
            s.seq+=1
            advance(s)
            if f.activity=="eating":break
        self.assertEqual((f.place,s.island.food),("kitchen",1))
        s.action="explore"
        s.destination="grove"
        for _ in range(50):
            s.seq+=1
            advance(s)
        self.assertEqual((f.place,f.activity),("grove","walking together"))
