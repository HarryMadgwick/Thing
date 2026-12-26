"""One deterministic step per simulated second. All drives use 0..100."""
from . import family
from .family import Household
from .cognition import Mind, finish, mood, traits, wellbeing
from .advice import Advice, advance_advice
from .economy import Purse, settle, budget, can_buy, purchase
from .island import Island, advance, opportunities, complete
from .homestead import Homestead, options, change, deliberate, explain
from .workshop import prepare
from .navigation import NODES, plan, walk
from secrets import randbits
from uuid import uuid4
from typing import Literal
from pydantic import BaseModel, ConfigDict, Field, model_validator

# Duration, per-second recovery while active
ACTIONS = {
    "make_farm": (18, {"energy":-.2,"accomplishment":2}),
    "sow": (12, {"stress":-1,"accomplishment":1}),
    "reap": (13, {"energy":-.1,"happiness":1}),
    "build_mill": (18, {"energy":-.2,"accomplishment":2}),
    "mill": (10, {"accomplishment":1}),
    "catch_flies": (9, {"curiosity":-2,"boredom":-2}),
    "release": (8, {"stress":-2,"happiness":2}),
    "fly_kite": (21, {"boredom":-2,"happiness":1}),
    "build_oven": (18, {"accomplishment":2,"happiness":1}),
    "bake": (20, {"creativity":-1,"accomplishment":2,"happiness":2}),
    "swim": (16, {"boredom":-3,"happiness":2,"energy":-.16,"stress":-2}),
    "swing": (14, {"happiness":3,"boredom":-3,"stress":-2}),
    "stargaze": (18, {"curiosity":-3,"stress":-1,"happiness":2}),
    "bridge": (21, {"energy":-.2,"accomplishment":1}),
    "fish": (19, {"stress":-1,"curiosity":-1}),
    "draw_map": (18, {"creativity":-1,"accomplishment":1}),
    "roll_snow": (8, {"happiness":1,"boredom":-1}),
    "snowman": (12, {"creativity":-1,"happiness":2}),
    "reclaim": (20, {"energy":-.33,"accomplishment":1}),
    "extend": (22, {"energy":-.24,"accomplishment":1}),
    "make_bed": (14, {"comfort":1}),
    "incubate": (15, {"happiness":1}),
    "together": (24, {"boredom":-2,"happiness":.6}),
    "sew": (22, {"creativity":-2,"accomplishment":1}),
    "watch_rain": (14, {"stress":-2,"comfort":1}),
    "plant_berries": (12, {"accomplishment":1}),
    "pick_berries": (10, {"happiness":2}),
    "sail": (36, {"curiosity":-2,"boredom":-1,"energy":-.18}),
    "shop": (6, {"curiosity":-1}),
    "hang_chimes": (9, {"accomplishment":1}),
    "sculpt": (15, {"energy":-.24,"accomplishment":1}),
    "design": (9, {"creativity":-1,"curiosity":-1}),
    "assemble": (12, {"accomplishment":2,"energy":-.15}),
    "relocate": (4, {"boredom":-1}),
    "arrange": (6, {"comfort":2}),
    "chop": (14, {"energy":-.25,"accomplishment":1}),
    "replant": (10, {"happiness":1,"accomplishment":2}),
    "flowers": (14, {"happiness":1,"creativity":-1}),
    "construct": (24, {"accomplishment":2,"stress":-.5}),
    "move": (4, {"boredom":-1}),
    "place": (5, {"comfort":2,"happiness":1}),
    "decorate": (23, {"accomplishment":2,"creativity":-2}),
    "plant": (12, {"accomplishment":2,"boredom":-2}),
    "water": (8, {"stress":-1,"accomplishment":1}),
    "harvest": (10, {"accomplishment":3,"happiness":2}),
    "gather": (10, {"curiosity":-1,"energy":-.2}),
    "build": (22, {"accomplishment":3,"happiness":1}),
    "paint": (24, {"creativity":-2,"happiness":1}),
    "compose": (22, {"creativity":-2,"stress":-1}),
    "write": (19, {"creativity":-2,"accomplishment":2}),
    "eat": (12, {"hunger": -6, "comfort": 1}),
    "drink": (9, {"thirst": -9}),
    "sleep": (30, {"energy": 3, "safety": .75, "stress": -2, "comfort": 2}),
    "explore": (18, {"curiosity": -3, "boredom": -4, "energy": -.18}),
    "play": (14, {"boredom": -5, "happiness": 3, "stress": -1}),
    "sing": (15, {"social": 4, "loneliness": -5, "happiness": 1}),
    "imagine": (16, {"creativity": -4, "accomplishment": 3}),
    "rest": (12, {"comfort": 4, "safety": 4, "stress": -4, "motivation": 3}),
}
DRIFT = dict(hunger=.29, thirst=.39, energy=-.22, happiness=-.16,
             comfort=-.23, safety=-.13, curiosity=.32, boredom=.34,
             social=-.23, creativity=.21, stress=.14, confidence=-.06,
             motivation=-.18, loneliness=.26, accomplishment=-.17)


class State(BaseModel):
    model_config = ConfigDict(extra="forbid", allow_inf_nan=False)
    advice: Advice | None = None
    advice_result: str = ""
    family: Household = Field(default_factory=Household)
    purse: Purse = Field(default_factory=Purse)
    home: Homestead = Field(default_factory=Homestead)
    island: Island = Field(default_factory=Island)
    mind: Mind = Field(default_factory=Mind)
    version: Literal[1] = 1
    identity: str = Field(default_factory=lambda: str(uuid4()))
    seed: int = Field(default_factory=lambda: randbits(31))
    name: str = ""
    seq: int = Field(default=0, ge=0)
    action: str = "hatch"
    remaining: int = Field(default=8, ge=0)
    x: float = 0
    z: float = 0
    destination: str = 'clearing'
    section: int = Field(0,ge=0)
    trail: int = Field(0,ge=0)
    crossing: int | None = Field(None,ge=0)
    last_trip: int = Field(0,ge=0)
    route: list[str] = Field(default_factory=list)
    waypoints: list[list[float]] = Field(default_factory=list)
    target_x: float = 0
    target_z: float = 0
    needs: dict[str, float] = Field(default_factory=lambda: {
        k: (35 if rate > 0 else 75) for k, rate in DRIFT.items()})

    @model_validator(mode="after")
    def validate_save(self):
        f=self.family
        if f.rooms>f.land or (f.bed and not f.rooms) or ("friend" in self.purse.owned and not f.bed):
            raise ValueError("invalid cottage")
        if (f.hatch_at or f.name) and "friend" not in self.purse.owned:
            raise ValueError("missing egg")
        if f.place not in NODES or any(k not in NODES for k in f.path):
            raise ValueError("unknown companion route")
        if self.destination not in NODES or any(k not in NODES and not (self.trail and k in ("bank","span","landfall")) for k in self.route):
            raise ValueError("unknown landmark")
        if self.advice:
            request=self.advice.request
            if request.action not in ACTIONS or (request.action=="explore" and request.place and request.place not in NODES):
                raise ValueError("unknown proposed activity or place")
            if any(p.near not in NODES for p in self.advice.steps):
                raise ValueError("unknown furniture destination")
        if self.action != "hatch" and self.action not in ACTIONS:
            raise ValueError("unknown activity")
        if self.needs.keys() != DRIFT.keys() or any(not 0 <= v <= 100 for v in self.needs.values()):
            raise ValueError("invalid needs")
        return self


def utilities(s):
    n = s.needs
    personality = traits(s)
    bold = personality["boldness"]
    scores = {
        "eat": n["hunger"], "drink": n["thirst"],
        "sleep": 100 - n["energy"],
        "explore": .65*n["curiosity"] + .15*n["confidence"] + 12*bold,
        "play": .45*n["boredom"] + .38*(100-n["happiness"]),
        "sing": .44*n["loneliness"] + .35*(100-n["social"]) + 8*(1-bold),
        "imagine": .54*n["creativity"] + .3*(100-n["accomplishment"]),
        "rest": .3*n["stress"] + .2*(100-n["comfort"]) +
                .16*(100-n["safety"]) + .18*(100-n["motivation"]),
    }
    scores["sing"] += 5*personality["sociability"]
    scores["imagine"] += 5*personality["imagination"]
    scores.update(opportunities(s))
    scores.update(options(s))
    family.score(s,scores)
    if can_buy(s): scores["shop"]=66
    if "chimes" in s.purse.owned and "chimes" not in s.home.workshop.fulfilled:
        scores["hang_chimes"]=64
    if s.island.weather=="Rain":
        scores["write"]+=3
        scores["explore"]-=6
    if not s.home.painting:
        scores["paint"]+=9
    if n["safety"]<25 or n["motivation"]<15:
        scores["rest"] += 18
    scores["play"] += 5
    if s.island.minute<300 or s.island.minute>1260:
        scores["sleep"] += 7
    if s.island.weather=="Rain":
        scores["rest"] += 5
    for action in scores:
        scores[action] += s.mind.preferences.get(action,0)*6
        if action == s.mind.focus:
            scores[action] += 5
    if s.action in scores:
        scores[s.action] -= 17
    return scores


def choose(s):
    scores = utilities(s)
    urgent = {"eat":s.needs["hunger"],"drink":s.needs["thirst"],"sleep":100-s.needs["energy"]}
    if max(urgent.values())>=70:
        return max(urgent,key=urgent.get)
    return max(scores, key=scores.get)


def step(s, suggestion=None):
    s.seq += 1
    advance(s)
    settle(s)
    family.advance(s)
    n = s.needs
    s.mind.mood = mood(s)
    if not s.route and s.action != "hatch" and s.mind.baseline is None:
        s.mind.baseline = wellbeing(s)
    effects = {} if s.route else ACTIONS.get(s.action, (0, {}))[1]
    for key, rate in DRIFT.items():
        if s.route:
            rate *= .55
        if key == "stress" and max(n["hunger"], n["thirst"]) > 75:
            rate += .6
        n[key] = min(100, max(0, n[key] + rate + effects.get(key, 0)))
    if s.route:
        walk(s)
        return False
    s.remaining -= 1
    if s.remaining > 0:
        return False
    if s.action == "hatch":
        s.name = ("Pip", "Sorrel", "Nori", "Clover", "Luma")[s.seed % 5]
    else:
        n["confidence"] += .04 * (100 - n["confidence"])
        n["motivation"] += .02 * (100 - n["motivation"])
    complete(s)
    change(s)
    family.finish(s)
    if s.action=="shop": purchase(s)
    finish(s)
    deliberate(s)
    budget(s)
    urgent = max(n["hunger"], n["thirst"], 100-n["energy"]) >= 70
    agreed=advance_advice(s,urgent)
    s.action = "place" if s.home.moving_to else agreed or (suggestion if suggestion and not urgent and suggestion in utilities(s) else choose(s))
    if s.home.workshop.cargo: s.action="arrange"
    if agreed!="relocate": prepare(s)
    if agreed and s.action!=agreed:
        s.advice_result="I couldn't find enough space to "+s.advice.label+"."
        s.home.surprise=s.advice_result
        s.home.surprise_until=s.seq+6
        s.advice=None
    s.remaining = ACTIONS[s.action][0]
    if s.action=="sew":
        w=s.island
        item=s.advice.request.item if agreed=="sew" else ""
        w.sewing=item or ("blanket" if not w.blanket else
                          ("scarf","pillow","tote bag","quilt","apron")[(s.seed+s.seq)%5])
    plan(s)
    explain(s)
    family.explain(s)
    if s.action=="shop": s.home.intention=s.purse.plan
    if s.action=="hang_chimes": s.home.intention="The porch could use a little song."
    if s.advice:
        s.home.project="Your suggestion: "+s.advice.label
        if s.advice.running:s.home.intention="I decided to "+s.advice.label+"."
    return True

