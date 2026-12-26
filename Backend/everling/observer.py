"""Local read-only observation. No transcript, external resources or client scripts."""
from html import escape
from .navigation import NODES


def page(s):
    w=s.island
    location="Walking to the "+s.destination if s.route else s.action.capitalize()+" · "+s.destination
    from .island import radius
    scale=13.1/radius(s)
    def point(x,z):
        return f"left:{50+x*3.15*scale:.1f}%;top:{50-z*3.05*scale:.1f}%"
    places="".join(f'<span style="{point(p["x"],p["z"])}">{escape(key)}</span>' for key,p in NODES.items() if key in ("cottage","orchard","pier","pinewood","bluff","ridge","headland","lagoon","willows"))
    return f"""<!doctype html><html lang="en"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1"><meta http-equiv="refresh" content="5">
<title>Everling | {escape(s.name or 'Hatching')}</title>
<style>
body{{margin:0;background:#102e32;color:#f7f4e3;font:16px/1.5 system-ui}}
main{{max-width:680px;margin:auto;padding:5vh 6vw}}header,footer{{color:#a1d7c6;letter-spacing:.12em;font-size:12px}}
h1{{font:normal 46px Georgia;margin:12px 0}}h2{{font-size:13px;letter-spacing:.1em;color:#99cdb9}}
figure{{margin:24px 0;position:relative;aspect-ratio:1.85;border-radius:28px;background:#88c9ca;overflow:hidden}}
figure:before{{content:'';position:absolute;inset:4% 6%;background:#c2d794;border-radius:50%;border:8px solid #eed9a5}}
span,b{{position:absolute;transform:translate(-50%,-50%);color:#294e42;font-size:13px}}
b{{height:18px;width:18px;background:#165750;border-radius:50%;border:4px solid white;box-shadow:0 2px 8px #29574666}}
section{{border-top:1px solid #487072;padding:4px 0 18px}}footer{{margin-top:16px}}
</style></head><body><main>
<header>EVERLING &nbsp; / &nbsp; {escape(w.season.upper())} &nbsp; DAY {w.day} &nbsp; {w.minute//60:02}:{w.minute%60:02} &nbsp; {escape(w.weather.upper())}</header>
<h1>{escape(s.name or 'An egg')}</h1>{escape(location)} · {escape(s.mind.mood)}
<figure aria-label="Map of the island">{places}<b style="{point(s.x,s.z)}"></b></figure>
<section><h2>CURRENT GOAL</h2>{escape(s.mind.goal)}</section>
<section><h2>ON THE ISLAND</h2>{escape(w.last_change)}<br>Garden {w.growth}% · {w.food} carrots · {w.seeds} seeds · {w.wood} branches</section>
<section><h2>STUDIO · {w.completed} WORKS</h2>{escape(w.title or 'Waiting for the first project')}</section>
<footer>LOCAL OBSERVER &nbsp; / &nbsp; UPDATES EVERY FIVE SECONDS</footer>
</main></body></html>"""
