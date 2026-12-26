import asyncio
from contextlib import asynccontextmanager, suppress
from pathlib import Path
from fastapi import FastAPI, WebSocket, WebSocketDisconnect, HTTPException, Query
from starlette.middleware.trustedhost import TrustedHostMiddleware
from pydantic import BaseModel, ConfigDict, field_validator, Field
from typing import Literal
from .economy import Gift, budget
from .livestream import StreamCommand, StreamManager
from .advice import interpret, decide
from .wishes import clean_board
from .dialogue import Message, Selection, learn, respond, inspiration
from .cognition import traits, acknowledge
from .simulation import ACTIONS, step, utilities
from fastapi.responses import Response
from .studio import midi, audio, painting
from ..backup import backup
from datetime import datetime
from .persistence import Store


class Visit(BaseModel):
    model_config=ConfigDict(extra="forbid",strict=True,allow_inf_nan=False)
    action: Literal["wave","hug"]
    section: int = Field(ge=0)
    x: float = Field(ge=-60,le=60)
    z: float = Field(ge=-60,le=60)


class Request(BaseModel):
    model_config = ConfigDict(extra="forbid")
    action: str

    @field_validator("action")
    @classmethod
    def registered(cls, value):
        if value not in ACTIONS:
            raise ValueError("Unknown action")
        return value


def create(path, interval=1, offline_limit=0, hatch_grace=0):
    pending = asyncio.Queue(maxsize=1)
    changed = asyncio.Condition()
    observer = asyncio.Event()
    speaking = asyncio.Lock()
    writing = asyncio.Lock()
    copying = asyncio.Lock()
    root = Path(path).parent
    if root.name=="saves":
        root=root.parent
    last_backup = 0.0
    stream_mgr = StreamManager(root)

    async def run():
        try:
            await simulate()
        finally:
            if draft_task:
                draft_task.cancel()
                with suppress(asyncio.CancelledError):
                    await draft_task

    draft_task=None
    async def simulate():
        nonlocal draft_task
        if hatch_grace and store.state.seq == 0:
            with suppress(TimeoutError):
                await asyncio.wait_for(observer.wait(), hatch_grace)
        while True:
            await asyncio.sleep(interval)
            async with writing:
                state = store.state.model_copy(deep=True)
                acknowledge(state, store.visitor)
                proposal = pending.get_nowait() if state.remaining == 1 and not pending.empty() else None
                event = step(state, proposal)
                w=state.home.workshop
                model=store.visitor.model
                draft=draft_task
                if draft and draft.done():
                    request=draft.result()
                    if request and model and request not in w.requests:
                        w.requests=clean_board([request]+w.requests,w.fulfilled)
                    draft_task=None
                if (model and not draft_task and not speaking.locked() and state.seq>=w.next_inspiration
                        and state.home.changes and state.seq>60):
                    w.next_inspiration=state.seq+1800
                    draft_task=asyncio.create_task(inspiration(state,model))
                await asyncio.to_thread(store.commit, state, event)
            async with changed:
                changed.notify_all()

    @asynccontextmanager
    async def lifespan(app):
        nonlocal store, clock
        if Path(path).is_file():
            dest=root/"backups"/datetime.now().strftime("checkpoint-%Y%m%d.sqlite")
            if not dest.exists():
                await asyncio.to_thread(backup,Path(path),dest)
        store = Store(path, offline_limit)
        clock = asyncio.create_task(run())
        stream_mgr.resume_if_enabled()
        try:
            yield
        finally:
            await stream_mgr.stop()
            clock.cancel()
            with suppress(asyncio.CancelledError):
                await clock
            store.db.dispose()

    store = clock = None
    app = FastAPI(lifespan=lifespan, docs_url=None, redoc_url=None)
    app.add_middleware(TrustedHostMiddleware, allowed_hosts=["127.0.0.1", "localhost", "testserver"])

    @app.middleware("http")
    async def native_only(request, call_next):
        if request.headers.get("origin"):
            return Response(status_code=403)
        return await call_next(request)

    @app.get("/health")
    async def health():
        if clock.done():
            raise HTTPException(503, "Simulation stopped")
        return {"service": "everling", "cognition": 1, "version": 1, "seq": store.state.seq}

    @app.get("/observe")
    async def observe():
        from .observer import page
        return Response(page(store.state),media_type="text/html",headers={
            "Content-Security-Policy":"default-src 'none'; style-src 'unsafe-inline'; frame-ancestors 'none'",
            "Cache-Control":"no-store"})

    @app.get("/web")
    async def web():
        from .web import web_page
        return Response(web_page(),media_type="text/html",headers={
            "Content-Security-Policy":"default-src 'self' blob:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src 'self' blob:; media-src 'self' blob:; frame-ancestors 'none'",
            "Cache-Control":"no-store"})

    @app.get("/v1/livestream")
    async def livestream_status():
        return stream_mgr.status()

    @app.post("/v1/livestream")
    async def livestream_control(cmd: StreamCommand):
        try:
            if cmd.action == "save_key":
                stream_mgr.save_key(cmd.key)
                return stream_mgr.status()
            if cmd.action == "start":
                return await stream_mgr.start(cmd.key)
            return await stream_mgr.stop()
        except ValueError as exc:
            raise HTTPException(422, str(exc))
        except RuntimeError as exc:
            raise HTTPException(409, str(exc))

    @app.get("/v1/state")
    async def snapshot():
        return store.state

    @app.get("/v1/mind")
    async def inspect():
        s = store.state
        return dict(mind=s.mind, traits=traits(s), visitor=store.visitor, seq=s.seq)

    @app.post("/v1/visit")
    async def visit(v: Visit):
        from math import hypot
        async with writing:
            s=store.state.model_copy(deep=True)
            if (v.section!=s.section or hypot(s.x-v.x,s.z-v.z)>(4 if v.action=="wave" else 2.3)
                    or s.action in ("hatch","sleep","sail") or s.seq-s.island.greeted<6):
                raise HTTPException(409,"Move closer or wait until your friend is ready.")
            s.island.greeted=s.seq
            s.needs["loneliness"]=max(0,s.needs["loneliness"]-12)
            s.needs["happiness"]=min(100,s.needs["happiness"]+5)
            s.home.surprise="Hello! I see you!" if v.action=="wave" else "That was a lovely hug!"
            s.home.surprise_until=s.seq+5
            await asyncio.to_thread(store.commit,s,False)
            return {"reply":s.home.surprise}

    @app.post("/v1/gift")
    async def give_gold(gift: Gift):
        async with writing:
            state=store.state.model_copy(deep=True)
            purse=state.purse
            # Never credit a retried request or one sent to a different save.
            if gift.identity!=state.identity or gift.gift_count!=purse.gift_count:
                raise HTTPException(409,"Check the latest purse before giving again.")
            if purse.coins+gift.amount>2_000_000_000:
                raise HTTPException(422,"Purse limit reached.")
            purse.coins+=gift.amount
            purse.gift_count+=1
            purse.log(f"Day {state.island.day}   +{gift.amount}   Gift from you")
            budget(state)
            await asyncio.to_thread(store.commit,state,False)
            return purse

    @app.post("/v1/model")
    async def select(selection: Selection):
        if speaking.locked():
            raise HTTPException(429, "Conversation in progress")
        async with speaking:
            v = store.visitor.model_copy(update={"model":selection.model})
            await asyncio.to_thread(store.remember,v)
            return {"model":v.model}

    @app.post("/v1/chat")
    async def chat(request: Message):
        if speaking.locked():
            raise HTTPException(429,"Already speaking")
        async with speaking:
            s = store.state
            v = store.visitor.model_copy(deep=True)
            learn(v,request.message)
            proposal=await interpret(request.message,v.model)
            if proposal:
                # Recheck the live state after inference. Persist the reply and commitment together.
                async with writing:
                    s=store.state.model_copy(deep=True)
                    reply=decide(s,proposal)
                    v.last_tick=s.seq
                    v.recent=(v.recent+[dict(message=request.message,reply=reply)])[-8:]
                    await asyncio.to_thread(store.commit,s,False,v)
                return dict(reply=reply,source="Decision",seq=s.seq)
            reply,source = await respond(s,v,request.message)
            v.last_tick = s.seq
            v.recent = (v.recent+[dict(message=request.message,reply=reply)])[-8:]
            await asyncio.to_thread(store.remember,v)
            return dict(reply=reply,source=source,seq=s.seq)

    @app.get("/v1/gallery")
    def gallery(before: int=Query(2**62,ge=1,le=2**62),limit: int=Query(20,ge=1,le=50)):
        return {"items":store.works(before,limit)}

    @app.get("/v1/gallery/{seq}/{extension}")
    def media(seq:int,extension:str):
        if not 0<seq<2**62:
            raise HTTPException(404,"Unknown work")
        work=store.find(seq)
        formats={("Painting","png"):(painting,"image/png"),("Music","mid"):(midi,"audio/midi"),
                 ("Music","wav"):(audio,"audio/wav")}
        if work and (work["kind"],extension) in formats:
            render,mime=formats[work["kind"],extension]
            return Response(render(work),media_type=mime)
        raise HTTPException(404,"Unknown format or work")

    @app.get("/v1/export")
    def export():
        from ..archive import export_copy
        return Response(export_copy(Path(path)),media_type="application/zip",
                        headers={"Content-Disposition":"attachment; filename=Everling.zip"})

    @app.get("/v1/dashboard")
    async def dashboard():
        s=store.state
        scores=utilities(s)
        return dict(seq=s.seq,selected=s.action,goal=s.mind.goal,
                    needs=[dict(label=k,value=v) for k,v in s.needs.items()],
                    scores=[dict(label=k,value=v) for k,v in sorted(scores.items(),key=lambda a:-a[1])],
                    learned=[dict(label=k,value=v) for k,v in s.mind.preferences.items()],
                    traits=[dict(label=k,value=v) for k,v in traits(s).items()],
                    familiarity=store.visitor.familiarity,trust=store.visitor.trust,
                    affection=store.visitor.affection)

    @app.post("/v1/backup")
    async def save_copy(request: dict):
        if request:
            raise HTTPException(422,"No path or options accepted")
        nonlocal last_backup
        now=asyncio.get_running_loop().time()
        if copying.locked() or (last_backup and now-last_backup<15):
            raise HTTPException(429,"Allow 15 seconds between backups")
        async with copying:
            dest=root/"backups"/datetime.now().strftime("life-%Y%m%d-%H%M%S-%f.sqlite")
            await asyncio.to_thread(backup,Path(path),dest)
            last_backup=now
            return {"filename":dest.name}

    @app.get("/v1/history")
    def history(limit: int = Query(50, ge=1, le=500)):
        return store.history(limit)

    @app.get("/v1/config")
    async def config():
        return {"actions": list(ACTIONS), "tick_seconds": interval}

    @app.post("/v1/actions", status_code=202)
    async def suggest(request: Request):
        if request.action not in utilities(store.state):
            raise HTTPException(409,"The island does not support that action right now")
        if pending.full():
            raise HTTPException(429, "Suggestion already queued")
        pending.put_nowait(request.action)
        return {"queued": request.action, "seq": store.state.seq}

    @app.websocket("/v1/live")
    async def live(ws: WebSocket, delta: bool = False):
        if ws.headers.get("origin"):
            return await ws.close(code=1008)
        await ws.accept()
        observer.set()
        last = None
        # Observe the ASGI disconnect even when the transport silently drops sends.
        listener = asyncio.create_task(ws.receive())
        try:
            while not listener.done():
                state = store.state.model_dump()
                update = delta and last is not None
                body = {k: v for k, v in state.items() if not update or last[k] != v}
                event = state["action"] if last and last["action"] != state["action"] else ""
                await ws.send_json(dict(type="delta" if update else "snapshot",
                                        version=1, seq=state["seq"], event=event, state=body))
                last = state
                async with changed:
                    await asyncio.wait_for(changed.wait_for(lambda: store.state.seq != last["seq"]), 5)
        except (WebSocketDisconnect, TimeoutError, OSError):
            return
        finally:
            listener.cancel()
            with suppress(asyncio.CancelledError, WebSocketDisconnect):
                await listener

    return app


app = create(Path(__file__).resolve().parents[2] / "Data/saves/life.sqlite")
