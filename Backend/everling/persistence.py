import json
from pathlib import Path
from sqlalchemy import create_engine, URL
from time import time
from .dialogue import Visitor
from .simulation import State, step


def restore_frame(sql,state):
    """An owned frame unlocks the ability even before a second work exists."""
    h=state.home
    if "art" not in state.purse.owned:
        return
    h.workshop.fulfill("art",state.seq)
    if state.purse.goal=="art":
        from .economy import budget
        budget(state)
    if h.mural and not h.companion_picture:
        other=sql("SELECT seq FROM works WHERE seq<>? AND seq<=? "
                  "AND json_extract(body,'$.kind')='Painting' ORDER BY seq DESC LIMIT 1",
                  (h.mural,state.seq)).scalar()
        if other:
            h.companion_picture=other


class Store:
    def __init__(self, path, offline_limit=0):
        Path(path).parent.mkdir(parents=True, exist_ok=True)
        self.db = create_engine(URL.create("sqlite", database=str(path)))
        with self.db.begin() as conn:
            sql = conn.exec_driver_sql
            sql("PRAGMA journal_mode=WAL")
            if sql("PRAGMA quick_check").scalar() != "ok":
                raise RuntimeError("Save integrity check failed")
            if sql("PRAGMA user_version").scalar() not in (0, 1, 2, 3, 4):
                raise RuntimeError("Unsupported database version")
            sql("CREATE TABLE IF NOT EXISTS life(id INTEGER PRIMARY KEY, seq INTEGER, body TEXT)")
            sql("CREATE TABLE IF NOT EXISTS history(seq INTEGER PRIMARY KEY, action TEXT)")
            sql("CREATE TABLE IF NOT EXISTS clock(id INTEGER PRIMARY KEY, saved REAL)")
            sql("CREATE TABLE IF NOT EXISTS visitor(id INTEGER PRIMARY KEY, body TEXT NOT NULL)")
            sql("CREATE TABLE IF NOT EXISTS works(seq INTEGER PRIMARY KEY, body TEXT NOT NULL)")
            sql("PRAGMA user_version=4")
            visitor = sql("SELECT body FROM visitor WHERE id=1").scalar()
            self.visitor = Visitor.model_validate_json(visitor) if visitor else Visitor()
            row = sql("SELECT body FROM life WHERE id=1").first()
            if row:
                self.state = State.model_validate_json(row[0])
                restore_frame(sql,self.state)
                saved = sql("SELECT saved FROM clock WHERE id=1").scalar()
                if saved and offline_limit:
                    count = max(0, min(offline_limit, int(time()-saved)))
                    events = []
                    for _ in range(count):
                        if step(self.state):
                            self.archive(sql,self.state)
                            if self.state.action=="shop": restore_frame(sql,self.state)
                            events.append((self.state.seq, self.state.action))
                    if events:
                        sql("INSERT INTO history VALUES(?,?)", events)
                    sql("UPDATE life SET seq=?,body=? WHERE id=1",
                        (self.state.seq, self.state.model_dump_json()))
            else:
                self.state = State()
                sql("INSERT INTO life VALUES(1,0,?)", (self.state.model_dump_json(),))
            sql("INSERT OR REPLACE INTO clock VALUES(1,?)", (time(),))

    def commit(self, state, event, visitor=None):
        with self.db.begin() as conn:
            sql = conn.exec_driver_sql
            if "art" in state.purse.owned and "art" not in self.state.purse.owned:
                restore_frame(sql,state)
            if sql("UPDATE life SET seq=?,body=? WHERE id=1 AND seq=?",
                   (state.seq, state.model_dump_json(), self.state.seq)).rowcount != 1:
                raise RuntimeError("Another simulator owns this save")
            if event:
                self.archive(sql,state)
                sql("INSERT INTO history VALUES(?,?)", (state.seq, state.action))
            if visitor is not None:
                sql("INSERT OR REPLACE INTO visitor VALUES(1,?)",(visitor.model_dump_json(),))
            sql("UPDATE clock SET saved=? WHERE id=1", (time(),))
        self.state = state
        if visitor is not None:
            self.visitor=visitor

    def history(self, limit):
        with self.db.connect() as conn:
            return conn.exec_driver_sql(
                "SELECT * FROM history ORDER BY seq DESC LIMIT ?", (limit,)).mappings().all()

    def remember(self, visitor):
        with self.db.begin() as conn:
            conn.exec_driver_sql("INSERT OR REPLACE INTO visitor VALUES(1,?)",
                                 (visitor.model_dump_json(),))
        self.visitor = visitor

    @staticmethod
    def archive(sql,state):
        if state.island.work:
            sql("INSERT INTO works VALUES(?,?)",(state.seq,json.dumps(state.island.work)))

    def works(self,before,limit):
        with self.db.connect() as conn:
            rows=conn.exec_driver_sql("SELECT body FROM works WHERE seq<? ORDER BY seq DESC LIMIT ?",
                                      (before,limit))
            return [json.loads(row[0]) for row in rows]

    def find(self,seq):
        with self.db.connect() as conn:
            raw=conn.exec_driver_sql("SELECT body FROM works WHERE seq=?",(seq,)).scalar()
            return json.loads(raw) if raw else None
