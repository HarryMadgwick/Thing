"""24-hour headless WebGL YouTube livestream supervisor. Secrets stay in Data/youtube.key."""
import asyncio
import json
import os
import re
import shutil
import subprocess
import time
from pathlib import Path
from typing import Literal
from pydantic import BaseModel, ConfigDict, Field


KEY_RE = re.compile(r"^[A-Za-z0-9_-]{8,64}$")


class StreamCommand(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)
    action: Literal["start", "stop", "save_key"]
    key: str = Field(default="", max_length=64)


class StreamManager:
    def __init__(self, root: Path, gateway_port: int = 8767):
        self.root = root
        self.gateway_port = gateway_port
        self.key_path = root / "youtube.key"
        self.cfg_path = root / "livestream.json"
        self.enabled = False
        self.last_error = ""
        self.started_at = 0
        self._procs: list[subprocess.Popen] = []
        self._task: asyncio.Task | None = None
        self._load()

    def _load(self):
        if self.cfg_path.is_file():
            try:
                data = json.loads(self.cfg_path.read_text(encoding="utf-8"))
                self.enabled = bool(data.get("enabled", False))
                self.last_error = str(data.get("last_error", ""))
            except (OSError, ValueError):
                pass

    def _save(self):
        self.root.mkdir(parents=True, exist_ok=True)
        self.cfg_path.write_text(
            json.dumps({"enabled": self.enabled, "last_error": self.last_error}),
            encoding="utf-8",
        )

    def has_key(self) -> bool:
        return self.key_path.is_file() and bool(self._read_key())

    def _read_key(self) -> str:
        try:
            k = self.key_path.read_text(encoding="utf-8").strip()
            return k if KEY_RE.fullmatch(k) else ""
        except OSError:
            return ""

    def save_key(self, key: str):
        key = key.strip()
        if not KEY_RE.fullmatch(key):
            raise ValueError("Invalid YouTube stream key format (8-64 alphanumeric, '-' or '_' characters).")
        self.root.mkdir(parents=True, exist_ok=True)
        fd = os.open(self.key_path, os.O_CREAT | os.O_WRONLY | os.O_TRUNC, 0o600)
        with os.fdopen(fd, "w", encoding="utf-8") as f:
            f.write(key)

    def status(self) -> dict:
        running = any(p.poll() is None for p in self._procs)
        return {
            "configured": self.has_key(),
            "enabled": self.enabled,
            "running": running,
            "error": self.last_error,
            "started_at": self.started_at,
        }

    def dependencies(self) -> tuple[dict[str, str], list[str]]:
        bins = {
            "ffmpeg": shutil.which("ffmpeg") or "",
            "xvfb": shutil.which("Xvfb") or "",
            "browser": shutil.which("google-chrome") or shutil.which("chromium") or shutil.which("chromium-browser") or "",
        }
        missing = [k for k, v in bins.items() if not v]
        return bins, missing

    def _stop_procs(self):
        for p in reversed(self._procs):
            if p.poll() is None:
                p.terminate()
                try:
                    p.wait(timeout=3)
                except subprocess.TimeoutExpired:
                    p.kill()
        self._procs.clear()

    def _launch_pipeline(self):
        bins, missing = self.dependencies()
        if missing:
            raise RuntimeError(f"Missing on server: {', '.join(missing)}. Install ffmpeg, xvfb, and chromium.")
        yt_key = self._read_key()
        if not yt_key:
            raise RuntimeError("No YouTube stream key saved.")
        rkey_path = self.root / "remote.key"
        rkey = rkey_path.read_text(encoding="utf-8").strip() if rkey_path.is_file() else ""
        url = f"http://127.0.0.1:{self.gateway_port}/?stream=1" + (f"&key={rkey}" if rkey else "")
        display = ":99"
        env = {**os.environ, "DISPLAY": display}
        log_path = self.root / "livestream.log"
        log_file = log_path.open("a", encoding="utf-8", buffering=1)
        xvfb = subprocess.Popen([bins["xvfb"], display, "-screen", "0", "640x360x24", "-nolisten", "tcp"],
                                stdout=log_file, stderr=log_file)
        time.sleep(1.0)
        browser = subprocess.Popen([
            bins["browser"], "--no-sandbox", "--disable-dev-shm-usage", "--disable-gpu-sandbox",
            "--no-first-run", "--user-data-dir=/tmp/everling-stream-profile",
            "--use-gl=angle", "--use-angle=swiftshader", "--enable-webgl",
            "--ignore-gpu-blocklist", "--autoplay-policy=no-user-gesture-required",
            "--force-device-scale-factor=1", "--window-size=640,360", "--window-position=0,0", "--kiosk", f"--app={url}",
        ], env=env, stdout=log_file, stderr=log_file)
        ffmpeg = subprocess.Popen([
            bins["ffmpeg"], "-y",
            "-f", "x11grab", "-draw_mouse", "0", "-video_size", "640x360", "-framerate", "20", "-i", display,
            "-f", "lavfi", "-i", "anullsrc=channel_layout=stereo:sample_rate=44100",
            "-vf", "scale=1280:720:flags=bilinear",
            "-c:v", "libx264", "-preset", "ultrafast", "-threads", "2", "-b:v", "2500k", "-maxrate", "2500k",
            "-bufsize", "5000k", "-pix_fmt", "yuv420p", "-g", "40",
            "-c:a", "aac", "-b:a", "128k", "-f", "flv",
            f"rtmp://a.rtmp.youtube.com/live2/{yt_key}",
        ], env=env, stdout=log_file, stderr=log_file)
        self._procs = [xvfb, browser, ffmpeg]
        self.started_at = int(time.time())
        self.last_error = ""

    async def _supervise(self):
        while self.enabled:
            try:
                if not self._procs or any(p.poll() is not None for p in self._procs):
                    self._stop_procs()
                    self._launch_pipeline()
                    self._save()
            except Exception as exc:
                self.last_error = str(exc)
                self._stop_procs()
                self.enabled = False
                self._save()
                return
            await asyncio.sleep(5)

    async def start(self, key: str = ""):
        if key.strip():
            self.save_key(key)
        if not self.has_key():
            raise ValueError("Enter a YouTube stream key first.")
        _, missing = self.dependencies()
        if missing:
            msg = f"Missing on server: {', '.join(missing)}. Install ffmpeg, xvfb, and chromium."
            self.last_error = msg
            self._save()
            raise RuntimeError(msg)
        self.enabled = True
        self.last_error = ""
        self._save()
        if not self._task or self._task.done():
            self._task = asyncio.create_task(self._supervise())
        return self.status()

    async def stop(self):
        self.enabled = False
        self._save()
        if self._task and not self._task.done():
            self._task.cancel()
            try:
                await self._task
            except asyncio.CancelledError:
                pass
        self._stop_procs()
        return self.status()

    def resume_if_enabled(self):
        if self.enabled and self.has_key() and (not self._task or self._task.done()):
            self._task = asyncio.create_task(self._supervise())
