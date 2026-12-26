"""Single-process loopback host. A local stop file requests graceful shutdown."""
import asyncio
import sys
import os
from pathlib import Path

portable = getattr(sys,"frozen",False)
root = (Path(sys.executable).resolve().parents[1] if portable else Path(__file__).resolve().parents[1])/"Data"
if "--smoke" in sys.argv:
    root = root/"Smoke"


if portable or "--editor" in sys.argv:
    root.mkdir(parents=True, exist_ok=True)
    sys.stderr = sys.stdout = (root/"editor-server.log").open("a",encoding="utf-8",buffering=1)

import uvicorn
import socket
from .everling.remote import Gateway, pairing_key
from .everling.api import create


async def main():
    root.mkdir(parents=True, exist_ok=True)
    flag = root/"stop.request"
    flag.unlink(missing_ok=True)
    limit = int(os.environ.get("EVERLING_OFFLINE_SECONDS", "0"))
    if not 0 <= limit <= 604800:
        raise ValueError("Offline limit must be between 0 and 604800 seconds")
    grace = 45 if "--wait-for-view" in sys.argv else 0
    app=create(root/"saves/life.sqlite", offline_limit=limit, hatch_grace=grace)
    server = uvicorn.Server(uvicorn.Config(app,
                                           host="127.0.0.1", port=8766 if "--smoke" in sys.argv else 8765, proxy_headers=False,
                                           timeout_graceful_shutdown=7))
    task = asyncio.create_task(server.serve())
    while not task.done() and not server.started:
        await asyncio.sleep(.1)
    paired=None
    if server.started:
        try:
            gateway=Gateway(app,pairing_key(root))
            sock=socket.create_server(("127.0.0.1",8768 if "--smoke" in sys.argv else 8767))
            paired=uvicorn.Server(uvicorn.Config(gateway,lifespan="off",proxy_headers=False,
                                 access_log=False,timeout_graceful_shutdown=5))
            remote_task=asyncio.create_task(paired.serve(sockets=[sock]))
        except (OSError,ValueError) as exc:
            print("Remote access unavailable",exc)
    while not task.done():
        if flag.exists():
            if paired:
                paired.should_exit=True
                await remote_task
            server.should_exit = True
            flag.unlink(missing_ok=True)
        await asyncio.sleep(.25)
    if paired:
        paired.should_exit=True
        await remote_task
    await task


if __name__ == "__main__":
    asyncio.run(main())
