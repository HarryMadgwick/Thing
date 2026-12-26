"""Bounded autobiographical memory and outcome-based action preferences."""
from pydantic import BaseModel, Field


class Episode(BaseModel):
    seq: int
    activity: str
    place: str
    feeling: str
    benefit: float


class Mind(BaseModel):
    mood: str = "sleepy"
    goal: str = "Discover the island"
    reflection: str = ""
    baseline: float | None = None
    preferences: dict[str, float] = Field(default_factory=dict)
    practice: dict[str, int] = Field(default_factory=dict)
    episodes: list[Episode] = Field(default_factory=list, max_length=12)
    discoveries: list[str] = Field(default_factory=list)
    focus: str = ""
    target: int = 0
    ambitions_met: int = 0
    exchanges_seen: int = 0


def acknowledge(s, visitor):
    """Apply a saved interaction once, even if the server restarted between ticks."""
    if visitor.visits <= s.mind.exchanges_seen:
        return
    s.mind.exchanges_seen = visitor.visits
    before = wellbeing(s)
    n = s.needs
    n["social"] = min(100, n["social"]+5+5*traits(s)["sociability"])
    n["loneliness"] = max(0,n["loneliness"]-7)
    n["happiness"] = min(100,n["happiness"]+3*visitor.affection)
    # Do not credit an unrelated activity for the effect of a visitor.
    if s.mind.baseline is not None:
        s.mind.baseline += wellbeing(s)-before


def traits(s):
    return {"boldness": (s.seed % 101)/100,
            "sociability": (s.seed//101 % 101)/100,
            "imagination": (s.seed//10201 % 101)/100}


def mood(s):
    n = s.needs
    if s.action in ("sleep","hatch") or n["energy"] < 25:
        return "sleepy"
    if n["stress"] > 58 or n["safety"] < 20:
        return "uneasy"
    if n["loneliness"] > 55:
        return "lonely"
    if n["curiosity"] > 35 or s.action == "explore":
        return "curious"
    return "cheerful" if n["happiness"] > 65 else "peaceful"


def wellbeing(s):
    n = s.needs
    return sum(100-value if key in ("hunger","thirst","boredom","stress","loneliness",
                                     "curiosity","creativity") else value
               for key,value in n.items())


def finish(s):
    m = s.mind
    action = s.action
    if s.destination not in m.discoveries:
        m.discoveries.append(s.destination)
    if m.baseline is not None:
        gain = max(-1, min(1, (wellbeing(s)-m.baseline)/80))
        m.preferences[action] = round(.8*m.preferences.get(action,0) + .2*gain, 4)
        m.practice[action] = m.practice.get(action,0)+1
        m.episodes.append(Episode(seq=s.seq, activity=action, place=s.destination,
                                  feeling=m.mood, benefit=round(gain,3)))
        m.episodes = m.episodes[-12:]
        if action == "sleep" or len(m.episodes)==1:
            best = max(m.episodes,key=lambda e:e.benefit)
            m.reflection = (f"I felt {best.feeling} when I stopped to {best.activity} "
                            f"at the {best.place}.")
    if m.focus and m.practice.get(m.focus,0) >= m.target:
        m.ambitions_met += 1
        m.focus = ""
    if not m.focus:
        interests = ["explore","sing","play","imagine"]
        if m.ambitions_met == 0:
            m.focus = "explore"
        else:
            # Alternate familiar interests with less practised ones.
            m.focus = max(interests,key=lambda a:m.preferences.get(a,0)-.1*m.practice.get(a,0))
        m.target = m.practice.get(m.focus,0)+3
    descriptions = dict(explore="Take three walks", sing="Practise singing",
                        play="Make time for play", imagine="Dream up new ideas")
    m.goal = f"{descriptions[m.focus]} ({3+m.practice.get(m.focus,0)-m.target}/3)"
    m.baseline = None
