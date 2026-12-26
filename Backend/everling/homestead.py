"""Spatial projects persist across interruptions, including an item in transit."""
from pydantic import BaseModel, Field
from .navigation import WORLD
from . import workshop
from .workshop import Workshop

SITES=tuple(t["id"] for t in WORLD["trees"])
HOMES=("kitchen","studio","hearth","orchard","bluff")
BUILDS=(("pergola","orchard",4),("lookout","bluff",5),("lanterns","pier",3),
        ("bookshelf","bedroom",3),("birdhouse","pinewood",2))
GROW_SECONDS=600


class Homestead(BaseModel):
    # -1 = cut stump, 0 = original tree, positive = planting tick.
    trees: list[int] = Field(default_factory=lambda:[0,0,-1,0,0,-1],min_length=6,max_length=6)
    structures: list[str] = Field(default_factory=list)
    blooms: list[str] = Field(default_factory=list)
    workshop: Workshop = Field(default_factory=Workshop)
    pot: str = "kitchen"
    lantern: str = "hearth"
    item: str = "flowerpot"
    moving_to: str = ""
    mural: int = 0
    companion_picture: int = 0
    painting: int = 0
    changes: list[str] = Field(default_factory=list,max_length=12)
    next_move: int = 0
    next_mural: int = 0
    next_project: int = 0
    project: str = ""
    intention: str = ""
    preferred: str = ""
    visits: dict[str,int] = Field(default_factory=dict)
    memories: dict[str,float] = Field(default_factory=dict)
    surprise: str = ""
    surprise_until: int = 0


def mature(t,tick):
    return t==0 or (t>0 and tick-t>=GROW_SECONDS)


def tree_site(s,cut):
    trees=s.home.trees
    valid=[i for i,t in enumerate(trees) if (mature(t,s.seq) if cut else t<0)]
    if cut and len(valid)<=2:
        return None
    return SITES[valid[(s.seed+s.home.visits.get("pinewood",0)+s.island.day)%len(valid)]] if valid else None


def next_build(s):
    order=list(BUILDS)
    offset=s.seed%len(order)
    return next((b for b in order[offset:]+order[:offset] if b[0] not in s.home.structures),None)


def options(s):
    h,w=s.home,s.island
    scores={}
    if h.moving_to:
        return {"place":98}
    due=s.seq>=h.next_project
    goal=next_build(s)
    if not w.bench:
        scores["gather" if w.wood<3 else "build"]=51
    if goal and w.bench:
        if w.wood>=goal[2]:
            scores["construct"]=48 if due else 0
        elif tree_site(s,True):
            scores["chop"]=47 if due else 0
    if (w.seeds>1 or (w.seeds and w.growth)) and tree_site(s,False):
        scores["replant"]=(51 if h.trees.count(-1)>2 else 38) if due else 0
    if w.seeds>1 and len(h.blooms)<len(SITES):
        scores["flowers"]=41 if due else 0
    if s.seq>=h.next_move and not all(k in h.workshop.sheltered for k in ("flowerpot","lantern")):
        scores["move"]=59 if s.seq-h.next_move>=4500 else 40 if due else 0
    wants_pair=h.mural and not h.companion_picture and "art" in s.purse.owned
    if h.painting and h.painting!=h.mural and (wants_pair or s.seq>=h.next_mural):
        scores["decorate"]=52 if due else 0
    if due and scores:
        waiting=min(28,(s.seq-h.next_project)/13)
        for key in scores:
            scores[key]+=waiting
        if "replant" in scores and not goal:
            scores["replant"]+=6
    scores.update(workshop.opportunities(s))
    return scores


def destination(s):
    a,h=s.action,s.home
    if a=="together":return "games" if s.family.rooms==2 and s.island.weather=="Rain" else "clearing"
    if a in ("extend","reclaim") and s.family.rooms:return "nest"
    if place:=workshop.destination(s): return place
    if a in ("chop","replant"):
        return tree_site(s,a=="chop")
    if a=="flowers":
        available=[site for site in SITES if site not in h.blooms]
        return available[(s.seed+s.island.day)%len(available)]
    if a=="construct":
        return next_build(s)[1]
    if a=="move":
        if not (s.advice and s.advice.running and s.advice.request.action=="move"):
            h.item="lantern" if h.next_move and h.item=="flowerpot" else "flowerpot"
            if h.item in h.workshop.sheltered:
                h.item="flowerpot" if h.item=="lantern" else "lantern"
        if p:=workshop.furniture(h.workshop,h.item): return p.near
        source=h.lantern if h.item=="lantern" else h.pot
        desk=workshop.furniture(h.workshop,"desk")
        return desk.near if source=="studio" and desk else source
    if a=="place":
        return h.moving_to
    if a=="decorate":
        return "mural"


def record(s,description,*,fulfills=None):
    h=s.home
    if fulfills and h.workshop.fulfill(fulfills,s.seq):
        description="My wish came true! "+description
        s.needs["happiness"]=min(100,s.needs["happiness"]+8)
        s.needs["accomplishment"]=min(100,s.needs["accomplishment"]+10)
    h.changes=(h.changes+[f"Day {s.island.day}  /  {description}"])[-12:]
    h.surprise=description
    h.surprise_until=s.seq+6
    s.island.last_change=description
    h.next_project=s.seq+55


def change(s):
    h,w,a,site=s.home,s.island,s.action,s.destination
    workshop.finish(s)
    if (s.section or (s.purse.expansions and s.seq%5==0)) and a=="explore":
        found=w.seeds<12
        if found: w.seeds+=1
        record(s,"I explored the wider meadow"+(" and found a seed." if found else "."))
    if a=="hang_chimes" and site=="cottage" and "chimes" in s.purse.owned:
        s.purse.chimes_hung=True
        record(s,"I hung the wind chimes on my porch.",fulfills="chimes")
    if (w.weather=="Rain" and "rain" in s.purse.owned and "rain" not in h.workshop.fulfilled
            and site not in workshop.INDOOR):
        record(s,"I stayed dry under my umbrella.",fulfills="rain")
    if a=="paint" and w.work:
        h.painting=s.seq
    if a=="chop" and site in SITES and mature(h.trees[SITES.index(site)],s.seq):
        if sum(mature(t,s.seq) for t in h.trees)<=2:
            return
        h.trees[SITES.index(site)]=-1
        w.wood=min(6,w.wood+3)
        record(s,f"I cut timber at the {site}.")
    elif a=="replant" and site in SITES and w.seeds and h.trees[SITES.index(site)]<0:
        h.trees[SITES.index(site)]=s.seq
        w.seeds-=1
        record(s,f"I planted a sapling at the {site}.")
    elif a=="flowers" and site in SITES and site not in h.blooms and w.seeds>1:
        w.seeds-=1
        h.blooms.append(site)
        record(s,f"I sowed wildflowers at the {site}.")
    elif a=="construct":
        plan=next_build(s)
        if plan and site==plan[1] and w.wood>=plan[2]:
            w.wood-=plan[2]
            h.structures.append(plan[0])
            record(s,f"I built the {plan[0]} at the {site}.")
    elif a=="move" and not h.moving_to:
        destinations=[k for k in HOMES if k not in (h.pot,h.lantern) and not (k=="studio" and workshop.furniture(h.workshop,"desk"))]
        def appeal(k):
            outside=k in ("orchard","bluff")
            night=w.minute<360 or w.minute>=1080
            shelter=w.weather in ("Rain","Mist")
            ideal=outside==(night if h.item=="lantern" else not night and not shelter)
            return h.memories.get(k,0)+4*ideal-.1*h.visits.get(k,0)
        if not (s.advice and s.advice.running and s.advice.request.action=="move"):
            h.workshop.target=workshop.find_space(s,h.item,.36)
        h.moving_to=h.workshop.target.near if h.workshop.target else max(destinations,key=appeal)
    elif a=="place" and site==h.moving_to:
        if h.item=="lantern":
            h.lantern=site
        else:
            h.pot=site
        shop=h.workshop
        shop.furniture=[p for p in shop.furniture if p.kind!=h.item]
        if shop.target: shop.furniture.append(shop.target)
        shop.target=None
        shop.revision+=1
        h.moving_to=""
        h.next_move=s.seq+1800
        record(s,f"I moved my {h.item} to the {site}.")
    elif a=="decorate" and site=="mural" and h.painting:
        if h.mural and h.mural!=h.painting and ("art" in s.purse.owned or h.companion_picture):
            h.companion_picture=h.mural
        h.mural=h.painting
        h.next_mural=s.seq+2400
        if h.companion_picture and h.companion_picture!=h.mural:
            record(s,"I hung two paintings side by side.",fulfills="art")
        else:
            record(s,"I painted the cottage wall with my latest picture.")


def deliberate(s):
    h,w,a=s.home,s.island,s.action
    place=s.destination
    h.visits[place]=h.visits.get(place,0)+1
    if s.mind.episodes:
        episode=s.mind.episodes[-1]
        h.memories[place]=round(.78*h.memories.get(place,0)+.22*episode.benefit,3)
    if h.visits[place]==1 and a=="explore":
        h.surprise=f"So this is the {place}!"
        h.surprise_until=s.seq+5
    h.preferred=max(h.memories,key=h.memories.get,default="")
    project=next_build(s)
    if not w.bench:
        h.project="Make a bench for my cottage"
    elif h.moving_to:
        h.project=f"Bring the {h.item} to the "+h.moving_to
    elif project:
        name,where,cost=project
        h.project=f"Build the {name} at the {where}  ({min(w.wood,cost)}/{cost} wood)"
    elif -1 in h.trees:
        h.project="Restore the trees I cut down"
    elif len(h.blooms)<len(SITES):
        h.project="Grow a ribbon of flowers around the island"
    else:
        h.project="Turn my favourite places into paintings"


    workshop.reflect(s)

def explain(s):
    h=s.home
    where=s.destination
    reasons=dict(chop="I need timber for my next project.",replant="That stump could become a tree again.",
                 construct="I finally have enough wood!",move=f"Where would my {h.item} look best?",
                 place=f"Almost there. The {where} needs a little {'light' if h.item=='lantern' else 'colour'}.",decorate="This picture belongs on the wall.",
                 flowers="A few blossoms here would be lovely.",sleep="My eyes are getting heavy.",
                 drink="A cool sip sounds good.",eat="My tummy is rumbling.",write="I want to put this into words.",
                 paint="I want to remember these colours.",compose="I can hear a little tune.",
                 explore=f"I wonder what the {where} is like today.",rest="A quiet moment would be nice.",
                 plant="Time to use a seed.",harvest="The carrots are ready!",water="The soil feels dry.")
    w=h.workshop
    reasons.update(bridge="Four branches will make a sturdy crossing.",fish="I wonder what will bite today.",
                   draw_map="I want to mark the places I love.",roll_snow="The snow is perfect for rolling!",
                   snowman="Three snowballs, a carrot nose and a smile.",
                   build_oven="Three branches will help me build a little oven.",
                   make_farm="I'll frame six beds by the lagoon.",sow="Time to sow grain, flowers and vegetables.",
                   reap="My farm is ripe. I'll keep the wheat for bread.",build_mill="I can make flour with a grain mill.",
                   mill="I'll grind a portion of wheat for the oven.",catch_flies="I'll keep the lights until dusk.",
                   release="It's dusk. Time to let the fireflies go!",fly_kite="There's a breeze up on the ridge.",
                   bake="The kitchen smells ready for fresh bread.",
                   swim="The pond looks so inviting for a swim.",
                   swing="I want to swing out over the shore.",
                   stargaze="The night sky is clear enough for my telescope.")
    reasons.update(sew=f"I'm stitching a {s.island.sewing}.",watch_rain="I want to watch the rain through the glass.",
                   sail="I want to sail beyond the shore.",plant_berries="I'll grow strawberries beside my carrots.",
                   pick_berries="Those strawberries look ripe!")
    reasons.update(sculpt="I want to change the shape of the land.", design="How should I fit these pieces together?",
                   assemble=f"One more piece for {w.purpose}.",relocate="Maybe this would look better somewhere else.",
                   arrange=f"Careful with my {w.cargo}!")
    h.intention=reasons.get(s.action,f"I feel like a little time at the {where}.")
