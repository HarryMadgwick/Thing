"""Copy a live WAL database into a new, independently verified file."""
import sqlite3
from contextlib import closing
from pathlib import Path
from datetime import datetime
from .everling.simulation import State


def backup(source, dest):
    dest.parent.mkdir(parents=True, exist_ok=True)
    with closing(sqlite3.connect(source.resolve().as_uri()+"?mode=ro", uri=True)) as src:
        dest.touch(exist_ok=False)
        with closing(sqlite3.connect(dest)) as out:
            src.backup(out)
            if out.execute("PRAGMA integrity_check").fetchone()[0] != "ok":
                raise ValueError("Invalid backup")
            State.model_validate_json(out.execute("SELECT body FROM life WHERE id=1").fetchone()[0])


if __name__ == "__main__":
    data = Path(__file__).resolve().parents[1]/"Data"
    dest = data/"backups"/datetime.now().strftime("life-%Y%m%d-%H%M%S-%f.sqlite")
    backup(data/"saves/life.sqlite",dest)
    print(dest)
