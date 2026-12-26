"""Feature gaps, separate from actions that the creature can already take."""
import re

# Keep stable IDs for existing saves. Successful experiences retire individual wishes.
GAPS={
    "furniture":("cart","roll my heavy furniture home on a little cart"),
    "water":("fill","fill the hollows I dig with rainwater and make ponds"),
    "windows":("glass","fit glass windows into my shelters to watch the rain"),
    "rain":("umbrella","open an umbrella and stay dry on rainy walks"),
    "art":("frame","frame two paintings side by side on my wall"),
    "friend":("companion","hatch a companion egg and share my home with a friend"),
    "fruit":("strawberr","grow strawberries alongside my carrots"),
    "boat":("sail","sail a little boat beyond the shore"),
    "map":("map","draw a map and mark my favourite places"),
    "chimes":("wind chime","hang wind chimes that play when the breeze blows"),
    "swing":("swing","swing from a tree branch by the shore"),
    "fishing":("fish","catch fish from my pier"),
    "stars":("telescope","watch the stars through a telescope"),
    "baking":("bake","bake bread in a little oven"),
    "swim":("swim","swim across the pond"),
    "kite":("kite","fly a kite when the wind picks up"),
    "fireflies":("firefl","catch fireflies in a jar and release them at dusk"),
    "sew":("sew","sew a blanket for my bed"),
    "snow":("snowman","roll snow into a snowman in winter"),
    "bridge":("bridge","build a bridge I can walk across over water"),
}

def wish(topic):
    return "I wish I could "+GAPS[topic][1]+"."

def topic_of(text):
    text=text.lower()
    if "egg" in text and ("friend" in text or "hatch" in text):return "friend"
    return next((k for k,(token,_) in GAPS.items() if token in text),None)

def allowed(text):
    if not text.startswith("I wish I could ") or not text.endswith("."): return False
    if re.search(r"permission|allow|let me|may i|can i|could i|approve|access|please|authorize|authorise|consent|grant|[?<>\r\n]",text,re.I):
        return False
    key=topic_of(text)
    return key is not None and text.lower().split()[4]==GAPS[key][1].split()[0]

def clean_board(notes, fulfilled=()):
    result=[]
    seen=set(fulfilled)
    for text in notes:
        topic=topic_of(text)
        if topic and topic not in seen:
            result.append(text if allowed(text) else wish(topic))
            seen.add(topic)
    return result[:16]
