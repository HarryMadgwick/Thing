"""Paired game clients have a separate, restricted loopback entry point."""
import os
import re
import secrets
from starlette.responses import Response


def pairing_key(root):
    path=root/"remote.key"
    try:
        fd=os.open(path,os.O_CREAT|os.O_EXCL|os.O_WRONLY,0o600)
    except FileExistsError:
        pass
    else:
        with os.fdopen(fd,"w") as out:
            out.write(secrets.token_urlsafe(32))
    key=path.read_text().strip()
    if not re.fullmatch(r"[A-Za-z0-9_-]{43}",key):
        raise ValueError("Invalid remote.key")
    return key


class Gateway:
    def __init__(self,app,key):
        self.app=app
        self.expected=("Bearer "+key).encode()

    async def __call__(self,scope,receive,send):
        headers=dict(scope["headers"])
        if scope["type"]!="http":
            await send({"type":"websocket.close","code":1008})
            return
        path=scope["path"]
        if path in ("/","/web") and scope["method"]=="GET":
            from .web import web_page
            return await Response(web_page(),media_type="text/html",headers={
                "Content-Security-Policy":"default-src 'self' blob:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src 'self' blob:; media-src 'self' blob:; frame-ancestors 'none'",
                "Cache-Control":"no-store"})(scope,receive,send)
        if not secrets.compare_digest(headers.get(b"authorization",b""),self.expected):
            return await Response(status_code=401)(scope,receive,send)
        if path=="/v1/paired" and scope["method"]=="GET":
            from starlette.responses import JSONResponse
            return await JSONResponse({"service":"everling","version":1})(scope,receive,send)
        if path not in {"/v1/state","/v1/mind","/v1/chat","/v1/visit","/v1/gallery","/v1/dashboard","/v1/history"} and not path.startswith("/v1/gallery/"):
            return await Response(status_code=403)(scope,receive,send)
        headers.pop(b"authorization",None)
        headers.pop(b"origin",None)
        headers[b"host"]=b"127.0.0.1"
        await self.app(dict(scope,headers=list(headers.items())),receive,send)
