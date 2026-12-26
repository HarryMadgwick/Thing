"""Daily settlement, saved shopping intentions and receipts."""
from pydantic import BaseModel, Field, computed_field
from .wishes import topic_of

# Register only goods with working in-world effects.
GOODS={"art":("Second picture frame",6),"rain":("Umbrella",12),
       "chimes":("Wind chimes",16),"furniture":("Furniture handcart",24),
       "fruit":("Strawberry plants",12),"boat":("Little sailboat",32),
       "friend":("Friend egg",50),"fishing":("Fishing rod",18),
       "kite":("Patchwork kite",10),"stars":("Telescope",22)}
PRODUCTS={**GOODS,"expansion":("Island expansion",100)}
ALLOWANCE, RENT, POWER = 10,1,1

class Product(BaseModel):
    key: str
    name: str
    price: int

class Gift(BaseModel):
    model_config = {"extra":"forbid","strict":True}
    identity: str = Field(min_length=1,max_length=64)
    gift_count: int = Field(ge=0)
    amount: int = Field(ge=1,le=999999)


class Purse(BaseModel):
    gift_count: int = Field(0,ge=0)
    chimes_hung: bool = False
    expansions: int = Field(0,ge=0)
    coins: int = Field(0,ge=0)
    paid_day: int = Field(0,ge=0)
    spent: int = Field(0,ge=0)
    goal: str = ""
    plan: str = ""
    owned: list[str] = Field(default_factory=list)
    ledger: list[str] = Field(default_factory=list,max_length=12)
    saved_days: int = 0
    reserve: int = Field(2,ge=0,le=8)

    @computed_field
    @property
    def catalog(self)->list[Product]:
        return [Product(key=k,name=name,price=price) for k,(name,price) in PRODUCTS.items()]

    def log(self,line):
        self.ledger=[line]+self.ledger[:11]


def settle(s):
    p=s.purse
    day=s.island.day
    if p.paid_day>=day: return
    if not p.paid_day:
        p.paid_day=day-1
        if s.home.companion_picture or "art" in s.home.workshop.fulfilled:
            if "art" not in p.owned: p.owned.append("art")
    while p.paid_day<day:
        p.paid_day+=1
        if p.goal in PRODUCTS and p.coins<PRODUCTS[p.goal][1]+p.reserve:
            p.saved_days+=1
        p.coins+=ALLOWANCE-RENT-POWER
        p.log(f"Day {p.paid_day}   +10 allowance   -1 rent   -1 power")
    budget(s)


def budget(s):
    p=s.purse
    w=s.home.workshop
    if p.goal in p.owned or p.goal in w.fulfilled or p.goal not in GOODS:
        p.goal=""
    if not p.goal:
        wishes={topic_of(note) for note in w.requests}
        candidates=[k for k in GOODS if k in wishes and k not in p.owned and k not in w.fulfilled]
        def value(k):
            # Compare current need with the number of paydays before purchase.
            use={"kite":8 if s.island.windy else 3,"art":s.needs["creativity"]/12,"rain":9 if s.island.weather=="Rain" else 2,
                 "chimes":s.needs["boredom"]/12,"furniture":min(9,w.moves),
                 "fishing":6 if s.island.food<5 else 3,"fruit":6 if s.island.food<6 else 3,"boat":s.needs["curiosity"]/14,
                 "friend":5+s.needs["loneliness"]/15,"stars":8 if s.island.minute<360 or s.island.minute>=1080 else 4+s.needs["curiosity"]/15}[k]
            return use-max(0,GOODS[k][1]+p.reserve-p.coins)/8
        if candidates: p.goal=max(candidates,key=value)
    if not p.goal: p.goal="expansion"
    if p.goal=="friend":
        s.family.planned=True
        if not s.family.bed:
            p.plan="Before I buy the egg, my friend needs a room and a bed."
            return
    name,cost=PRODUCTS[p.goal]
    gap=cost+(0 if p.goal=="expansion" else p.reserve)-p.coins
    if gap>0:
        days=(gap+7)//8
        if p.goal=="expansion":
            p.plan=f"I need {gap} more gold for another island. About {days} more paydays."
            return
        p.plan=f"I'm saving for the {name.lower()}. {days} more payday{'s' if days!=1 else ''} to keep {p.reserve} gold aside."
    else:
        p.plan=f"I can buy the {name.lower()} and keep {p.coins-cost} gold."


def can_buy(s):
    p=s.purse
    if p.goal=="friend" and not s.family.bed:return False
    if p.goal=="expansion": return p.coins>=100
    return (p.goal in PRODUCTS and p.goal not in p.owned and p.goal not in s.home.workshop.fulfilled
            and p.coins>=PRODUCTS[p.goal][1]+p.reserve)


def purchase(s):
    from .homestead import record
    p=s.purse
    if s.destination!="path" or s.route or not can_buy(s): return
    key=p.goal
    name,cost=PRODUCTS[key]
    p.coins-=cost
    p.spent+=cost
    if key=="expansion":
        p.expansions+=1
        name+=f" #{p.expansions}"
        extra=" The island grew wider!"
    else:
        p.owned.append(key)
        extra=""
    p.log(f"Day {s.island.day}   -{cost}   {name}")
    # Adapt the next savings cushion to this purchase's wait and remaining cash.
    if p.saved_days>=2:
        p.reserve=max(2,p.reserve-1)
    elif p.coins<4:
        p.reserve=min(8,p.reserve+1)
    p.goal=""
    p.saved_days=0
    record(s,f"I bought the {name.lower()} for {cost} gold.{extra}",fulfills=key if key in ("art","furniture","boat","fruit") else None)

