"""Self-contained mobile-friendly web companion for Everling. Zero external dependencies."""
import json
from .navigation import NODES


def web_page():
    nodes_json = json.dumps({k: {"x": v["x"], "z": v["z"]} for k, v in NODES.items()})
    return f"""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1,maximum-scale=1,user-scalable=no">
<title>Everling — Web Companion</title>
<style>
:root{{--bg:#132629;--panel:#1c3538;--card:#234145;--ink:#f5eedc;--muted:#9ec6bd;--accent:#e9a746;--good:#7bc47f;--border:#355c60}}
*{{box-sizing:border-box}}
body{{margin:0;background:var(--bg);color:var(--ink);font:15px/1.45 system-ui,-apple-system,sans-serif;min-height:100dvh;display:flex;flex-direction:column}}
header{{padding:10px 14px;background:var(--panel);border-bottom:1px solid var(--border);display:flex;align-items:center;justify-content:space-between;gap:8px}}
header .title{{font-weight:700;font-size:17px;letter-spacing:.02em}}
header .meta{{font-size:12px;color:var(--muted)}}
main{{flex:1;max-width:760px;width:100%;margin:0 auto;padding:12px;display:flex;flex-direction:column;gap:12px}}
.tabs{{display:grid;grid-template-columns:repeat(5,1fr);gap:6px}}
.tabs button{{padding:8px 4px;border-radius:10px;border:1px solid var(--border);background:var(--panel);color:var(--muted);font:inherit;font-size:13px;font-weight:600;cursor:pointer}}
.tabs button.active{{background:var(--accent);color:#1f180c;border-color:var(--accent)}}
.card{{background:var(--panel);border:1px solid var(--border);border-radius:14px;padding:12px}}
.hidden{{display:none!important}}
canvas{{width:100%;aspect-ratio:1.25;border-radius:12px;background:#68b7be;display:block;touch-action:none;cursor:pointer}}
.row{{display:flex;align-items:center;justify-content:space-between;gap:8px;flex-wrap:wrap}}
.btn{{padding:9px 14px;border-radius:10px;border:1px solid var(--border);background:var(--card);color:var(--ink);font:inherit;font-weight:600;cursor:pointer}}
.btn.primary{{background:var(--accent);color:#1f180c;border-color:var(--accent)}}
.btn:disabled{{opacity:.45;cursor:not-allowed}}
input[type=text],input[type=password]{{width:100%;padding:10px 12px;border-radius:10px;border:1px solid var(--border);background:#0f2023;color:var(--ink);font:inherit}}
.chat-log{{display:flex;flex-direction:column;gap:8px;max-height:48dvh;overflow-y:auto;margin-bottom:10px}}
.msg{{padding:9px 12px;border-radius:12px;max-width:88%}}
.msg.user{{align-self:flex-end;background:#2f5459}}
.msg.bot{{align-self:flex-start;background:var(--card);border:1px solid var(--border)}}
.bar-wrap{{margin:6px 0}}
.bar-label{{display:flex;justify-content:space-between;font-size:13px;color:var(--muted)}}
.bar{{height:8px;background:#0f2023;border-radius:99px;overflow:hidden;margin-top:3px}}
.bar>i{{display:block;height:100%;background:var(--good)}}
.gallery-grid{{display:grid;grid-template-columns:repeat(auto-fill,minmax(160px,1fr));gap:10px}}
.work{{background:var(--card);border:1px solid var(--border);border-radius:10px;padding:8px;font-size:13px}}
.work img{{width:100%;border-radius:6px;display:block;margin-bottom:6px}}
.pill{{display:inline-block;padding:2px 8px;border-radius:99px;background:var(--card);border:1px solid var(--border);font-size:12px;color:var(--muted)}}
</style>
</head>
<body>
<header>
  <div>
    <div class="title" id="hdr-name">Everling</div>
    <div class="meta" id="hdr-sub">Connecting...</div>
  </div>
  <button class="btn" id="btn-auth" style="padding:6px 10px;font-size:12px">Key</button>
</header>

<main>
  <section id="auth-box" class="card hidden">
    <h3 style="margin:0 0 6px">Connect to Everling</h3>
    <p style="margin:0 0 10px;color:var(--muted);font-size:13px">Enter your server pairing key (<code>Data/remote.key</code>) to check in on your Everling remotely.</p>
    <div class="row">
      <input id="key-input" type="password" placeholder="Paste remote.key here" style="flex:1">
      <button class="btn primary" id="key-save">Connect</button>
    </div>
    <div id="auth-err" style="color:#f48c7b;font-size:13px;margin-top:6px"></div>
  </section>

  <nav class="tabs" id="nav-tabs">
    <button data-tab="world" class="active">World</button>
    <button data-tab="chat">Chat</button>
    <button data-tab="needs">Needs</button>
    <button data-tab="island">Island</button>
    <button data-tab="gallery">Gallery</button>
  </nav>

  <section id="tab-world" class="card">
    <canvas id="canvas" width="720" height="576"></canvas>
    <div class="row" style="margin-top:10px">
      <div style="flex:1;min-width:180px">
        <div id="world-thought" style="font-size:14px"></div>
        <div id="world-hint" style="font-size:12px;color:var(--muted)">Tap the island to walk your human bean near your Everling.</div>
      </div>
      <div class="row">
        <button class="btn" id="btn-wave">Wave</button>
        <button class="btn primary" id="btn-hug">Hug</button>
      </div>
    </div>
  </section>

  <section id="tab-chat" class="card hidden">
    <div class="chat-log" id="chat-log"></div>
    <form id="chat-form" class="row">
      <input id="chat-input" type="text" maxlength="400" placeholder="Say hello or suggest an activity..." style="flex:1">
      <button class="btn primary" type="submit" id="chat-send">Send</button>
    </form>
  </section>

  <section id="tab-needs" class="card hidden">
    <div class="row" style="margin-bottom:8px">
      <strong id="mind-mood">Mood</strong>
      <span class="pill" id="mind-goal">Goal</span>
    </div>
    <div id="needs-list"></div>
  </section>

  <section id="tab-island" class="card hidden">
    <div id="island-info"></div>
  </section>

  <section id="tab-gallery" class="card hidden">
    <div class="gallery-grid" id="gallery-grid">Loading...</div>
  </section>
</main>

<script>
const NODES = {nodes_json};
let apiKey = localStorage.getItem('everling_key') || '';
let state = null, mind = null, bean = {{x: 1, z: -2}};
let activeTab = 'world';

function headers(extra={{}}) {{
  const h = {{...extra}};
  if (apiKey) h['Authorization'] = 'Bearer ' + apiKey;
  return h;
}}

async function api(path, opts={{}}) {{
  const res = await fetch(path, {{...opts, headers: headers(opts.headers || {{}})}});
  if (res.status === 401) {{
    document.getElementById('auth-box').classList.remove('hidden');
    throw new Error('Unauthorized');
  }}
  return res;
}}

document.getElementById('btn-auth').onclick = () => {{
  document.getElementById('auth-box').classList.toggle('hidden');
}};

document.getElementById('key-save').onclick = async () => {{
  apiKey = document.getElementById('key-input').value.trim();
  localStorage.setItem('everling_key', apiKey);
  document.getElementById('auth-err').textContent = '';
  try {{
    await refresh();
    document.getElementById('auth-box').classList.add('hidden');
  }} catch (e) {{
    document.getElementById('auth-err').textContent = 'Invalid key or server unreachable.';
  }}
}};

document.querySelectorAll('#nav-tabs button').forEach(btn => {{
  btn.onclick = () => {{
    activeTab = btn.dataset.tab;
    document.querySelectorAll('#nav-tabs button').forEach(b => b.classList.toggle('active', b === btn));
    ['world','chat','needs','island','gallery'].forEach(t => {{
      document.getElementById('tab-' + t).classList.toggle('hidden', t !== activeTab);
    }});
    if (activeTab === 'gallery') loadGallery();
  }};
}});

async function refresh() {{
  const r = await api('/v1/state');
  if (!r.ok) return;
  state = await r.json();
  renderHeader();
  renderWorld();
  renderNeeds();
  renderIsland();
  const mr = await api('/v1/mind');
  if (mr.ok) {{
    mind = await mr.json();
    renderChat();
    renderNeeds();
  }}
}}

function renderHeader() {{
  if (!state) return;
  const w = state.island;
  const hh = String(Math.floor(w.minute/60)).padStart(2,'0');
  const mm = String(w.minute%60).padStart(2,'0');
  document.getElementById('hdr-name').textContent = (state.name || 'Hatching') + ' — ' + state.action;
  document.getElementById('hdr-sub').textContent = `Day ${{w.day}} · ${{hh}}:${{mm}} · ${{w.season}} · ${{w.weather}}`;
}}

function drawScene() {{
  const c = document.getElementById('canvas');
  const ctx = c.getContext('2d');
  const W = c.width, H = c.height;
  ctx.clearRect(0,0,W,H);
  if (!state) return;
  const exp = state.purse ? state.purse.expansions : 0;
  const rad = 13.1 + 3.0 * exp;
  const scale = Math.min(W, H) / (rad * 2.55);
  const sx = x => W/2 + x * scale;
  const sy = z => H/2 - z * scale;

  // Ocean
  ctx.fillStyle = state.island.minute < 360 || state.island.minute >= 1080 ? '#1b4754' : '#6ec2c8';
  ctx.fillRect(0,0,W,H);
  // Sand beach
  ctx.fillStyle = '#ead19b';
  ctx.beginPath(); ctx.arc(W/2, H/2, (rad + 0.8)*scale, 0, Math.PI*2); ctx.fill();
  // Grass
  ctx.fillStyle = state.island.season === 'Winter' ? '#cdded8' : state.island.season === 'Autumn' ? '#d4aa55' : '#91bf77';
  ctx.beginPath(); ctx.arc(W/2, H/2, rad*scale, 0, Math.PI*2); ctx.fill();

  // Pier
  ctx.fillStyle = '#ad683c';
  ctx.fillRect(sx(-0.9), sy(-12.2), 1.8*scale, 3.2*scale);

  // Pond
  ctx.fillStyle = '#5bb7c2';
  ctx.beginPath(); ctx.ellipse(sx(3.8), sy(-1.4), 1.9*scale, 1.4*scale, 0, 0, Math.PI*2); ctx.fill();
  if (state.island.bridges > 0) {{
    ctx.fillStyle = '#b56f42';
    ctx.fillRect(sx(2.5), sy(-1.1), 2.6*scale, 0.55*scale);
  }}

  // Cottage
  ctx.fillStyle = '#d9b589';
  ctx.fillRect(sx(-6.9), sy(9.3), 7.8*scale, 5.7*scale);
  ctx.strokeStyle = '#6f4230'; ctx.lineWidth = 3;
  ctx.strokeRect(sx(-6.9), sy(9.3), 7.8*scale, 5.7*scale);

  // Landmarks
  ctx.fillStyle = 'rgba(30,50,40,0.55)';
  ctx.font = '11px system-ui';
  for (const [k, p] of Object.entries(NODES)) {{
    if (['cottage','garden','pond','shore','grove','pier','orchard','bluff','headland'].includes(k)) {{
      ctx.beginPath(); ctx.arc(sx(p.x), sy(p.z), 3, 0, Math.PI*2); ctx.fill();
      ctx.fillText(k, sx(p.x)+5, sy(p.z)+3);
    }}
  }}

  // Companion if hatched
  if (state.family && state.family.name) {{
    ctx.fillStyle = '#e07a5f';
    ctx.beginPath(); ctx.arc(sx(state.family.x), sy(state.family.z), 8, 0, Math.PI*2); ctx.fill();
    ctx.strokeStyle = '#fff'; ctx.lineWidth = 2; ctx.stroke();
  }}

  // Human bean
  ctx.fillStyle = '#e9a746';
  ctx.beginPath(); ctx.arc(sx(bean.x), sy(bean.z), 8, 0, Math.PI*2); ctx.fill();
  ctx.strokeStyle = '#fff'; ctx.lineWidth = 2; ctx.stroke();
  ctx.fillStyle = '#fff'; ctx.fillText('You', sx(bean.x)+10, sy(bean.z)+4);

  // Everling
  ctx.fillStyle = '#2d8a68';
  ctx.beginPath(); ctx.arc(sx(state.x), sy(state.z), 10, 0, Math.PI*2); ctx.fill();
  ctx.strokeStyle = '#fff'; ctx.lineWidth = 2.5; ctx.stroke();
  ctx.fillStyle = '#fff'; ctx.fillText(state.name || 'Everling', sx(state.x)+12, sy(state.z)+4);
}}

function renderWorld() {{
  if (!state) return;
  drawScene();
  const h = state.home;
  const thought = (h.surprise_until > state.seq && h.surprise) ? h.surprise : (h.intention || state.island.last_change || '');
  document.getElementById('world-thought').textContent = thought;
  const dist = Math.hypot(state.x - bean.x, state.z - bean.z);
  document.getElementById('btn-wave').disabled = dist > 4;
  document.getElementById('btn-hug').disabled = dist > 2.3;
}}

document.getElementById('canvas').onclick = (ev) => {{
  if (!state) return;
  const rect = ev.target.getBoundingClientRect();
  const px = (ev.clientX - rect.left) * (ev.target.width / rect.width);
  const py = (ev.clientY - rect.top) * (ev.target.height / rect.height);
  const rad = 13.1 + 3.0 * (state.purse ? state.purse.expansions : 0);
  const scale = Math.min(ev.target.width, ev.target.height) / (rad * 2.55);
  const x = (px - ev.target.width/2) / scale;
  const z = (ev.target.height/2 - py) / scale;
  if (Math.hypot(x, z) <= rad) {{
    bean = {{x: Math.round(x*100)/100, z: Math.round(z*100)/100}};
    renderWorld();
  }}
}};

async function sendVisit(action) {{
  try {{
    const res = await api('/v1/visit', {{
      method: 'POST',
      headers: {{'Content-Type':'application/json'}},
      body: JSON.stringify({{action, section: 0, x: bean.x, z: bean.z}})
    }});
    const data = await res.json();
    document.getElementById('world-hint').textContent = res.ok ? data.reply : (data.detail || 'Move closer or wait a moment.');
    if (res.ok) refresh();
  }} catch (e) {{}}
}}
document.getElementById('btn-wave').onclick = () => sendVisit('wave');
document.getElementById('btn-hug').onclick = () => sendVisit('hug');

function renderChat() {{
  if (!mind || !mind.visitor) return;
  const log = document.getElementById('chat-log');
  const recent = mind.visitor.recent || [];
  log.innerHTML = recent.length ? recent.map(t =>
    `<div class="msg user">${{esc(t.message)}}</div><div class="msg bot">${{esc(t.reply)}}</div>`
  ).join('') : '<div style="color:var(--muted)">No messages yet. Say hello!</div>';
  log.scrollTop = log.scrollHeight;
}}

document.getElementById('chat-form').onsubmit = async (ev) => {{
  ev.preventDefault();
  const input = document.getElementById('chat-input');
  const msg = input.value.trim();
  if (!msg) return;
  const btn = document.getElementById('chat-send');
  btn.disabled = true;
  try {{
    const res = await api('/v1/chat', {{
      method: 'POST',
      headers: {{'Content-Type':'application/json'}},
      body: JSON.stringify({{message: msg}})
    }});
    if (res.ok) {{ input.value = ''; await refresh(); }}
  }} finally {{ btn.disabled = false; }}
}};

function renderNeeds() {{
  if (!state) return;
  document.getElementById('mind-mood').textContent = 'Mood: ' + state.mind.mood;
  document.getElementById('mind-goal').textContent = state.mind.goal || 'Living freely';
  const el = document.getElementById('needs-list');
  el.innerHTML = Object.entries(state.needs).map(([k, v]) => `
    <div class="bar-wrap">
      <div class="bar-label"><span>${{k}}</span><span>${{Math.round(v)}}%</span></div>
      <div class="bar"><i style="width:${{Math.min(100,Math.max(0,v))}}%"></i></div>
    </div>`).join('');
}}

function renderIsland() {{
  if (!state) return;
  const w = state.island, p = state.purse;
  const rad = (13.1 + 3 * (p ? p.expansions : 0)).toFixed(1);
  document.getElementById('island-info').innerHTML = `
    <p><strong>Purse:</strong> ${{p.coins}} gold · <strong>Goal:</strong> ${{p.plan || p.goal}}</p>
    <p><strong>Island radius:</strong> ${{rad}}m (${{p.expansions}} expansions)</p>
    <p><strong>Pantry &amp; Skills:</strong> ${{w.seeds}} seeds · ${{w.food}} food · ${{w.wood}} wood · ${{w.loaves}} loaves · ${{w.fish}} fish · ${{w.swims}} swims · ${{w.swings}} swings · ${{w.stargazed}} stargazes</p>
    <p><strong>Farm</strong> ${{w.farm ? w.field_growth+'% grown' : 'unbuilt'}} / ${{w.wheat}} wheat / ${{w.flour}} flour / ${{w.mill ? 'mill ready' : 'no mill'}} / ${{w.oven ? 'oven ready' : 'no oven'}}</p>
    <p><strong>Outdoors</strong> ${{w.windy ? 'Breezy' : 'Still'}} / ${{w.flights}} kite flights / ${{w.jar}} fireflies in jar / ${{w.releases}} dusk releases</p>
    <p><strong>Latest event:</strong> ${{esc(w.last_change)}}</p>
  `;
}}

async function loadGallery() {{
  const grid = document.getElementById('gallery-grid');
  try {{
    const res = await api('/v1/gallery?limit=12');
    const data = await res.json();
    const items = data.items || [];
    if (!items.length) {{ grid.textContent = 'No works created yet.'; return; }}
    grid.innerHTML = '';
    for (const item of items) {{
      const card = document.createElement('div');
      card.className = 'work';
      card.innerHTML = `<div><strong>${{esc(item.title)}}</strong></div><div style="color:var(--muted);margin-bottom:6px">${{item.kind}} · Day ${{item.day}}</div>`;
      if (item.kind === 'Painting') {{
        const img = document.createElement('img');
        const r = await api(`/v1/gallery/${{item.seq}}/png`);
        if (r.ok) img.src = URL.createObjectURL(await r.blob());
        card.prepend(img);
      }} else if (item.kind === 'Music') {{
        const audio = document.createElement('audio');
        audio.controls = true; audio.style.width = '100%';
        const r = await api(`/v1/gallery/${{item.seq}}/wav`);
        if (r.ok) audio.src = URL.createObjectURL(await r.blob());
        card.appendChild(audio);
      }}
      grid.appendChild(card);
    }}
  }} catch (e) {{}}
}}

function esc(s) {{
  return String(s || '').replace(/[&<>"']/g, m => ({{'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}}[m]));
}}

refresh().catch(() => {{}});
setInterval(() => refresh().catch(() => {{}}), 2000);
</script>
</body>
</html>"""
