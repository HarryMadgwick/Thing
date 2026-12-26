import unittest
from pathlib import Path
from tempfile import TemporaryDirectory

from Backend.everling.persistence import Store
from Backend.everling.simulation import State, step
from Backend.everling.homestead import change, SITES, mature


class HomeTests(unittest.TestCase):
    def test_resume_in_transit(self):
        with TemporaryDirectory() as tmp:
            path = Path(tmp)/"saves/life.sqlite"
            db = Store(path)
            s = db.state.model_copy(deep=True)
            for item in ("flowerpot", "lantern"):
                for _ in range(8000):
                    step(s)
                    if s.home.item == item and s.action == "place" and s.route:
                        break
                else:
                    self.fail("No trip with "+item)
                target = s.home.moving_to
                db.commit(s, False)
                db.db.dispose()
                db = Store(path)
                self.assertEqual(db.state.home, s.home)
                s = db.state.model_copy(deep=True)
                for _ in range(150):
                    step(s)
                    if not s.home.moving_to:
                        break
                self.assertFalse(s.home.moving_to)
                self.assertEqual(s.home.pot if item=="flowerpot" else s.home.lantern, target)
                self.assertNotEqual(s.home.pot, s.home.lantern)
            db.db.dispose()

    def test_protected_trees_and_regrowth(self):
        s = State(seq=100,action="chop")
        for site in SITES:
            s.destination = site
            change(s)
        self.assertEqual(s.home.trees.count(0),2)
        i = s.home.trees.index(-1)
        s.destination = SITES[i]
        s.action = "replant"
        seeds = s.island.seeds
        change(s)
        change(s)
        self.assertEqual(s.island.seeds,seeds-1)
        self.assertFalse(mature(s.home.trees[i],699))
        self.assertTrue(mature(s.home.trees[i],700))
