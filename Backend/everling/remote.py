"""Paired game clients have a separate, restricted loopback entry point."""
import mimetypes
import os
import re
import secrets
from pathlib import Path
from starlette.responses import Response

WEBGL_DIR = Path(__file__).resolve().parents[2] / "Builds/WebGL"
MIME_TYPES = {
    ".html": "text/html",
    ".js": "application/javascript",
    ".wasm": "application/wasm",
    ".data": "application/octet-stream",
    ".json": "application/json",
    ".css": "text/css",
    ".png": "image/png",
    ".ico": "image/x-icon",
}


def serve_webgl(path, webgl_dir=WEBGL_DIR, query=b""):
    if not (webgl_dir / "index.html").is_file():
        return None
    rel = "index.html" if path in ("/", "") else path.lstrip("/")
    target = (webgl_dir / rel).resolve()
    if not target.is_relative_to(webgl_dir.resolve()) or not target.is_file():
        return None
    headers = {"Cache-Control": "no-store"} if rel == "index.html" else {}
    name = target.name
    if name.endswith(".gz"):
        headers["Content-Encoding"] = "gzip"
        name = name[:-3]
    elif name.endswith(".br"):
        headers["Content-Encoding"] = "br"
        name = name[:-3]
    ext = Path(name).suffix.lower()
    media = MIME_TYPES.get(ext) or mimetypes.guess_type(name)[0] or "application/octet-stream"
    data = target.read_bytes()
    if rel == "index.html" and b"stream=1" in query:
        css = (b"<style>html,body{margin:0;padding:0;width:100%;height:100%;overflow:hidden;background:#000}"
               b"#unity-container,#unity-fullscreen-container,#unity-canvas{width:100vw!important;height:100vh!important;position:fixed!important;inset:0!important;margin:0!important;transform:none!important}"
               b"#unity-footer{display:none!important}</style>"
               b"<script>Object.defineProperty(window,'devicePixelRatio',{get:function(){return 0.75;}});</script></head>")
        data = data.replace(b"</head>", css, 1)
    return Response(data, media_type=media, headers=headers)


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
        if scope["method"]=="GET" and not path.startswith("/v1/"):
            if path=="/web":
                from .web import web_page
                return await Response(web_page(),media_type="text/html",headers={
                    "Content-Security-Policy":"default-src 'self' blob:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src 'self' blob:; media-src 'self' blob:; frame-ancestors 'none'",
                    "Cache-Control":"no-store"})(scope,receive,send)
            if (webgl:=serve_webgl(path,query=scope.get("query_string",b""))) is not None:
                return await webgl(scope,receive,send)
            if path=="/":
                from .web import web_page
                return await Response(web_page(),media_type="text/html",headers={
                    "Content-Security-Policy":"default-src 'self' blob:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; img-src 'self' blob:; media-src 'self' blob:; frame-ancestors 'none'",
                    "Cache-Control":"no-store"})(scope,receive,send)
        if not secrets.compare_digest(headers.get(b"authorization",b""),self.expected):
            return await Response(status_code=401)(scope,receive,send)
        if path=="/v1/paired" and scope["method"]=="GET":
            from starlette.responses import JSONResponse
            return await JSONResponse({"service":"everling","version":1})(scope,receive,send)
        if path not in {"/v1/state","/v1/mind","/v1/chat","/v1/visit","/v1/gallery","/v1/dashboard","/v1/history","/v1/livestream"} and not path.startswith("/v1/gallery/"):
            return await Response(status_code=403)(scope,receive,send)
        headers.pop(b"authorization",None)
        headers.pop(b"origin",None)
        headers[b"host"]=b"127.0.0.1"
        await self.app(dict(scope,headers=list(headers.items())),receive,send)
