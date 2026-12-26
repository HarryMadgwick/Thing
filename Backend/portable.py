"""Portable Windows entry point. Data lives alongside the player."""
import asyncio
import multiprocessing

if __name__ == "__main__":
    multiprocessing.freeze_support()
    import sys
    from pathlib import Path
    if len(sys.argv)==2 and sys.argv[1].lower().endswith(".zip"):
        from Backend.archive import restore_new
        try:
            restore_new(sys.argv[1],Path(sys.executable).resolve().parents[1]/"Data/saves")
            print("Restored. You can now open Everling.exe.")
        except Exception as exc:
            print("Restore failed.",exc)
        input("Press Enter to close.")
        sys.exit()
    from Backend.server import main
    asyncio.run(main())
