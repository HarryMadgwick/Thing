"""Home improvements, incubation and an independent companion clock."""
from math import hypot
from pydantic import BaseModel, Field
from .navigation import route, position
from .homestead import record


class Household(BaseModel):
    planned: bool = False
    requested_rooms: int = Field(0,ge=0,le=2)
    land: int = Field(0,ge=0,le=2)
    rooms: int = Field(0,ge=0,le=2)
    bed: bool = False
    hatch_at: int = 0
    name: str = ""
    activity: str = ""
    place: str = "nest"
    path: list[str] = Field(default_factory=list)
    x: float = -2.95
    z: float = 11.4
    energy: float = Field(90,ge=0,le=100)
    hunger: float = Field(20,ge=0,le=100)
    until: int = 0
    bond: int = 0
    last_game: int = 0
    met: bool = False


# The two footprints are adjacent to the back wall and to each other.
def needs_land(f):
    west,east=((-5.85,-.45),(-.45,2.95))[f.rooms]
    return f.land<=f.rooms and max(hypot(x,14.1) for x in (west,east))>13.1


def project(s):
    f=s.family
    if not f.planned:return None
    if not f.rooms or (f.rooms==1 and (f.bond>=2 or f.requested_rooms==2)):
        if needs_land(f):return "reclaim"
        return "extend" if s.island.wood>=4 else "gather"
    if not f.bed:return "make_bed" if s.island.wood>=2 else "gather"
    if "friend" in s.purse.owned and not f.hatch_at and not f.name:return "incubate"


def score(s,scores):
    task=project(s)
    if task:scores[task]=67
    f=s.family
    if f.name and f.energy>24 and f.hunger<76 and f.activity!="sleeping":
        scores["together"]=min(62,(s.seq-f.last_game)/9+s.needs["loneliness"]*.42)


def explain(s):
    f=s.family
    task=project(s)
    if task:
        room="playroom" if f.rooms else "bedroom"
        s.home.project={"reclaim":f"Extend the north shore for a {room}",
            "extend":f"Build a {room} onto the cottage",
            "make_bed":"Make a separate bed for my friend",
            "gather":f"Gather building wood ({s.island.wood}/{2 if f.rooms and not f.bed else 4})",
            "incubate":"Carry the egg home and keep it warm"}[task]
        if s.action==task:s.home.intention=s.home.project
    if s.action=="together":s.home.intention=f"Let's play, {f.name}!"


def finish(s):
    f=s.family
    a=s.action
    if a=="together" and f.name:
        f.met=False
        f.last_game=s.seq
        return
    if a!=project(s):return
    if a=="reclaim":
        f.land+=1
        record(s,"I packed soil and stone along the shore to make room for the cottage.")
    elif a=="extend":
        s.island.wood-=4
        f.rooms+=1
        record(s,"I added a "+("bedroom" if f.rooms==1 else "playroom")+" to our cottage.")
    elif a=="make_bed":
        s.island.wood-=2
        f.bed=True
        record(s,"I made a little bed just for my friend.")
    elif a=="incubate":
        f.hatch_at=s.seq+45
        f.activity="incubating"
        record(s,"I tucked the egg into its warm nest.")


def advance(s):
    f=s.family
    if not f.name:
        if not f.hatch_at or s.seq<f.hatch_at:return
        f.name=("Moss","Poppy","Fern","Bramble")[s.seed%4]
        f.activity="stretching"
        f.until=s.seq+10
        record(s,f"The egg hatched! Welcome home, {f.name}.",fulfills="friend")
        return
    f.hunger=min(100,f.hunger+.16)
    f.energy=max(0,f.energy-.12)
    arrived=False
    if f.path:
        x,z=position(f.path[0])
        distance=hypot(x-f.x,z-f.z)
        if distance>.81:
            f.x+=.81*(x-f.x)/distance
            f.z+=.81*(z-f.z)/distance
            return
        f.x,f.z=x,z
        f.place=f.path.pop(0)
        if f.path:return
        f.until=0
        arrived=True
    invited=s.action=="together" and s.destination in ("games","clearing")
    if f.activity=="sleeping" and f.energy<98:
        f.energy=min(100,f.energy+3)
        return
    if f.activity=="eating" and f.until>s.seq:return
    if f.energy<18:
        dest,activity="nest","sleeping"
    elif f.hunger>=80:
        dest,activity="kitchen","eating"
    elif invited:
        dest,activity=s.destination,"playing"
    elif not s.section and s.action=="explore" and s.crossing is None and s.destination in ("clearing","grove","pond","garden","shore","orchard","ridge","beach"):
        dest,activity=s.destination,"walking together"
    elif arrived:
        dest,activity=f.place,"exploring"
    elif s.seq<f.until:return
    else:
        choices=["grove","shore","hearth","clearing","garden"]
        if f.rooms==2:choices.append("games")
        dest=choices[(s.seq+s.seed)%len(choices)]
        activity="exploring"
    if dest!=f.place:
        f.path=list(route(f.place,dest))
        f.activity="walking"
        return
    if activity=="eating":
        if s.island.food:s.island.food-=1
        else:s.island.last_change=f"{f.name} found wild berries while the garden grows."
        f.hunger=0
    if activity=="playing" and not s.route and not s.section:
        if not f.met:
            f.met=True
            f.bond+=1
            record(s,f"{f.name} and I played together at the {dest}.")
        s.needs["loneliness"]=max(0,s.needs["loneliness"]-3)
        s.needs["social"]=min(100,s.needs["social"]+3)
    f.activity=activity
    f.until=s.seq+(10 if activity=="eating" else 28)
