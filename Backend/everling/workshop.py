"""Continuous placement and persistent, incremental construction."""
from math import hypot, sin, cos, radians
from random import Random
from pydantic import BaseModel, Field, model_validator
from .wishes import GAPS, clean_board, wish, topic_of
from .navigation import BASE_NODES, NODES, WORLD, position

class Spot(BaseModel):
    kind: str
    x: float
    z: float
    yaw: float = 0
    size: float = 1
    height: float = 0
    water: int = Field(0,ge=0,le=100)
    near: str = "clearing"

class Workshop(BaseModel):
    sheltered: list[str] = Field(default_factory=list)
    furniture: list[Spot] = Field(default_factory=list)
    earth: list[Spot] = Field(default_factory=list)
    parts: list[Spot] = Field(default_factory=list)
    pending: list[Spot] = Field(default_factory=list)
    target: Spot | None = None
    cargo: str = ""
    moves: int = 0
    edits: int = 0
    due: int = 0
    revision: int = 0
    requests: list[str] = Field(default_factory=list)
    fulfilled: dict[str,int] = Field(default_factory=dict)
    topics: list[str] = Field(default_factory=list)
    next_note: int = 0
    next_inspiration: int = 0
    batches: list[int] = Field(default_factory=list)
    purpose: str = ""

    @model_validator(mode="after")
    def migrate_wishes(self):
        self.requests=clean_board(self.requests,self.fulfilled)
        return self

    def fulfill(self, topic, tick):
        """Remember an achieved ability, even if the wish was off the visible board."""
        if topic not in GAPS:
            raise ValueError("Unknown wish topic")
        if topic in self.fulfilled:
            return False
        self.fulfilled[topic]=tick
        before=len(self.requests)
        self.requests=clean_board(self.requests,self.fulfilled)
        if len(self.requests)==before:
            return False
        self.next_note=max(self.next_note,tick+60)
        return True

START = {"bench":(-1.54,2.18,"cottage"),"desk":(.61,6,"studio"),
         "piano":(.32,8.32,"studio"),"bed":(-5.88,7.76,"bedroom")}
RADII = {"bench":.71,"desk":1.14,"piano":.92,"bed":1.74,"lantern":.36,"flowerpot":.36}
INDOOR = {"hall","hearth","kitchen","bedroom","studio","mural"}
FIXED = [(6.0,-4.05,1.49),(-8,-2.95,.72),(1,-10,.75),(-6.05,-1.25,1.35),(-6.65,-5.45,1.05),(-4.8,-5.35,1.05),(4.48,-1.4,1.75),(-4.5,-1.25,1.6),(-6.7,5,1.35),(-1.1,9,.9),
         (-4.5,8.9,.5),(-7.5,2.6,1.3),(-6,-8.8,1.45),(8,4,.9),
         *((t["x"],t["z"],.68) for t in WORLD["trees"])]
FIXED += [(x,z,.68) for x,z in [(-10,4),(-11.4,-.6),(-9.8,-2.2),(-7.9,-7.5),(-8.96,8.45),
    (-4.6,10.82),(-2,11.45),(.6,11.61),(2.69,9.11),(5.63,9.82),(7.61,8.08),(10,3.16),
    (6.21,1.42),(4.21,1.32),(10.46,-4.39),(8.3,-7.47),(-10.4,-5.94),(6.24,-9.1)]]

def segment(x,z,a,b):
    dx,dz=b[0]-a[0],b[1]-a[1]
    u=max(0,min(1,((x-a[0])*dx+(z-a[1])*dz)/(dx*dx+dz*dz or 1)))
    return hypot(x-a[0]-u*dx,z-a[1]-u*dz)

ROADS=[(position(k),position(j)) for k,n in NODES.items() for j in n["links"] if k<j]

def furniture(w,key):
    return next((p for p in w.furniture if p.kind==key),None)

def find_space(s,kind,r,zone=""):
    w=s.home.workshop
    if kind in w.sheltered and not zone:return None
    rng=Random(s.seed+s.seq)
    blocks=FIXED.copy()
    for k,(x,z,_) in START.items():
        if not furniture(w,k):
            blocks.append((x,z,RADII[k]))
    blocks.extend((p.x,p.z,RADII[p.kind]) for p in w.furniture)
    blocks.extend((p.x,p.z,p.size) for p in w.earth)
    blocks.extend((p.x,p.z,p.size*.71 if p.kind=="roof" else .32) for p in w.parts+w.pending)
    for key in ("pot","lantern"):
        if furniture(w,"flowerpot" if key=="pot" else "lantern"): continue
        site=getattr(s.home,key)
        x,z={"studio":(.62,5.28),"kitchen":(-6.63,5.81),"orchard":(-8.09,2.57),
             "hearth":(-1.85,7.63),"bluff":(-6.86,-8.83)}[site]
        blocks.append((x,z,.4))
    best=None
    score=-1e9
    from .island import radius
    rad=radius(s)
    for trial in range(1800 if kind=="bed" else 240):
        x,z=round(rng.uniform(-(rad-1.1),rad-1.1),2),round(rng.uniform(-(rad-1.1),rad-1.1),2)
        if kind in RADII and trial<60:
            x,z=round(rng.uniform(-7,1),2),round(rng.uniform(3.6,9.2),2)
        inside=-7.1+r<x<1.1-r and 3.55+r<z<9.3-r
        if zone=="inside" and not inside or zone=="outside" and inside: continue
        if inside and kind not in RADII: continue
        if not inside and (-7.45-r<x<1.45+r and 3.25-r<z<9.7+r or hypot(x,z)>rad-.4-r): continue
        # Keep the passage and the north foundations free of new projects.
        if z+r>9.65 and -6.2-r<x<3.1+r: continue
        if inside and segment(x,z,(-4.48,7.25),(-4.48,9.65))<r+.42: continue
        if any((x-a)**2+(z-b)**2<(r+d)**2 for a,b,d in blocks): continue
        if kind!="earth" and any(segment(x,z,a,b)<r+.35 for a,b in ROADS): continue
        near=min((k for k in BASE_NODES if (k in INDOOR)==inside),key=lambda k:hypot(x-position(k)[0],z-position(k)[1]))
        if zone in NODES and near!=zone:continue
        if kind in ("flowerpot","lantern") and near in (s.home.pot,s.home.lantern): continue
        a,b=position(near)
        if any(segment(cx,cz,(a,b),(x,z))<d+.2 and hypot(cx-a,cz-b)>d+.2 for cx,cz,d in blocks): continue
        value=s.home.memories.get(near,0)+rng.random()*3-.12*hypot(a-x,b-z)
        if kind in ("flowerpot","lantern"):
            night=s.island.minute<360 or s.island.minute>=1080
            outdoors=night if kind=="lantern" else not night and s.island.weather=="Clear"
            if outdoors!=inside: value+=4
        if inside: value+=5 if s.island.weather=="Rain" else 1.5
        if value>score:
            score=value
            best=Spot(kind=kind,x=x,z=z,near=near,yaw=rng.randrange(360))
    return best

def opportunities(s):
    w=s.home.workshop
    if not s.island.bench or s.seq<w.due: return {}
    if w.pending:
        if s.island.wood: return {"assemble":57}
        from .homestead import tree_site
        return {"chop" if tree_site(s,True) and -1 not in s.home.trees and s.island.seeds>1 else "gather":52}
    # Give unfamiliar work a chance, then combine experience with current needs.
    if w.edits<3: return {("relocate","sculpt","design")[w.edits]:53}
    scores={"relocate":44+.08*s.needs["boredom"], "sculpt":44+.07*s.needs["curiosity"],
            "design":44+.09*s.needs["creativity"]+5*(s.island.weather=="Rain")}
    for key in scores:
        practice=s.mind.practice
        scores[key]+=min(14,5*(max(practice.get(k,0) for k in scores)-practice.get(key,0)))
        scores[key]+=Random(f"{s.seed}-{s.seq}-{key}").uniform(0,6)
        scores[key]-=sum(7 for e in s.mind.episodes[-24:] if e.activity==key)
    return scores

def span(w,u,v,kind,height):
    from math import degrees,atan2
    w.pending.append(Spot(kind=kind,x=(u.x+v.x)/2,z=(u.z+v.z)/2,near=u.near,
                          height=height,size=hypot(u.x-v.x,u.z-v.z),yaw=degrees(atan2(u.z-v.z,v.x-u.x))))

def prepare(s):
    w=s.home.workshop
    a=s.action
    if a=="assemble":
        w.target=w.pending[0]
    elif a=="relocate":
        key=("bed","bench","desk","piano")[w.moves%4]
        w.target=find_space(s,key,RADII[key])
        if not w.target:
            for other in sorted(START,key=RADII.get):
                if other!=key:
                    w.target=find_space(s,other,RADII[other])
                    if w.target: break
    elif a=="sculpt":
        w.target=find_space(s,"earth",1.25) if len(w.earth)<10 else None
        if not w.target and w.earth:
            w.target=Random(s.seq+s.seed).choice(w.earth).model_copy()
        if w.target:
            w.target.water=0
            w.target.size=1.25
            w.target.height=-.42 if w.target.height>0 or not w.target.height and len(w.earth)%2 else .78
    elif a=="design":
        rng=Random(s.seed+s.seq)
        w.target=find_space(s,"post",1.28)
        if not w.target and w.batches and sum(w.batches)==len(w.parts):
            # Rework a previous footprint instead of filling the island forever.
            old=w.parts[0]
            w.target=old.model_copy(update={"kind":"rebuild"})
            w.purpose="a redesigned corner"
        if w.target:
            p=w.target
            rebuild=p.kind=="rebuild"
            if rebuild:
                old=w.parts[:w.batches[0]]
                posts=[q for q in old if q.kind=="post"]
                p=posts[0].model_copy()
                # Keep the existing supports and reconfigure the spans.
                w.pending.extend(q.model_copy(update={"height":round(rng.uniform(.9,1.7),2)}) for q in posts)
                for i,(u,v) in enumerate(zip(posts,posts[1:])):
                    span(w,u,v,"panel" if rng.random()<.55 else "rail",.65)
                return
            shelter=s.island.weather=="Rain" or s.needs["comfort"]<60 or rng.random()<.3
            w.purpose="a sheltered nook" if shelter else "a garden screen"
            count=rng.randint(3,6)
            angle=radians(p.yaw)
            height=round(rng.uniform(.85,1.52),2)
            arc=6.283*(count-1)/count if shelter else rng.uniform(1.6,4.4)
            for i in range(count):
                t=arc*i/(count-1)
                radius=rng.uniform(.52,.76)
                w.pending.append(Spot(kind="post",x=p.x+radius*cos(angle+t),z=p.z+radius*sin(angle+t),
                                      height=height,near=p.near,yaw=p.yaw))
            for u,v in zip(w.pending[:],w.pending[1:]):
                span(w,u,v,"panel" if rng.random()<.45 else "rail",height*.61)
                if rng.random()<.4: span(w,u,v,"rail",height*.22)
            if shelter:
                w.pending.append(p.model_copy(update=dict(kind="roof",height=height,size=1.75)))
    else:
        return
    if not w.target:
        w.edits+=1
        w.moves+=int(a=="relocate")
        w.due=s.seq+600
        s.action="explore"

def destination(s):
    w=s.home.workshop
    if s.action=="relocate":
        p=furniture(w,w.target.kind)
        return p.near if p else START[w.target.kind][2]
    if s.action in ("arrange","assemble","design","sculpt"):
        return w.target.near
    key={"sleep":"bed","write":"desk","compose":"piano","rest":"bench"}.get(s.action)
    if key and (p:=furniture(w,key)):
        return p.near

def approach(s):
    w=s.home.workshop
    key={"sleep":"bed","write":"desk","compose":"piano","rest":"bench"}.get(s.action)
    if s.action=="move" and furniture(w,s.home.item):
        key=s.home.item
    elif s.action=="move" and (s.home.lantern if s.home.item=="lantern" else s.home.pot)=="studio":
        key="desk"
    if s.action=="relocate": key=w.target.kind
    p=furniture(w,key) if key else w.target if s.action in ("place","arrange","assemble","design","sculpt") else None
    if not p: return
    a,b=position(s.destination)
    distance=hypot(p.x-a,p.z-b)
    stop=0 if s.action=="sleep" else RADII.get(p.kind,.35)+.4
    t=max(0,1-stop/max(.01,distance))
    return a+(p.x-a)*t,b+(p.z-b)*t

def finish(s):
    from .homestead import record
    w=s.home.workshop
    p=w.target
    a=s.action
    if a=="relocate":
        w.cargo=p.kind
        return
    if a=="arrange":
        w.furniture=[q for q in w.furniture if q.kind!=p.kind]+[p]
        w.moves+=1
        w.cargo=""
        if "furniture" in s.purse.owned:
            record(s,f"I wheeled my {p.kind} to the {p.near}.",fulfills="furniture")
        else:
            record(s,f"I moved my {p.kind} near the {p.near}.")
    elif a=="design":
        if p.kind=="rebuild":
            count=w.batches.pop(0)
            del w.parts[:count]
            s.island.wood=min(6,s.island.wood+count//2)
        w.batches.append(len(w.pending))
        record(s,f"I planned {w.purpose} near the {p.near}.")
    elif a=="assemble":
        if not s.island.wood: return
        s.island.wood-=1
        w.parts.append(w.pending.pop(0))
        if not w.pending: record(s,f"I finished {w.purpose} near the {p.near}.")
    elif a=="sculpt":
        w.earth=[q for q in w.earth if (q.x,q.z)!=(p.x,p.z)]+[p]
        record(s,f"I shaped a {'hill' if p.height>0 else 'hollow'} near the {p.near}.")
    else: return
    w.target=None
    w.revision+=1
    w.edits+=int(a!="assemble")
    w.due=s.seq+(30 if w.pending else 240 if w.edits<16 else 1500)

def reflect(s):
    w=s.home.workshop
    if w.pending: s.home.project=f"Finish {w.purpose} near the {w.pending[0].near} ({len(w.pending)} pieces left)"
    if w.cargo: s.home.project=f"Find a new home for my {w.cargo}"
    if s.seq<w.next_note: return
    options=[
        (s.island.windy and s.island.day>=3,"kite"),(w.moves,"furniture"), (s.home.visits.get("cottage",0),"chimes"), (w.earth,"water"), (w.pending or w.parts,"windows"),
        (s.island.weather=="Rain","rain"), (s.home.mural,"art"),
        (s.needs["loneliness"]>60 or s.island.day>=4,"friend"), (s.island.harvests,"fruit"),
        (s.home.visits.get("shore",0),"boat"), (s.home.preferred,"map"),
        (s.home.visits.get("pier",0),"fishing"),(s.island.season=="Winter","snow"),
        (s.home.visits.get("bedroom",0),"sew"),(s.home.visits.get("kitchen",0),"baking"),
        (s.island.minute>1200,"stars"),(s.home.visits.get("pond",0),"swim")]
    shown={topic_of(note) for note in w.requests}
    for ready,topic in options:
        if ready and topic not in w.fulfilled and topic not in w.topics and topic not in shown:
            w.topics.append(topic)
            w.requests=[wish(topic)]+w.requests[:15]
            w.next_note=s.seq+600
            break
