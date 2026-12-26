import unittest
from Backend.everling.advice import direct
from Backend.everling.simulation import State, step, utilities
from Backend.everling.island import advance, complete
from Backend.everling.economy import GOODS, purchase
from Backend.everling.wishes import wish


class CountryTests(unittest.TestCase):
    def test_grain_to_loaf(self):
        s=State(seq=100)
        w=s.island
        w.wood=4
        w.flour=0
        w.oven=True
        self.assertEqual(direct("make a farm").action,"make_farm")
        for action in ("make_farm","sow","build_mill"):
            self.assertIn(action,utilities(s))
            s.action=action
            complete(s)
        self.assertEqual(w.wood,0)
        self.assertNotIn("mill",utilities(s))
        self.assertNotIn("bake",utilities(s))
        for _ in range(500):
            s.seq+=1
            advance(s)
        for action in ("reap","mill","bake"):
            self.assertIn(action,utilities(s))
            s.action=action
            complete(s)
        self.assertEqual((w.wheat,w.flour,w.loaves,w.field_growth),(1,0,1,0))
        complete(s)
        self.assertEqual(w.loaves,1)
        self.assertIn("sow",utilities(s))

    def test_fireflies_across_reload(self):
        s=State(seq=460)
        s.home.workshop.requests=[wish("fireflies")]
        s.island.minute=1032
        s.action=direct("catch fireflies in a jar").action
        self.assertIn(s.action,utilities(s))
        complete(s)
        s=State.model_validate_json(s.model_dump_json())
        self.assertEqual(s.island.jar,5)
        self.assertNotIn("release",utilities(s))
        s.seq=530
        advance(s)
        self.assertIn("release",utilities(s))
        s.action="release"
        complete(s)
        self.assertEqual((s.island.jar,s.island.releases),(0,1))
        self.assertFalse(s.home.workshop.requests)
        s.island.jar=5
        s.seq=600
        advance(s)
        self.assertFalse(s.island.jar)

    def test_kite_needs_purchase_and_wind(self):
        s=State(seq=300,destination="path")
        s.island.windy=True
        self.assertNotIn("fly_kite",utilities(s))
        s.purse.goal=direct("buy a kite").item
        s.purse.coins=12
        purchase(s)
        self.assertEqual(s.purse.coins,12-GOODS["kite"][1])
        self.assertNotIn("kite",s.home.workshop.fulfilled)
        s.island.windy=False
        self.assertNotIn("fly_kite",utilities(s))
        s.island.windy=True
        s.action=direct("fly your kite").action
        self.assertIn(s.action,utilities(s))
        complete(s)
        self.assertIn("kite",s.home.workshop.fulfilled)

    def test_autonomous_country_life(self):
        s=State(seed=73)
        for _ in range(45600):
            step(s)
        w=s.island
        self.assertGreater(w.loaves,1)
        self.assertTrue(w.mill and w.harvest_rounds and w.flights and w.releases and w.swims and w.swings)
