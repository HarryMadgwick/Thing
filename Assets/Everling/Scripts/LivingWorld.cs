using UnityEngine;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

public partial class EverlingView
{
    [Serializable] public class Home {
        public Workshop workshop;
        public long[] trees;
        public string[] structures,blooms,changes;
        public string moving_to,pot,lantern,item,preferred,intention,project,surprise;
        public long mural,companion_picture,surprise_until;
    }

    Transform house,front,door,plots,projects,lantern,pot,ember,tool,handle,tip;
    Transform[] arms,leaves;
    readonly List<(Transform root,Transform left,Transform right)> butterflies=new();
    Material wall,toolMaterial;
    Texture2D mural, companionTexture;
    Material companionWall;
    Transform companionFrame;
    long shownCompanion;
    bool loadingCompanion;
    float doze,stroke,cheer,blinkTime,nextBlink,orient;
    long previousTick=-1,shownPicture=-1;
    bool downloading;
    string lastAction;
    float ideaUntil;
    static readonly Dictionary<string,Vector3> Pots=new(){
        {"kitchen",new(-6.63f,1.2f,5.81f)},{"studio",new(.62f,1.1f,5.28f)},
        {"hearth",new(-1.85f,.1f,7.63f)},{"orchard",new(-8.09f,0,2.57f)},
        {"bluff",new(-6.86f,.13f,-8.83f)}
    };

    void BindWorld(Transform island)
    {
        house=island.Find("Home");
        arms=Array.FindAll(body.GetComponentsInChildren<Transform>(true),x=>x.parent==body && Mathf.Abs(x.localPosition.y-.56f)<.001f);
        leaves=Array.FindAll(body.GetComponentsInChildren<Transform>(true),x=>x.parent==body && x.localPosition.y>1.5f);
        if(!house) return;
        rig.expandedWorld=true;
        front=house.Find("Shell"); door=front.Find("Door"); ember=house.Find("Ember0");
        plots=island.Find("Plots"); projects=island.Find("Projects"); lantern=island.Find("PortableLantern"); pot=island.Find("Flowerpot");
        var canvas=house.Find("Canvas");
        wall=canvas.GetComponent<Renderer>().material;
        // Reuse the cottage's timber and brass trim without changing the authored scene.
        companionFrame=new GameObject("Second picture").transform;
        companionFrame.SetParent(house,false);
        companionFrame.position=new Vector3(-5.62f,2.16f,9.13f);
        foreach(Transform part in house){
            var offset=part.position-canvas.position;
            if(Mathf.Abs(offset.x)>.01f || Mathf.Abs(offset.y)>.01f || Mathf.Abs(offset.z)>.23f ||
               !part.TryGetComponent<Renderer>(out var renderer))continue;
            var copy=Instantiate(part,companionFrame,false);
            copy.localPosition=offset;
            if(part==canvas)companionWall=copy.GetComponent<Renderer>().material;
        }
        companionFrame.localScale=new Vector3(.8f,.8f,1);
        companionFrame.gameObject.SetActive(false);
        var white=eyes.GetComponentsInChildren<MeshRenderer>(true).First(x=>x.sharedMaterial.name=="FFFFFF").sharedMaterial;
        var dark=eyes.GetComponentsInChildren<MeshRenderer>(true).First(x=>x.sharedMaterial.name=="242039").sharedMaterial;
        PrepareMarket(island,white);
        PrepareOutdoors(island);
        PrepareFamily(island);
        PrepareCountry(island);
        PreparePastimes(island);
        var green=leaves[0].GetComponent<Renderer>().sharedMaterial;
        Transform Piece(Transform parent,PrimitiveType type,Material mat,Vector3 size,Vector3 point){
            var shape=GameObject.CreatePrimitive(type);
            Destroy(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent,false);
            shape.transform.localScale=size;shape.transform.localPosition=point;
            shape.GetComponent<Renderer>().sharedMaterial=mat;
            return shape.transform;
        }
        tool=new GameObject("Hand tool").transform;
        tool.SetParent(body,false);
        toolMaterial=new Material(white){color=new Color(.64f,.35f,.16f)};
        handle=Piece(tool,PrimitiveType.Cylinder,toolMaterial,new(.065f,.33f,.065f),Vector3.up*.24f);
        tip=Piece(tool,PrimitiveType.Cube,dark,new(.23f,.17f,.12f),Vector3.up*.57f);
        for(int i=0;i<7;i++){
            var root=new GameObject("Meadow moth").transform;
            root.SetParent(island,false);
            var left=Piece(root,PrimitiveType.Sphere,i%2==0?white:green,new(.18f,.033f,.115f),new(-.07f,0,0));
            var right=Piece(root,PrimitiveType.Sphere,i%2==0?white:green,new(.18f,.033f,.115f),new(.07f,0,0));
            butterflies.Add((root,left,right));
        }
        nextBlink=Time.time+1.3f;
    }

    void ReleaseWorld(){
        foreach(var mat in marketColors)Destroy(mat);
        if(ground) Destroy(ground);
        if(companionWall) Destroy(companionWall);
        if(companionTexture) Destroy(companionTexture);
        if(wall) Destroy(wall);
        if(mural) Destroy(mural);
        if(toolMaterial) Destroy(toolMaterial);
    }

    async Task PaintWall(long id,bool second=false){
        if(second)loadingCompanion=true; else downloading=true;
        try {
            var response=await ApiGet(Api+"gallery/"+id+"/png");
            if(!response.ok || stop.IsCancellationRequested || !wall) return;
            var bytes=response.bytes;
            var next=new Texture2D(2,2);
            if(!next.LoadImage(bytes)){Destroy(next);return;}
            if(second){
                if(companionTexture)Destroy(companionTexture);
                companionWall.mainTexture=companionTexture=next;
                companionWall.color=Color.white;
                shownCompanion=id;
            }else{
                if(mural) Destroy(mural);
                wall.mainTexture=mural=next;
                wall.color=Color.white;
                shownPicture=id;
            }
        } catch(System.Net.Http.HttpRequestException) { } catch(OperationCanceledException) { }
        finally {if(second)loadingCompanion=false; else downloading=false;}
    }

    void ReconcileWorld(Home h)
    {
        UpdateWorkshop(h.workshop);
        SyncPastimes(h.workshop);
        SyncFamily();
        foreach(Transform site in plots){
            int i=site.GetSiblingIndex();
            if(h.trees==null || i>=h.trees.Length) continue;
            long planted=h.trees[i];
            var tree=site.Find("Tree");
            tree.gameObject.SetActive(planted>=0);
            tree.localScale=Vector3.one*(planted<=0?1:Mathf.Lerp(.16f,1,(life.seq-planted)/600f));
            site.Find("Flowers").gameObject.SetActive(h.blooms!=null && Array.IndexOf(h.blooms,site.name)>=0);
        }
        foreach(Transform built in projects)
            built.gameObject.SetActive(h.structures!=null && Array.IndexOf(h.structures,built.name)>=0);
        long other=h.companion_picture;
        if(other>0 && other!=shownCompanion && !loadingCompanion) _=PaintWall(other,true);
        companionFrame.gameObject.SetActive(other>0 && other==shownCompanion && shownPicture==h.mural && other!=shownPicture);
        if(h.mural>0 && h.mural!=shownPicture && !downloading) _=PaintWall(h.mural);
        if(h.mural==0 && shownPicture>0){wall.mainTexture=null;shownPicture=0;}
        if(lastAction!=life.action){
            if(lastAction!=null && h.surprise_until>life.seq) cheer=1.3f;
            ideaUntil=Time.time+4;
            lastAction=life.action;
        }
    }

    float Face(float t)
    {
        if(life.route!=null && life.route.Length>0) return turn;
        Vector3 aim=body.position;
        string furnishing=life.action switch {
            "write"=>"desk","compose"=>"piano","rest"=>"bench","sleep"=>"bed",
            "relocate"=>life.home?.workshop?.target?.kind,_=>null
        };
        if(furnishing!=null && movable.TryGetValue(furnishing,out var piece) &&
           (life.action=="relocate" || life.home?.workshop?.furniture?.Any(p=>p.kind==furnishing)==true)){
            if(life.action=="sleep")return piece.eulerAngles.y;
            var toward=piece.position-body.position;
            return Mathf.Atan2(-toward.x,-toward.z)*Mathf.Rad2Deg;
        }
        switch(life.action){
            case "watch_rain": aim=new Vector3(-5.61f,1.6f,3.4f); break;
            case "plant_berries": case "pick_berries": aim=berryBed.position; break;
            case "fish": return 0;
            case "build_oven": case "bake": return 90;
            case "make_farm": case "mill": case "build_mill": case "reap": case "sow": return 180;
            case "swim": return -90;
            case "swing": return 0;
            case "stargaze": return 35;
            case "bridge": return -90;
            case "extend": case "reclaim": return 180;
            case "together": aim=buddy.position; break;
            case "make_bed": case "incubate": aim=new Vector3(-1.7f,0,12.76f); break;
            case "shop": aim=stall.position; break;
            case "hang_chimes": aim=bells.position; break;
            case "sculpt": case "assemble": case "design": case "arrange":
                if(life.home?.workshop?.target!=null)aim=life.home.workshop.target.Point;
                break;
            case "chop": case "replant": case "flowers":
                var plot=plots?plots.Find(life.destination):null;
                if(plot) aim=plot.position; break;
            case "move": case "place":
                if(life.action=="move")aim=(life.home.item=="lantern"?lantern:pot).position;
                else if(life.home.workshop?.target!=null)aim=life.home.workshop.target.Point;
                else if(Pots.TryGetValue(life.destination,out var p)) aim=p; break;
            case "plant": case "harvest": case "water": case "eat": return 90;
            case "decorate": return 180;
            case "drink": case "write": return -90;
            case "sleep": return 0;
            case "compose": return life.destination=="studio"?160:12;
            case "explore": return 55*Mathf.Sin(.77f*t)+24*Mathf.Sin(1.57f*t);
            default: return 13*Mathf.Sin(t*.85f);
        }
        var d=aim-body.position;
        return d.sqrMagnitude<.01f?0:Mathf.Atan2(-d.x,-d.z)*Mathf.Rad2Deg;
    }

    void AnimateWorld(float t,float progress,bool asleep,bool hatching)
    {
        var h=life.home;
        if(!house || h==null) return;
        if(previousTick<0 && asleep)doze=1;
        if(previousTick!=life.seq){previousTick=life.seq; ReconcileWorld(h);}
        float dt=Time.deltaTime;
        var pos=body.position;
        rig.inside=pos.x> -7.25f && pos.x<1.25f && pos.z>3.2f && pos.z<9.59f;
        if(rig.hasAnnex && pos.z>=9.59f && pos.z<14.18f && pos.x> -5.9f && pos.x<(life.family.rooms==2?3:-.4f))rig.inside=true;
        front.gameObject.SetActive(!rig.cutaway);
        FamilyFrame(t,progress);
        door.localRotation=Quaternion.RotateTowards(door.localRotation,Quaternion.Euler(0,
            Vector3.Distance(pos,door.position)<1.85f?-96:0,0),dt*180);
        ember.localScale=new Vector3(.28f,.58f+.09f*Mathf.Sin(t*9),.26f);
        bool indoors=rig.inside;
        float level=indoors?.11f:Height(pos);
        body.position+=Vector3.up*level;
        bool hauling=!string.IsNullOrEmpty(h.workshop?.cargo);
        bool carrying=hauling || !string.IsNullOrEmpty(h.moving_to);
        bool occupied=!walking && life.route.Length==0;
        string a=occupied?life.action:"";
        bool working=a=="build_mill" || a=="build_oven" || a=="make_farm" || a=="mill" || a=="bridge" || a=="draw_map" || a=="reclaim" || a=="extend" || a=="make_bed" || a=="sculpt" || a=="assemble" || a=="chop" || a=="construct" || a=="build" || a=="write" || a=="paint" || a=="decorate";
        float phase=(life.seq+progress)*4.5f;
        stroke=Mathf.Lerp(stroke,working?1:0,dt*10);
        tool.gameObject.SetActive(working);
        if(working){
            bool heavy=a=="bridge" || a=="reclaim" || a=="extend" || a=="make_bed" || a=="sculpt" || a=="assemble" || a=="construct" || a=="build" || a=="chop";
            tip.localScale=heavy?new Vector3(.16f,.2f,.35f):new Vector3(.1f,.16f,.1f);
            tool.localPosition=new Vector3(.58f,.72f,-.53f);
            tool.localRotation=Quaternion.Euler(heavy?-58+58*Mathf.Cos(phase):-50+21*Mathf.Sin(phase),0,10*Mathf.Sin(phase));
        }
        doze=Mathf.MoveTowards(doze,asleep?1:0,dt*1.6f);
        bool movedBed=h.workshop?.furniture?.Any(p=>p.kind=="bed")==true;
        if(doze>0 && (life.destination=="bedroom" || movedBed && life.action=="sleep")){
            body.position+=(movedBed?new Vector3(0,.81f,0):new Vector3(-.36f,.81f,.54f))*doze;
            body.rotation*=Quaternion.Euler(36*doze,0,doze*12);
        }
        if(!hatching){
            var scale=body.localScale;
            scale.y=1-.34f*doze+.028f*Mathf.Sin(t*(3-doze*1.7f));
            if(walking) body.position+=Vector3.up*(.085f*Mathf.Abs(Mathf.Sin(stride)));
            if(a=="rest") scale.y*=.78f;
            if(a=="sing") scale.y+=.085f*Mathf.Sin(t*8);
            if(a=="play") scale.y+=.09f*Mathf.Sin(t*8);
            body.localScale=scale;
        }
        if(cheer>0){
            cheer=Mathf.Max(0,cheer-dt);
            body.position+=Vector3.up*(.28f*Mathf.Abs(Mathf.Sin(cheer*Mathf.PI*2/1.3f)));
        }
        bool tend=a=="bake" || a=="reap" || a=="sow" || a=="roll_snow" || a=="snowman" || a=="plant_berries" || a=="pick_berries" || a=="plant" || a=="water" || a=="flowers" || a=="replant" || a=="harvest";
        float slope=walking?Mathf.Clamp((level-lastHeight)/Mathf.Max(.001f,dt)*19,-18,18):0;
        lastHeight=level;
        if(a=="sculpt")tip.localScale=new Vector3(.32f,.07f,.28f);
        float lean=hauling?-12:a=="sculpt"?-20+18*Mathf.Sin(phase):a=="design"?12+7*Mathf.Cos(t*3):slope;
        orient=Mathf.Lerp(orient,tend?-24+11*Mathf.Sin(phase):a=="imagine"?16:lean,dt*7);
        body.rotation*=Quaternion.Euler(orient,0,stroke*5*Mathf.Sin(phase));
        if(t>=nextBlink){
            blinkTime=t;nextBlink=t+2.1f+2.7f*Mathf.Abs(Mathf.Sin(t*8.93f));
        }
        float blink=Mathf.Clamp01(Mathf.Abs(t-blinkTime-.084f)/.084f);
        eyes.localScale=new Vector3(1,Mathf.Max(.065f,blink*(1-doze)),Mathf.Lerp(.28f,1,blink*(1-doze)));
        for(int i=0;i<arms.Length;i++){
            int sign=i==0?-1:1;
            float lift=carrying?.27f:cheer>0?.48f:a=="sing"?.22f+.12f*Mathf.Sin(phase):tend?.11f:0;
            if(a=="sew")lift=.16f+sign*.13f*Mathf.Sin(phase);
            if(a=="compose")lift=.24f+.1f*Mathf.Sin(phase*2+i*Mathf.PI);
            if(working && i==1) lift=.22f+.1f*Mathf.Sin(phase);
            arms[i].localPosition=new Vector3(sign*(carrying?.32f:.588f),.56f+lift,
                carrying?-.72f:a=="sew"?-.61f:a=="compose"?-.6f:working && i==1?-.48f:tend?-.45f+.09f*Mathf.Sin(phase):-.19f);
            arms[i].localRotation=Quaternion.Euler(walking?sign*38*Mathf.Sin(stride):tend?61:0,0,sign*(26+lift*165));
        }
        foreach(var leaf in leaves){
            float sign=Mathf.Sign(leaf.localPosition.x);
            float angle=42+doze*40+(life.mind?.mood=="curious"?-14:0);
            leaf.localRotation=Quaternion.Euler(5*Mathf.Sin(3*t),0,-sign*angle+6*Mathf.Sin(t*4)+
                (walking?9*Mathf.Sin(stride-.44f):0));
        }
        AnimatePastimes(a,t,progress);
        MarketFrame(t);
        CarryFurniture(h.workshop,t);
        PositionItem(pot,h.pot,h.item!="lantern");
        PositionItem(lantern,h.lantern,h.item=="lantern");
        void PositionItem(Transform prop,string site,bool selected){
            if(!prop)return;
            if(carrying && !hauling && selected) {
                prop.position=body.TransformPoint(0,.54f,-.82f);
                prop.localScale=Vector3.one*.82f;
            } else if(h.workshop?.furniture!=null && Array.Exists(h.workshop.furniture,q=>q.kind==(prop==pot?"flowerpot":"lantern"))){
                // Placement and rotation are applied when the workshop revision changes.
            } else if(site!=null && Pots.TryGetValue(site,out var location)){
                if(site=="studio" && movable.TryGetValue("desk",out var desk))
                    location=desk.TransformPoint(.01f,1.1f,-.72f);
                prop.position=location;prop.localScale=Vector3.one;
            }
        }
        for(int i=0;i<butterflies.Count;i++){
            var fly=butterflies[i];float f=t*.61f+i*2.4f;
            fly.root.position=new Vector3(Mathf.Cos(f*.56f)*(3+i),1.15f+.5f*Mathf.Sin(f*3),-3.7f+Mathf.Sin(f)*(1.3f+i*.62f));
            fly.root.rotation=Quaternion.Euler(0,Mathf.Sin(f)*80,0);
            fly.left.localRotation=Quaternion.Euler(0,0,48*Mathf.Sin(t*19+i));
            fly.right.localRotation=Quaternion.Inverse(fly.left.localRotation);
        }
    }

    void Thoughts(){
        if(!house || rig.mode==MeadowCamera.Mode.Eyes || expanded || life?.home==null || !online || life.action=="hatch") return;
        string line=life.home.surprise_until>life.seq?life.home.surprise:Time.time<ideaUntil?life.home.intention:"";
        if(string.IsNullOrWhiteSpace(line)) return;
        var pt=lens.WorldToScreenPoint(body.position+Vector3.up*2.18f);
        if(pt.z<=0 || pt.x<0 || pt.x>Screen.width) return;
        var style=new GUIStyle(GUI.skin.box){fontSize=14,alignment=TextAnchor.MiddleCenter,wordWrap=true};
        GUI.Box(new Rect(Mathf.Clamp(pt.x-135,8,Screen.width-278),Mathf.Clamp(Screen.height-pt.y-53,8,Screen.height-60),270,48),line,style);
    }
}
