"""Compact, versioned works. Render only when someone opens or exports one."""
from io import BytesIO
from random import Random
import struct
import wave


def make_work(s):
    w=s.island
    seed=(s.seed*7919+s.seq*17+w.completed)%2147483647
    r=Random(seed)
    recent=s.mind.episodes[-6:]
    memory=max(recent,key=lambda e:abs(e.benefit)+r.random()*.4,default=None)
    place=memory.place if memory else s.destination
    feeling=memory.feeling if memory else s.mind.mood
    nouns=dict(shore="sand",pond="lily pads",clearing="grass",garden="leaves",grove="branches",cottage="window")
    subject=nouns.get(place,place)
    tone=r.choice(["Honey","Indigo","Amber","Silver","Rose","Copper"])
    title=f"{tone} {subject.title()}  /  {w.completed+1:03}"
    minute=w.minute
    hour=f"{minute//60:02}:{minute%60:02}"
    theme=f"{w.season} · Day {w.day} · {hour} · {w.weather} · {feeling}"
    work=dict(version=1,seq=s.seq,seed=seed,title=title,theme=theme,place=place,
              description=f"Inspired by the {place}.",text="",night=minute<360 or minute>=1140)
    if s.action=="paint":
        work.update(kind="Painting",style=r.choice(["Landscape","Mosaic","Orbits"]),tone=tone)
    elif s.action=="compose":
        tempo=r.randrange(72,92) if feeling in ("sleepy","peaceful") else r.randrange(96,122)
        root=r.choice([48,50,53,55])
        intervals=[0,2,3,5,7,8,10] if w.weather in ("Mist","Rain") else [0,2,4,5,7,9,11]
        def note(index):
            return root+12*(index//7)+intervals[index%7]
        notes=[]
        degree=r.randrange(7)
        for bar,chord in enumerate(r.choice([[0,3,5,4],[0,5,1,4],[0,2,3,0]])):
            for off in (0,2,4):
                notes.append([bar*8,7,note(chord+off),44])
            beat=0
            while beat<8:
                degree=(r.choice([chord,chord+2,chord+4]) if beat==0 else
                        max(0,min(9,degree+r.choice([-2,-1,1,2]))))
                length=min(8-beat,r.choice([1,1,2,2,3]))
                notes.append([bar*8+beat,length,note(7+degree),r.randint(65,87)])
                beat+=length
        work.update(kind="Music",tempo=tempo,notes=notes,instrument=r.choice([0,10,11,24]))
    else:
        kind=["Diary","Poem","Letter","Story","Book"][(w.completed//3+s.seed)%5]
        moment=r.choice(["a thread of light","a fold of shadow","a small silence","the edge of the sky"])
        detail=f"At the {place} I noticed {moment} on the {subject}."
        thought=r.choice(["I wanted to keep it in my pocket.","It changed as soon as I looked away.",
                          "For a while I forgot to count the minutes.","I wonder if it will be there tomorrow."])
        event=w.last_change or s.mind.reflection
        story=f"A little {tone.lower()} moth lived by the {place}. It collected {moment} from the {subject}."
        end=r.choice(["At dawn it gave the light back to the sky.","By dusk it had made a lantern for a lost ant.",
                      "It folded its treasure into a map and flew home."])
        texts={"Diary":f"{hour}   {w.weather}\n\n{event}\n{detail} {thought}",
               "Poem":f"On the {subject}\n{moment} —\n{w.season.lower()} holds its breath.\n\n{thought}",
               "Letter":f"Dear friend,\n\n{detail} {thought} What did you notice today?\n\n{s.name}",
               "Story":f"{story}\n\n{end}",
               "Book":f"I. The visitor\n{story}\n\nII. A secret\nIt hid the treasure beneath a leaf and listened to the wind.\n\nIII. Home\n{end}"}
        work.update(kind=kind,text=texts[kind])
    return work


def painting(work):
    from PIL import Image, ImageDraw
    r=Random(work["seed"])
    sky,water,ink,light = (("#1d214b","#35467d","#111e38","#f9eabb") if work["night"] else
                           ("#ffce98","#59b0b1","#214459","#fff3ce"))
    accent=dict(Honey="#ebac35",Indigo="#655ba1",Amber="#ff8838",Silver="#b0cadb",
                Rose="#ed7b84",Copper="#bb6043")[work["tone"]]
    image=Image.new("RGB",(240,160),sky)
    draw=ImageDraw.Draw(image)
    if work["style"]=="Landscape":
        x=r.randint(40,195)
        draw.ellipse((x-20,16,x+20,56),light)
        for layer,color in enumerate([accent,ink,water]):
            points=[(x,55+layer*22+r.randint(-15,12)) for x in range(0,261,20)]
            draw.polygon([(0,160),*points,(260,160)],color)
        for i in range(70):
            px,y=r.randrange(240),r.randrange(110,160)
            draw.line((px,y,px+r.randrange(3,22),y),r.choice([ink,sky,light]))
        for px in [10,26,205,229]:
            y=r.randrange(38,93)
            draw.rectangle((px, y,px+2,133),ink)
            for j in range(3):
                h=y+j*11
                draw.polygon([(px+1,h),(px-11,h+30),(px+13,h+30)],ink)
    elif work["style"]=="Mosaic":
        for x in range(0,240,20):
            for y in range(0,160,20):
                box=(x,y,x+19,y+19)
                draw.rectangle(box,r.choice([water,ink,accent]))
                start=r.randrange(4)*90
                draw.pieslice(box,start,start+180,r.choice([light,sky,accent]))
    else:
        for _ in range(20):
            x,y,k=r.randrange(240),r.randrange(160),r.randrange(7,46)
            draw.ellipse((x-k,y-k,x+k,y+k),r.choice([water,ink,accent,sky]),light,2)
    out=BytesIO()
    image.resize((720,480),Image.Resampling.NEAREST).save(out,"PNG")
    return out.getvalue()


def variable(n):
    result=[n&127]
    while n>127:
        n>>=7
        result.insert(0,(n&127)|128)
    return bytes(result)


def midi(work):
    events=[]
    for start,length,pitch,power in work["notes"]:
        events.extend([(start*240,144,pitch,power),((start+length)*240-12,128,pitch,0)])
    track=bytearray([0,255,81,3])+(60000000//work["tempo"]).to_bytes(3,"big")
    track.extend([0,192,work["instrument"]])
    last=0
    for tick,*event in sorted(events):
        track.extend(variable(tick-last)+bytes(event))
        last=tick
    track.extend([0,255,47,0])
    return struct.pack(">4sIHHH4sI",b"MThd",6,0,1,480,b"MTrk",len(track))+track


def audio(work):
    import numpy as np
    rate=22050
    unit=30/work["tempo"]
    signal=np.zeros(int((32*unit+1)*rate))
    harmonic={0:2,10:3,11:4,24:2}[work["instrument"]]
    for start,length,pitch,power in work["notes"]:
        i=int(start*unit*rate)
        t=np.arange(int((length*unit+.42)*rate))/rate
        phase=2*np.pi*440*2**((pitch-69)/12)*t
        tone=np.sin(phase)+.24*np.sin(phase*harmonic)*np.exp(-6*t)
        envelope=np.minimum(1,130*t)*np.exp(-2.3*t-13*np.maximum(0,t-length*unit))
        signal[i:i+len(t)] += tone*envelope*power
    output=BytesIO()
    with wave.open(output,"wb") as out:
        out.setparams((1,2,rate,0,"NONE","not compressed"))
        out.writeframes((signal*26000/max(1,abs(signal).max())).astype("<i2").tobytes())
    return output.getvalue()
