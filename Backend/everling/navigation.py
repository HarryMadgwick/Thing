"""The player loads this same resource. Edges are clear walking corridors."""
import json
from pathlib import Path
from math import hypot
from heapq import heappop, heappush
from functools import cache

WORLD = json.loads((Path(__file__).resolve().parents[2] /
                    "Assets/Everling/Resources/MeadowMap.json").read_text())
NODES = {node["id"]:node for node in WORLD["nodes"]}
# The annex is a dead end. Only expose rooms after their floors exist.
BASE_NODES=tuple(NODES)
NODES["hearth"]={**NODES["hearth"],"links":[*NODES["hearth"]["links"],"passage"]}
for key,x,z,links in [
    ("passage",-4.48,7.25,["hearth","threshold"]),
    ("threshold",-4.48,9.65,["passage","nursery"]),
    ("nursery",-4.48,11.4,["threshold","nest"]),
    ("nest",-2.95,11.4,["nursery","games"]),
    ("games",1.1,11.4,["nest"])]:
    NODES[key]=dict(id=key,x=x,z=z,links=links)


def accessible(s,key):
    return key in BASE_NODES or (key in NODES and s.family.rooms >= (2 if key=="games" else 1))


PLACES = dict(build_oven="kitchen",bake="kitchen",swim="pond",swing="beach",make_farm="lagoon",sow="lagoon",reap="lagoon",
              build_mill="trail",mill="trail",catch_flies="grove",release="grove",fly_kite="ridge",stargaze="bluff",bridge="pond",fish="pier",roll_snow="clearing",snowman="clearing",draw_map="studio",reclaim="mural",extend="mural",make_bed="nest",incubate="nest",sew="hearth",watch_rain="kitchen",sail="pier",plant_berries="garden",pick_berries="garden",shop="path",hang_chimes="cottage",plant="garden",water="garden",harvest="garden",gather="grove",build="cottage",
              paint="pond",compose="grove",write="studio",eat="kitchen", drink="pond", sleep="bedroom", rest="grove",
              imagine="shore", sing="grove", play="clearing")


def position(key, s=None):
    if key == "pier" and s is not None:
        return 0.0, -14.65 - 3.0 * s.purse.expansions
    return NODES[key]["x"], NODES[key]["z"]


@cache
def route(start, end):
    queue = [(0, start, ())]
    visited = set()
    while queue:
        distance, key, path = heappop(queue)
        if key == end:
            return path
        if key in visited:
            continue
        visited.add(key)
        x,z = position(key)
        for link in NODES[key]["links"]:
            a,b = position(link)
            heappush(queue, (distance+hypot(a-x,b-z), link, path+(link,)))
    raise ValueError("Disconnected meadow")


def direction(index):
    # Four islands per row, winding back and forth to keep neighbours adjacent.
    if index%4==0:return 0,1
    return (-1 if index//4%2 else 1),0


def waypoint(s,key):
    if key in NODES:return position(key, s)
    dx,dz=direction(s.trail)
    scale={"bank":12,"span":17,"landfall":-12}[key]
    return dx*scale,dz*scale


def _blocked(x, z, s, sx, sz, tx, tz):
    if hypot(x - sx, z - sz) < 0.85 or hypot(x - tx, z - tz) < 0.85:
        return False
    from .island import radius
    rad = radius(s)
    pier_end = -15.3 - 3.0 * s.purse.expansions
    in_pier = abs(x) < 0.72 and pier_end <= z <= -11.5
    if hypot(x, z) > rad - 0.35 and not in_pier:
        return True
    # Cottage walls (allow interior, front door, and annex passage)
    in_main = -6.85 < x < 0.85 and 3.75 < z < 9.25
    in_door = abs(x + 3.0) < 0.65 and 2.9 <= z <= 3.9
    in_annex = False
    if s.family.rooms > 0:
        east = 2.5 if s.family.rooms == 2 else -0.8
        in_passage = abs(x + 4.48) < 0.55 and 9.0 <= z <= 10.1
        in_annex = in_passage or (-5.45 < x < east and 9.55 < z < 13.7)
    if -7.5 < x < 1.5 and 3.15 < z < 9.75 and not (in_main or in_door or in_annex):
        return True
    if s.family.rooms > 0 and -6.1 < x < 3.2 and 9.65 <= z < 14.3 and not in_annex:
        return True
    # Pond (unless footbridge is built)
    if hypot(x - 3.8, z + 1.4) < 1.25 and not (s.island.bridges > 0 and abs(z + 1.4) < 0.55):
        return True
    from .workshop import FIXED
    for ox, oz, orad in FIXED:
        if hypot(x - ox, z - oz) < orad + 0.25:
            return True
    return False


def _line_clear(a, b, s, sx, sz, tx, tz):
    dist = hypot(b[0] - a[0], b[1] - a[1])
    steps = max(1, int(dist / 0.45))
    for i in range(1, steps):
        u = i / steps
        if _blocked(a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u, s, sx, sz, tx, tz):
            return False
    return True


def find_path(s, tx, tz):
    sx, sz = s.x, s.z
    if hypot(tx - sx, tz - sz) < 0.05:
        return []
    if _line_clear((sx, sz), (tx, tz), s, sx, sz, tx, tz):
        return [(tx, tz)]
    step = 0.75
    gx, gz = round(tx / step), round(tz / step)
    start_cell = (round(sx / step), round(sz / step))
    queue = [(hypot(tx - sx, tz - sz), 0.0, start_cell)]
    came_from = {start_cell: None}
    cost_so_far = {start_cell: 0.0}
    neighbors = ((1,0,1.0),(-1,0,1.0),(0,1,1.0),(0,-1,1.0),(1,1,1.414),(1,-1,1.414),(-1,1,1.414),(-1,-1,1.414))
    best_cell = start_cell
    best_dist = hypot(tx - sx, tz - sz)
    expansions = 0
    while queue and expansions < 2400:
        _, g, cur = heappop(queue)
        if cur == (gx, gz):
            best_cell = cur
            break
        expansions += 1
        cx, cz = cur[0] * step, cur[1] * step
        d_goal = hypot(tx - cx, tz - cz)
        if d_goal < best_dist:
            best_dist = d_goal
            best_cell = cur
        if d_goal < step * 0.9:
            best_cell = cur
            break
        for dx, dz, w in neighbors:
            nxt = (cur[0] + dx, cur[1] + dz)
            nx, nz = nxt[0] * step, nxt[1] * step
            if _blocked(nx, nz, s, sx, sz, tx, tz):
                continue
            new_cost = g + w * step
            if nxt not in cost_so_far or new_cost < cost_so_far[nxt]:
                cost_so_far[nxt] = new_cost
                came_from[nxt] = cur
                heappush(queue, (new_cost + hypot(tx - nx, tz - nz), new_cost, nxt))
    raw = []
    cur = best_cell
    while cur is not None and cur != start_cell:
        raw.append((cur[0] * step, cur[1] * step))
        cur = came_from.get(cur)
    raw.reverse()
    raw.append((tx, tz))
    # String-pull smoothing
    smooth = []
    anchor = (sx, sz)
    i = 0
    while i < len(raw):
        j = len(raw) - 1
        while j > i and not _line_clear(anchor, raw[j], s, sx, sz, tx, tz):
            j -= 1
        smooth.append(raw[j])
        anchor = raw[j]
        i = j + 1
    return smooth


def plan(s):
    start = s.destination
    from .homestead import destination
    if s.action=="explore" and s.advice and s.advice.running and s.advice.request.place:
        dest=s.advice.request.place
    elif s.action == "explore":
        # Revisit rewarding places, but favour unexplored areas and avoid recent stops.
        from random import Random
        rng=Random(s.seed+s.seq)
        recent=[e.place for e in s.mind.episodes[-4:]]
        def interest(k):
            novelty=1/(1+s.home.visits.get(k,0))
            return 2*novelty+s.home.memories.get(k,0)*.45-.65*recent.count(k)+rng.random()
        dest=max((k for k in NODES if accessible(s,k) and k!=start and k not in ("hall","path","mural")),key=interest)
    else:
        dest=destination(s) or PLACES[s.action]
        from .workshop import destination as custom
        if s.action=="rest" and s.island.bench and not custom(s):
            dest="hearth" if s.island.weather=="Rain" or s.island.minute>1140 else "cottage"
        elif s.action in ("paint","compose") and not custom(s) and s.island.weather in ("Rain","Mist"):
            dest="studio"
    s.destination = dest
    s.trail=0
    s.crossing=None
    s.section=0
    from .workshop import approach
    end=approach(s)
    tx,tz = end if end else position(dest, s)
    path = find_path(s, tx, tz)
    if path:
        s.waypoints = [[round(px, 2), round(pz, 2)] for px, pz in path]
        s.route = [dest]
        s.target_x, s.target_z = s.waypoints[0]
    else:
        s.waypoints = []
        s.route = []
        s.target_x, s.target_z = tx, tz


def walk(s):
    dx, dz = s.target_x-s.x, s.target_z-s.z
    length = hypot(dx,dz)
    indoor_dest = s.destination in ("hall","kitchen","studio","hearth","bedroom","mural") or s.destination not in BASE_NODES
    speed=.68 if (s.home.workshop.cargo and "furniture" not in s.purse.owned) or s.home.moving_to or indoor_dest else 1.03
    if length > speed:
        s.x += speed*dx/length
        s.z += speed*dz/length
    else:
        s.x,s.z = s.target_x,s.target_z
        if s.waypoints:
            s.waypoints.pop(0)
            if s.waypoints:
                s.target_x, s.target_z = s.waypoints[0]
            else:
                s.route.clear()
        elif s.route:
            s.route.pop(0)
            if s.route:
                s.target_x, s.target_z = waypoint(s, s.route[0])
