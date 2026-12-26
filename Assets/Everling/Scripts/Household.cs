using UnityEngine;
using System;
using System.Linq;

public partial class EverlingView
{
    [Serializable] public class Household {
        public bool planned,bed;
        public int land,rooms,bond;
        public long hatch_at;
        public string name,activity,place;
        public float x,z,energy,hunger;
    }

    Transform buddy,buddyEyes,friendEgg,nursery,games,smallBed,partition;
    Transform[] buddyFeet;
    Transform[] banks=new Transform[2],roofs=new Transform[2];
    Vector3 buddyFrom,buddyTo;
    bool opened;
    Renderer[] rearWall;
    readonly Vector3 nestPoint=new(-1.72f,.72f,12.76f);

    void PrepareFamily(Transform island){
        buddy=Instantiate(body,island,true);
        buddy.name="Hatchling";
        buddyEyes=buddy.Find("Blink");
        buddyFeet=buddy.Cast<Transform>().Where(x=>x.localPosition.y<.25f).ToArray();
        foreach(var r in buddy.GetComponentsInChildren<MeshRenderer>(true)){
            string tint=r.sharedMaterial.name switch{
                "57C6AF"=>"EF9954","347E76"=>"A15548","42AFA0"=>"DD7353","BCE568"=>"A9D858",_=>null
            };
            if(tint==null)continue;
            var coat=new Material(r.sharedMaterial){color=Ink(tint)};
            marketColors.Add(coat);
            r.sharedMaterial=coat;
        }
        buddy.gameObject.SetActive(false);
        friendEgg=Bundle(island,"Friend egg",Vector3.zero);
        Part(friendEgg,"FFF2CF",new(0,.47f,0),new(.78f,.98f,.78f),Ball);
        for(int i=0;i<8;i++){
            float a=i*Mathf.PI/4;
            Part(friendEgg,"E99956",new(.36f*Mathf.Cos(a),.4f+i%2*.2f,.36f*Mathf.Sin(a)),Vector3.one*.125f,Ball);
        }
        friendEgg.gameObject.SetActive(false);
    }

    void RaiseShore(int index){
        float width=index==0?6.92f:3.85f;
        var bank=banks[index]=Bundle(house.parent,"Reclaimed shore",new(index==0?-3.29f:2.06f,0,12.03f));
        Part(bank,"EAD19B",new(0,-.58f,0),new(width+.68f,.58f,7.75f));
        Part(bank,"91BF77",new(0,-.19f,0),new(width,.37f,7.05f));
        for(int i=0;i<13;i++){
            float x=width*(i/12f-.5f);
            Part(bank,i%2==0?"97A29F":"B9B5A5",new(x,-.3f,3.62f+.18f*Mathf.Sin(i)),new(.82f,.76f,.98f),Ball);
            if(i%3==1)Part(bank,"57955C",new(x,.14f,3.05f),new(.8f,.67f,.65f),Ball);
        }
        foreach(Transform tree in house.parent.Find("Woodland")){
            var p=tree.position;
            if(Mathf.Abs(p.x-bank.position.x)<width*.5f && p.z>9.65f && p.z<15.6f)
                tree.position=new Vector3(bank.position.x+(p.x-bank.position.x)*.9f,0,14.94f);
        }
        foreach(Transform part in house.parent){
            if(part.position.z>10 && Mathf.Abs(part.position.x-bank.position.x)<width*.5f &&
               part.TryGetComponent<Renderer>(out _) && part.localScale.x<1.5f)part.gameObject.SetActive(false);
        }
    }

    void OpenPassage(){
        // Split the existing rear wall around a doorway, preserving both paintings.
        foreach(Transform tr in house.Cast<Transform>().ToArray()){
            if(!tr.TryGetComponent<Renderer>(out _))continue;
            var p=tr.position;
            if(Mathf.Abs(p.x+4.49f)<.01f && Mathf.Abs(p.z-8.91f)<.01f)tr.position+=Vector3.left*2.48f;
            if(Mathf.Abs(p.x+3)<.01f && p.z>9.4f && tr.localScale.x>8 && p.y<2.95f){
                float left=p.x-tr.localScale.x/2,right=p.x+tr.localScale.x/2;
                var copy=Instantiate(tr,house);
                tr.position=new((left-5.22f)/2,p.y,p.z);
                copy.position=new((right-3.74f)/2,p.y,p.z);
                var size=tr.localScale;
                tr.localScale=new(-5.22f-left,size.y,size.z);
                copy.localScale=new(right+3.74f,size.y,size.z);
            }
            if(Mathf.Abs(p.x+5.11f)<.01f && Mathf.Abs(p.z-9.48f)<.01f)tr.position+=Vector3.left*.18f;
            if(Mathf.Abs(p.x+3)<.01f && p.z>9 && p.z<9.4f && tr.localScale.x>2){
                tr.position+=Vector3.right*.38f;
                tr.localScale=new(tr.localScale.x*.8f,tr.localScale.y,tr.localScale.z);
            }
        }
        companionFrame.position+=Vector3.left*.51f;
        Part(house,"DDA56F",new(-4.48f,.04f,9.61f),new(1.48f,.14f,.65f));
        Part(house,"865139",new(-4.48f,2.68f,9.61f),new(1.52f,.7f,.25f));
        foreach(float x in new[]{-5.23f,-3.73f})
            Part(house,"6B4336",new(x,1.2f,9.6f),new(.11f,2.4f,.27f));
        rearWall=house.GetComponentsInChildren<Renderer>(true).Where(r=>{
            var p=r.transform.position;
            return (r.transform.parent==house || r.transform.parent==companionFrame)
                && p.z>=9.1f && p.z<=9.7f && p.y>.42f;
        }).ToArray();
    }

    Transform AddRoom(int i){
        float width=i==0?5.4f:3.4f;
        var room=Bundle(house,i==0?"Friend bedroom":"Playroom",new(i==0?-3.15f:1.25f,0,11.86f));
        for(int j=0;j<14;j++)Part(room,j%2==0?"D49A61":"DDA56F",new(0,.036f,(j-6.5f)*.316f),new(width,.14f,.307f));
        Part(room,"F3CC96",new(0,1.43f,2.22f),new(width,2.86f,.16f));
        Part(room,"89543D",new(0,.39f,2.1f),new(width,.58f,.14f));
        Part(room,"673B35",new(0,2.88f,2.22f),new(width,.17f,.25f));
        float outer=(i==0?-1:1)*width/2;
        Part(room,"F3CC96",new(outer,1.42f,0),new(.16f,2.84f,4.53f));
        foreach(int side in new[]{-1,1})
            Part(room,"673B35",new(outer,1.44f,side*2.2f),new(.23f,2.94f,.25f));
        var roof=roofs[i]=Bundle(room,"Lift roof",Vector3.zero);
        for(int j=0;j<10;j++){
            float z=(j-4.5f)*.47f;
            Part(roof,j%2==0?"B75239":"CE643B",new(0,3.96f-Mathf.Abs(z)*.47f,z),new(width+.32f,.2f,.56f)).Rotate(z>0?25:-25,0,0);
        }
        Part(roof,"7D4031",new(0,4,0),new(width+.42f,.18f,.26f));
        if(i==0){
            partition=Part(room,"F3CC96",new(2.7f,1.43f,0),new(.16f,2.86f,4.4f));
            Part(room,"468C8C",new(-.64f,.128f,-.24f),new(2.68f,.02f,2.56f),Disc);
            Part(room,"FBD78F",new(-.64f,.154f,-.24f),new(2.21f,.012f,2.13f),Disc);
            Part(room,"47877D",new(-.64f,.17f,-.24f),new(1.99f,.012f,1.91f),Disc);
            for(int j=0;j<5;j++)Part(room,j%2==0?"F3AA4C":"E67A60",new(-2+j*.87f,2.1f+.2f*Mathf.Cos(j*1.6f),2.05f),new(.35f,.35f,.08f)).Rotate(0,0,45);
        }else{
            partition.gameObject.SetActive(false);
            Part(room,"F3CC96",new(-1.7f,1.42f,1.25f),new(.16f,2.84f,1.95f));
            Part(room,"F3CC96",new(-1.7f,1.42f,-1.69f),new(.16f,2.84f,1.05f));
            Part(room,"F3CC96",new(-1.7f,2.62f,-.45f),new(.16f,.44f,1.5f));
            Part(roof,"F3CC96",new(.86f,1.4f,-2.22f),new(1.72f,2.8f,.16f));
            Part(room,"C6604D",new(0,.13f,0),new(2.9f,.02f,3.1f),Disc);
            for(int j=0;j<6;j++)Part(room,new[]{"EAB350","428D87","DA694F"}[j%3],new(-.96f+j*.35f,.33f,1.62f),Vector3.one*.34f).Rotate(0,j*22,0);
            Part(room,"FFCA58",new(1,.47f,.73f),Vector3.one*.67f,Ball);
        }
        return room;
    }

    void SyncFamily(){
        var f=life.family;
        if(f==null)return;
        for(int i=0;i<f.land;i++){
            if(!banks[i])RaiseShore(i);
            var p=banks[i].position;
            banks[i].position=new Vector3(p.x,0,p.z);
        }
        if(f.rooms>0 && !opened){
            opened=rig.hasAnnex=true;
            OpenPassage();
            nursery=AddRoom(0);
        }
        if(f.rooms==2 && !games)games=AddRoom(1);
        if(f.bed && !smallBed){
            smallBed=Bundle(house,"Friend bed",new(-1.72f,0,12.76f));
            Part(smallBed,"8F5034",new(0,.32f,0),new(1.57f,.38f,2.09f));
            Part(smallBed,"FFF1C5",new(0,.56f,0),new(1.5f,.22f,2));
            Part(smallBed,"E57854",new(0,.69f,-.23f),new(1.54f,.13f,1.49f));
            for(int j=0;j<4;j++)Part(smallBed,"FFD493",new(0,.76f,-.75f+j*.32f),new(1.55f,.025f,.08f));
            Part(smallBed,"FFF8DA",new(0,.76f,.71f),new(1.18f,.29f,.54f),Ball);
        }
        buddyFrom=buddy.gameObject.activeSelf?buddy.position:nestPoint;
        buddyTo=new Vector3(f.x,0,f.z);
    }

    void FamilyFrame(float t,float progress){
        var f=life.family;
        if(f==null)return;
        if(rearWall!=null){
            bool reveal=rig.cutaway && (rig.mode==MeadowCamera.Mode.Human || (rig.inside && body.position.z>8.95f) || rig.mode==MeadowCamera.Mode.Cottage && rig.showRooms ||
                         f.hatch_at>0 && life.seq-f.hatch_at<12);
            foreach(var r in rearWall)if(r)r.forceRenderingOff=reveal;
        }
        if(life.action=="reclaim" && life.route.Length==0 && f.land<2){
            if(!banks[f.land])RaiseShore(f.land);
            float built=Mathf.Clamp01(1-(life.remaining-progress)/20f);
            banks[f.land].localPosition=new Vector3(f.land==0?-3.29f:2.06f,-1.04f*(1-built),12.03f);
        }
        foreach(var roof in roofs)if(roof)roof.gameObject.SetActive(!rig.cutaway);
        bool hatched=!string.IsNullOrEmpty(f.name);
        friendEgg.gameObject.SetActive(!hatched && life.purse.Has("friend"));
        if(friendEgg.gameObject.activeSelf){
            friendEgg.position=f.hatch_at>0?nestPoint:body.TransformPoint(0,.5f,-.85f);
            float shake=f.hatch_at>0?Mathf.Clamp01(1-(f.hatch_at-life.seq)/12f):0;
            friendEgg.localRotation=Quaternion.Euler(0,0,shake*15*Mathf.Sin(13*t));
        }
        buddy.gameObject.SetActive(hatched);
        if(!hatched)return;
        bool sleeping=f.activity=="sleeping",moving=f.activity=="walking",playing=f.activity=="playing";
        var target=sleeping?nestPoint:buddyTo;
        bool indoors=target.z>3.2f && target.x> -7.25f && target.x<(target.z>9.6f?3:1.25f);
        if(f.activity=="stretching")target=new Vector3(-1.76f,.16f,11.36f);
        else if(!sleeping)target.y=indoors?.16f:Height(target);
        if(!moving && !sleeping && f.activity!="stretching" && Vector3.Distance(body.position,target)<1.35f)
            target+=Vector3.right*(playing?1.24f:.97f);
        var pos=Vector3.Lerp(buddyFrom,target,progress);
        float bounce=playing?.3f*Mathf.Abs(Mathf.Sin(t*4)):moving?.08f*Mathf.Abs(Mathf.Sin(t*7)):0;
        buddy.position=pos+Vector3.up*bounce;
        var dir=moving?target-buddyFrom:playing?body.position-pos:Vector3.back;
        if(dir.sqrMagnitude>.01f)buddy.rotation=Quaternion.Slerp(buddy.rotation,Quaternion.Euler(sleeping?45:0,Mathf.Atan2(-dir.x,-dir.z)*Mathf.Rad2Deg,0),Time.deltaTime*9);
        float size=.74f*Mathf.Clamp01((life.seq-f.hatch_at+progress+.2f)/2);
        buddy.localScale=new Vector3(1,sleeping?.62f:1+.032f*Mathf.Sin(t*4),1)*size;
        buddyEyes.localScale=new Vector3(1,sleeping || t%3.5f<.11f?.06f:1,1);
        for(int i=0;i<buddyFeet.Length;i++){
            var foot=buddyFeet[i];
            var p=foot.localPosition;
            p.z=-.21f+(moving?.18f*Mathf.Sin(t*7+i*Mathf.PI):0);
            foot.localPosition=p;
        }
    }
}
