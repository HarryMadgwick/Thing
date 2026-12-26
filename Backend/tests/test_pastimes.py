import unittest
from Backend.everling.simulation import State,step,utilities
from Backend.everling.island import advance,complete
from Backend.everling.workshop import Spot
from Backend.everling.economy import budget,purchase,GOODS
from Backend.everling.advice import direct,decide
from Backend.everling.wishes import wish


class Pastimes(unittest.TestCase):
    def test_rain_and_windows(self):
        s=State(seq=50)
        w=s.home.workshop
        w.requests=[wish(k) for k in ("windows","water","sew")]
        w.earth=[Spot(kind="earth",height=h,x=i,z=2) for i,h in enumerate((-.42,.78))]
        s.island.last_change="land"
        s.island.weather="Rain"
        for _ in range(60):advance(s)
        self.assertEqual([p.water for p in w.earth],[60,0])
        self.assertEqual(w.requests,[wish("water"),wish("sew")])
        s=State.model_validate_json(s.model_dump_json())
        s.island.weather="Clear"
        advance(s)
        self.assertEqual(s.home.workshop.earth[0].water,60)
        s.island.weather="Rain"
        for _ in range(60):advance(s)
        self.assertEqual(s.home.workshop.earth[0].water,100)
        self.assertEqual(s.home.workshop.requests,[wish("sew")])
        self.assertFalse(set(GOODS)&{"water","windows","sew"})

    def test_paid_unlocks(self):
        s=State(seq=77,action="shop",destination="path")
        s.purse.coins=70
        for key in ("fruit","boat","furniture"):
            s.home.workshop.requests=[wish(key)]
            budget(s)
            purchase(s)
            self.assertEqual(s.home.workshop.requests,[])
        self.assertEqual(s.purse.coins,2)
        s.island.growth=100
        s.action="plant_berries"
        complete(s)
        for _ in range(297):step_growth(s)
        self.assertEqual(s.island.berries,100)
        s.action="pick_berries"
        complete(s)
        self.assertEqual((s.island.food,s.island.growth,s.island.berries),(5,100,12))
        s.island.weather="Rain"
        self.assertNotIn("sail",utilities(s))
        s.island.weather="Clear"
        self.assertIn("sail",utilities(s))

    def test_custom_sewing(self):
        s=State(seq=80,action="rest",remaining=1)
        s.home.workshop.requests=[wish("sew")]
        for item in ("blue travel bag","blanket"):
            decide(s,direct("Please sew a "+item))
            for _ in range(300):
                step(s)
                if s.island.sewing==item:
                    s=State.model_validate_json(s.model_dump_json())
                if item in s.island.sewn:break
            self.assertIn(item,s.island.sewn)
            self.assertEqual(s.island.blanket,item=="blanket")
        self.assertIn("sew",s.home.workshop.fulfilled)

    def test_autonomous_activities(self):
        s=State(seed=73)
        for _ in range(33600):step(s)
        self.assertTrue(s.island.voyages and s.island.berry_picks and s.island.last_watch)
        self.assertGreater(s.island.harvests,5)
        self.assertTrue(s.island.blanket)
        self.assertTrue({"water","windows","sew"}<=set(s.home.workshop.fulfilled))


def step_growth(s):
    s.seq+=1
    advance(s)
