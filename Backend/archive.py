"""Self-contained backups. Recreate PNG, MIDI and WAV from stored recipes."""
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile,ZIP_DEFLATED
from io import BytesIO
from .backup import backup


def export_copy(source):
    with TemporaryDirectory(dir=source.parent) as folder:
        snapshot=Path(folder)/"life.sqlite"
        backup(source,snapshot)
        buf=BytesIO()
        with ZipFile(buf,"w",ZIP_DEFLATED) as z:
            z.write(snapshot,"life.sqlite")
        return buf.getvalue()

def restore_new(archive,destination):
    """Publish a checked copy only to a new saves directory. Never replace a creature."""
    from .everling.persistence import Store
    from contextlib import closing
    from shutil import copyfileobj
    import sqlite3
    archive,destination=Path(archive),Path(destination)
    if destination.exists():
        raise FileExistsError("Keep your existing saves folder. Restore into a fresh installation.")
    destination.parent.mkdir(parents=True,exist_ok=True)
    with TemporaryDirectory(dir=destination.parent) as folder:
        stage=Path(folder)/"saves"
        stage.mkdir()
        source=stage/"life.sqlite"
        with ZipFile(archive) as z:
            if z.namelist()!=["life.sqlite"] or z.getinfo("life.sqlite").file_size>2**31:
                raise ValueError("Expected one Everling database under 2 GB")
            with z.open("life.sqlite") as inp,source.open("xb") as out:
                copyfileobj(inp,out)
        with closing(sqlite3.connect(source.resolve().as_uri()+"?mode=ro",uri=True)) as conn:
            conn.execute("PRAGMA trusted_schema=OFF")
            if not conn.execute("SELECT 1 FROM life WHERE id=1").fetchone():
                raise ValueError("Missing creature")
            if conn.execute("SELECT 1 FROM sqlite_schema WHERE type IN ('trigger','view')").fetchone():
                raise ValueError("Unexpected save structure")
        db=Store(source)
        try:
            with db.db.connect() as conn:
                if conn.exec_driver_sql("SELECT COUNT(*) FROM works").scalar()!=db.state.island.completed:
                    raise ValueError("Incomplete collection")
        finally:
            db.db.dispose()
        stage.rename(destination)
