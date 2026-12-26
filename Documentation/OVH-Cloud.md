# Running Everling on an OVH Cloud Server

You can run the Everling Python backend 24/7 on an OVHcloud VPS (Ubuntu/Debian) and check in on your Everling from your phone's browser via the built-in Web Companion (`/web` or `/`), without needing to run the Unity `.exe` on a PC.

All Everling backend listeners remain strictly loopback-only (`127.0.0.1:8765` and `127.0.0.1:8767`). To access your Everling securely from anywhere in the world, place an HTTPS reverse proxy (such as **Caddy**) in front of `127.0.0.1:8767`.

---

## 1. Prepare the OVH VPS

SSH into your OVH server and install Python 3.12+ (with `venv`) and Git:

```bash
sudo apt update && sudo apt install -y python3 python3-venv python3-pip git
```

Clone or copy your Everling repository onto the server (e.g. `/opt/everling`), then create a virtual environment and install dependencies:

```bash
cd /opt/everling
python3 -m venv .venv
source .venv/bin/activate
pip install -r Backend/requirements.txt
```

*(Optional)* If you have an existing save from your PC, copy `Data/saves/life.sqlite` to `/opt/everling/Data/saves/life.sqlite` before starting the service.

---

## 2. Create a `systemd` Service

Create `/etc/systemd/system/everling.service` so Everling runs continuously in the background and restarts automatically on reboot:

```ini
[Unit]
Description=Everling Autonomous Life Backend
After=network.target

[Service]
Type=simple
User=ubuntu
WorkingDirectory=/opt/everling
Environment=EVERLING_OFFLINE_SECONDS=604800
ExecStart=/opt/everling/.venv/bin/python -m Backend.server
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
```

Enable and start the service:

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now everling
sudo systemctl status everling
```

Verify the pairing key was generated:

```bash
cat /opt/everling/Data/remote.key
```

Keep this key private — anyone with this key can view your Everling, chat, and wave/hug.

---

## 3. Expose the Web Companion over HTTPS (Caddy)

Point a domain or subdomain (e.g., `everling.yourdomain.com`) to your OVH server's public IPv4 address.

Install Caddy:

```bash
sudo apt install -y debian-keyring debian-archive-keyring apt-transport-https curl
curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | sudo gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' | sudo tee /etc/apt/sources.list.d/caddy-stable.list
sudo apt update && sudo apt install -y caddy
```

Edit `/etc/caddy/Caddyfile`:

```caddyfile
everling.yourdomain.com {
    reverse_proxy 127.0.0.1:8767
}
```

Reload Caddy:

```bash
sudo systemctl reload caddy
```

Make sure ports `80` and `443` are open in your OVH firewall / `ufw` (do **not** open `8765` or `8767` publicly):

```bash
sudo ufw allow 22/tcp
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp
sudo ufw enable
```

---

## 4. Check In From Your Phone

1. Open `https://everling.yourdomain.com` on your phone's browser (or `http://127.0.0.1:8765/web` if testing locally).
2. Tap **Key** (or use the prompt) and paste the contents of `Data/remote.key`.
3. From your phone you can:
   - Watch your Everling walk around the island in real time, see its current activity and thought bubble.
   - Tap anywhere on the island to walk your **Human bean** over and press **Wave** or **Hug**.
   - Open **Chat** to talk or suggest activities.
   - Check **Needs**, **Island** (purse, pantry, expansions, skills), and **Gallery** (paintings and music).

---

## 5. Full 3D Unity WebGL Build (Optional)

By default, `/` serves the lightweight 2D Web Companion. If you want the **full 3D Unity client** at `https://everling.yourdomain.com/`:

1. On your Windows PC, open **Unity Hub** → **Installs** → gear icon on **6000.7.1f1** → **Add modules** → install **WebGL Build Support**.
2. In the Unity Editor, run **Everling > Build WebGL** (this builds into `Builds/WebGL/`).
3. Upload the `Builds/WebGL` folder to `/opt/everling/Builds/WebGL` on your OVH server (for example with `scp -r Builds/WebGL root@your-ovh-ip:/opt/everling/Builds/`).
4. Open `https://everling.yourdomain.com/` — `Gateway` automatically serves `Builds/WebGL/index.html` (the 2D companion remains available at `/web`). Enter your `Data/remote.key` at the in-game prompt to connect.

---

## 6. 24-Hour YouTube Livestream (Optional)

You can stream your Everling's WebGL 3D view continuously to YouTube with all interactive UI hidden (`?stream=1`):

1. Install `ffmpeg`, `xvfb`, and `chromium` on your OVH server:
   ```bash
   sudo apt update && sudo apt install -y ffmpeg xvfb chromium
   ```
   *(On Ubuntu, if `chromium` isn't in apt, use `sudo apt install -y chromium-browser` or Google Chrome.)*
2. Make sure `Builds/WebGL/` is uploaded to `/opt/everling/Builds/WebGL/`.
3. In Everling (WebGL or desktop), open **Talk & journal → Settings → YouTube 24h Livestream**, paste your YouTube stream key, and click **Start 24h stream**.
   - The key is saved with `0600` permissions in `Data/youtube.key` on the server (never returned over the API).
   - The backend supervises `Xvfb` + headless `chromium` (loading `http://127.0.0.1:8767/?stream=1&key=...` in Cinema camera mode with UI hidden) + `ffmpeg` streaming 1280×720@30fps to `rtmp://a.rtmp.youtube.com/live2/<key>`.

---

## 7. Optional: Local LLM (Ollama) on OVH

Everling's deterministic dialogue and autonomous simulation work out of the box with zero GPU. If your OVH instance has enough RAM or a GPU and you want LLM-powered chat:

```bash
curl -fsSL https://ollama.com/install.sh | sh
ollama pull qwen3:8b
```

Ollama binds to `127.0.0.1:11434` by default, which Everling detects automatically once selected in the journal or via `/v1/model`.
