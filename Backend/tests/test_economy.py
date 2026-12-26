import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from Backend.everling.simulation import State,step
from Backend.everling.economy import GOODS,budget,can_buy,purchase,settle
from Backend.everling.wishes import wish
from Backend.everling.persistence import Store
from Backend.everling.homestead import change


class PurseTests(unittest.TestCase):
    def test_restart_on_midnight(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            db=Store(path)
            s=db.state.model_copy(deep=True)
            s.seq=798
            step(s)
            self.assertEqual(s.purse.coins,8)
            step(s)
            self.assertEqual((s.island.day,s.purse.coins),(2,16))
            db.commit(s,False)
            db.db.dispose()
            db=Store(path)
            restored=db.state.model_copy(deep=True)
            step(restored)
            self.assertEqual(restored.purse.coins,16)
            self.assertEqual(len(restored.purse.ledger),2)
            db.db.dispose()

    def test_migration_and_catchup(self):
        s=State()
        s.island.day=42
        s.home.companion_picture=5
        settle(s)
        self.assertEqual(s.purse.coins,8)
        self.assertEqual(s.purse.owned,["art"])
        s.island.day=45
        settle(s)
        settle(s)
        self.assertEqual(s.purse.coins,32)

    def test_wait_for_target_and_use_it(self):
        s=State(action="shop",destination="path")
        w=s.home.workshop
        w.requests=[wish("chimes")]
        settle(s)
        purchase(s)
        self.assertEqual(s.purse.coins,8)
        w.requests.insert(0,wish("art"))
        budget(s)
        self.assertEqual(s.purse.goal,"chimes")
        s.island.day=2
        settle(s)
        self.assertFalse(can_buy(s))
        s.island.day=3
        settle(s)
        self.assertTrue(can_buy(s))
        purchase(s)
        purchase(s)
        self.assertEqual(s.purse.coins,8)
        self.assertEqual(s.purse.spent,16)
        self.assertEqual(s.purse.owned,["chimes"])
        self.assertIn(wish("chimes"),w.requests)
        s.action="hang_chimes"
        s.destination="cottage"
        change(s)
        self.assertTrue(s.purse.chimes_hung)
        self.assertNotIn(wish("chimes"),w.requests)

    def test_autonomous_spending(self):
        s=State(seed=73)
        for _ in range(45600):
            if step(s):
                self.assertEqual(s.purse.coins+s.purse.spent,s.island.day*8)
        self.assertEqual(set(s.purse.owned),set(GOODS))
        self.assertTrue(set(GOODS)<=set(s.home.workshop.fulfilled))
        self.assertGreater(s.purse.expansions,0)
        self.assertEqual(s.purse.spent,100*s.purse.expansions+sum(cost for _,cost in GOODS.values()))
        self.assertEqual(s.purse,State.model_validate_json(s.model_dump_json()).purse)


    def test_second_frame_purchase_and_legacy_save(self):
        with TemporaryDirectory() as tmp:
            path=Path(tmp)/"saves/life.sqlite"
            db=Store(path)
            s=db.state.model_copy(deep=True)
            for seq,kind in [(5,"Painting"),(7,"Music"),(9,"Painting")]:
                s.seq=seq
                s.island.work={"seq":seq,"kind":kind}
                db.commit(s,True)
                s=s.model_copy(deep=True)
            s.island.work=None
            s.home.painting=s.home.mural=9
            s.home.workshop.requests=[wish("art"),wish("boat")]
            s.purse.coins=8
            s.action="shop"
            s.destination="path"
            budget(s)
            old=s.model_copy(deep=True)
            purchase(s)
            self.assertEqual(s.home.workshop.requests,[wish("boat")])
            self.assertEqual(s.home.workshop.fulfilled["art"],9)
            db.commit(s,False)
            self.assertEqual((s.home.mural,s.home.companion_picture),(9,5))
            old.seq=10
            old.purse.owned=["art"]
            old.purse.coins=2
            db.commit(old,False)
            db.db.dispose()
            for _ in range(2):
                db=Store(path)
                restored=db.state
                self.assertEqual(restored.home.workshop.requests,[wish("boat")])
                self.assertEqual(restored.home.workshop.fulfilled["art"],10)
                self.assertEqual(restored.home.companion_picture,5)
                self.assertEqual(restored.purse.coins,2)
                db.commit(restored,False)
                db.db.dispose()

    def test_frame_unlock_without_another_painting(self):
        s=State(seq=12,action="shop",destination="path")
        s.home.mural=s.home.painting=9
        s.home.workshop.requests=[wish("art")]
        s.purse.coins=8
        budget(s)
        purchase(s)
        self.assertEqual(s.home.workshop.requests,[])
        self.assertEqual(s.home.companion_picture,0)
        s.action="decorate"
        s.destination="mural"
        s.home.painting=s.seq=15
        change(s)
        self.assertEqual((s.home.mural,s.home.companion_picture),(15,9))
        self.assertEqual(s.home.workshop.fulfilled["art"],12)
