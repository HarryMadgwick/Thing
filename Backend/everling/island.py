"""Persistent island rules. All durations use authoritative simulation seconds."""
from pydantic import BaseModel, Field
from .studio import make_work

DAY = 1200
BASE_RADIUS = 13.1
EXPANSION_STEP = 3.0
SEASONS = ("Spring","Summer","Autumn","Winter")
WEATHER = ("Clear","Cloudy","Rain","Clear","Mist","Clear","Cloudy")
PROJECTS = ("paint","compose","write")


class Island(BaseModel):
    bridges: int = Field(0,ge=0)
    last_bridge: int = 0
    snowballs: int = Field(0,ge=0,le=3)
    snowmen: int = Field(0,ge=0,le=3)
    fish: int = Field(0,ge=0)
    last_fish: int = 0
    charted: int = 0
    markers: list[str] = Field(default_factory=list,max_length=5)
    oven: bool = False
    loaves: int = Field(0,ge=0)
    last_bake: int = 0
    swims: int = Field(0,ge=0)
    last_swim: int = 0
    swings: int = Field(0,ge=0)
    last_swing: int = 0
    stargazed: int = Field(0,ge=0)
    last_stars: int = 0
    greeted: int = 0
    day: int = 1
    minute: int = 480
    season: str = "Spring"
    weather: str = "Clear"
    seeds: int = Field(2,ge=0,le=12)
    food: int = Field(2,ge=0,le=18)
    wood: int = Field(0,ge=0,le=6)
    growth: int = Field(0,ge=0,le=100)
    moisture: int = Field(0,ge=0,le=180)
    harvests: int = 0
    berries: int = Field(0,ge=0,le=100)
    berry_picks: int = 0
    voyages: int = 0
    last_sail: int = 0
    last_watch: int = 0
    sewing: str = Field("",max_length=32)
    sewn: list[str] = Field(default_factory=list,max_length=32)
    blanket: bool = False
    last_sewn: int = 0
    bench: bool = False
    last_change: str = ""
    completed: int = 0
    last_work: int = 0
    title: str = ""
    medium: str = ""
    # Consumed by persistence at the exact tick of completion, never sent over the socket.
    work: dict | None = Field(default=None,exclude=True)


def radius(s):
    return BASE_RADIUS + EXPANSION_STEP * s.purse.expansions


def advance(s):
    w = s.island
    if w.work is not None:
        w.work = None
    elapsed = s.seq + DAY//3
    w.minute = (elapsed % DAY)*1440//DAY
    if s.seq == 1 or not elapsed % 240 or not w.last_change:
        w.day = elapsed//DAY+1
        w.season = SEASONS[((w.day-1)//4)%4]
        w.weather = WEATHER[(s.seed+elapsed//240)%len(WEATHER)]
        if w.season=="Winter" and w.weather in ("Rain","Cloudy"):w.weather="Snow"
        if w.season!="Winter":w.snowballs=w.snowmen=0
    from .homestead import record
    board=s.home.workshop
    if "windows" not in board.fulfilled:
        board.fulfill("windows",s.seq)
    for key in ("boat","fruit","furniture"):
        if key in s.purse.owned and key not in board.fulfilled:
            board.fulfill(key,s.seq)
    if w.weather=="Rain":
        for hole in board.earth:
            if hole.height<0 and hole.water<100:
                hole.water+=1
                if hole.water==100 and "water" not in board.fulfilled:
                    record(s,f"Rain filled my hollow near the {hole.near}. I made a pond!",fulfills="water")
    if 0<w.berries<100 and (w.weather=="Rain" or s.seq%3==0):
        w.berries+=1
    if 0 < w.growth < 100:
        if w.weather == "Rain":
            w.moisture = min(180,w.moisture+2)
        elif w.moisture:
            w.moisture -= 1
        if w.moisture and s.seq % (3 if w.season=="Winter" else 2)==0:
            w.growth += 1


def opportunities(s):
    w = s.island
    scores = {}
    if not w.bridges:
        if w.wood>=4: scores["bridge"]=52
        else: scores.setdefault("gather",34)
    if w.weather=="Snow" and w.season=="Winter" and w.snowmen<3:
        scores["snowman" if w.snowballs==3 else "roll_snow"]=63
    if "fishing" in s.purse.owned:
        scores["fish"]=58 if not w.fish else min(53,(s.seq-w.last_fish)/18)
    if not w.oven:
        if w.wood>=3: scores["build_oven"]=45
        else: scores.setdefault("gather",30)
    else:
        scores["bake"]=(51 if not w.loaves else min(40,(s.seq-w.last_bake)/38))+(5 if w.food<5 else 0)
    if w.weather!="Snow":
        scores["swim"]=48 if not w.swims else min(38,(s.seq-w.last_swim)/40)
    scores["swing"]=48 if not w.swings else min(38,(s.seq-w.last_swing)/40)
    if "stars" in s.purse.owned and (w.minute<360 or w.minute>=1080) and w.weather in ("Clear","Mist"):
        scores["stargaze"]=59 if not w.stargazed else min(46,(s.seq-w.last_stars)/32)
    if len(s.home.visits)>=4:
        scores["draw_map"]=57 if not w.charted else min(51,(s.seq-w.charted)/43)
    if "fruit" in s.purse.owned:
        if not w.berries: scores["plant_berries"]=63
        elif w.berries==100: scores["pick_berries"]=52 if w.food<15 else 34
    if "boat" in s.purse.owned and w.weather not in ("Rain","Mist"):
        scores["sail"]=62 if not w.voyages else min(54,(s.seq-w.last_sail)/25)
    if w.weather=="Rain":
        scores["watch_rain"]=54 if s.seq-w.last_watch>440 else 0
    scores["sew"]=58 if not w.blanket and s.seq>150 else min(50,max(0,s.seq-w.last_sewn-900)/28)
    if w.growth == 0 and w.seeds:
        scores["plant"] = 54 if w.berries or w.food<6 else 36
    elif w.growth == 100:
        scores["harvest"] = 61
    elif w.growth and w.moisture<60 and w.weather!="Rain":
        scores["water"] = 54-w.moisture*.15
    if not w.bench and w.wood >= 3:
        scores["build"] = 48
    if not w.bench and w.wood<3:
        scores.setdefault("gather",34)
    # A visitor may propose any medium. The creature prioritises its own next project.
    for i,kind in enumerate(PROJECTS):
        if (s.seed+w.completed)%3 == i:
            delay = 85 if w.completed<3 else 540
            scores[kind] = min(56, (s.seq-w.last_work)*45/delay) + .08*s.needs["creativity"]
        else:
            scores[kind] = 0
    return scores


def complete(s):
    w = s.island
    a = s.action
    from .homestead import record
    if a=="bridge" and not w.bridges and w.wood>=4:
        w.wood-=4
        w.bridges+=1
        w.last_bridge=s.seq
        record(s,"I built a wooden footbridge across the pond.",fulfills="bridge")
    elif a=="roll_snow" and w.season=="Winter":
        w.snowballs=min(3,w.snowballs+1)
        w.last_change=f"I rolled a snowball. I have {w.snowballs}."
    elif a=="snowman" and w.season=="Winter" and w.snowballs==3:
        w.snowballs=0
        w.snowmen=min(3,w.snowmen+1)
        record(s,"I stacked three snowballs and made a snowman!",fulfills="snow")
    elif a=="fish" and "fishing" in s.purse.owned and s.destination=="pier":
        w.fish+=1
        w.last_fish=s.seq
        w.food=min(18,w.food+2)
        record(s,"I caught a fish from the pier.",fulfills="fishing")
    elif a=="build_oven" and not w.oven and w.wood>=3:
        w.wood-=3
        w.oven=True
        record(s,"I built a little brick oven in the kitchen.")
    elif a=="bake" and w.oven:
        w.loaves+=1
        w.last_bake=s.seq
        w.food=min(18,w.food+2)
        record(s,"I baked a warm loaf of bread in the oven.",fulfills="baking")
    elif a=="swim":
        w.swims+=1
        w.last_swim=s.seq
        record(s,"I swam right across the pond!",fulfills="swim")
    elif a=="swing":
        w.swings+=1
        w.last_swing=s.seq
        record(s,"I swung from a tree branch by the shore!",fulfills="swing")
    elif a=="stargaze" and "stars" in s.purse.owned:
        w.stargazed+=1
        w.last_stars=s.seq
        record(s,"I watched the stars through my telescope.",fulfills="stars")
    elif a=="draw_map":
        from .navigation import BASE_NODES
        known=[k for k in s.home.visits if k in BASE_NODES]
        if known:
            w.markers=sorted(known,key=lambda k:(s.home.memories.get(k,0),s.home.visits[k]),reverse=True)[:5]
            w.charted=s.seq
            record(s,"I marked my favourite places on a map, starting with the "+w.markers[0]+".",fulfills="map")
    elif a=="plant_berries" and "fruit" in s.purse.owned and not w.berries:
        w.berries=1
        w.last_change="I planted strawberries beside my carrots."
    elif a=="pick_berries" and w.berries==100:
        w.berries=12
        w.berry_picks+=1
        w.food=min(18,w.food+3)
        w.last_change="I picked ripe strawberries. The plants will fruit again."
    elif a=="sail" and "boat" in s.purse.owned:
        w.voyages+=1
        w.last_sail=s.seq
        w.last_change="I sailed beyond the pier and back."
    elif a=="watch_rain":
        w.last_watch=s.seq
        w.last_change="I watched the raindrops race down the glass."
    elif a=="sew" and w.sewing:
        from .homestead import record
        item=w.sewing
        w.sewn=([item]+w.sewn)[:32]
        w.last_sewn=s.seq
        w.sewing=""
        blanket="blanket" in item.split() or "quilt" in item.split()
        w.blanket |= blanket
        record(s,f"I finished sewing my {item}.",fulfills="sew" if blanket else None)
    elif a=="plant" and not w.growth and w.seeds:
        w.seeds -= 1
        w.growth,w.moisture = 1,80
        w.last_change = "I planted a row of carrots."
    elif a=="water" and w.growth:
        w.moisture = 180
        w.last_change = "I watered the carrots."
    elif a=="harvest" and w.growth==100:
        w.growth=w.moisture=0
        w.harvests+=1
        w.seeds=min(12,w.seeds+2)
        w.food=min(18,w.food+4)
        w.last_change="I picked four carrots and saved two seeds."
    elif a=="gather":
        w.wood=min(6,w.wood+2)
        w.last_change="I gathered fallen branches in the grove."
    elif a=="build" and not w.bench and w.wood>=3:
        w.wood-=3
        w.bench=True
        w.last_change="I made a little bench beside the cottage."
    elif a=="eat":
        if w.food:
            w.food-=1
            s.needs["happiness"]=min(100,s.needs["happiness"]+5)
        else:
            w.last_change="I found wild berries while the garden grows."
    elif a in PROJECTS:
        w.work=make_work(s)
        w.last_work=s.seq
        w.title=w.work["title"]
        w.medium=w.work["kind"]
        w.completed+=1
    elif a=="rest" and w.bench:
        s.needs["comfort"]=min(100,s.needs["comfort"]+15)
