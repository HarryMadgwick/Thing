using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class EverlingView
{
    Transform ocean,bean,hand,boots,rod,line,bobber,catchFish,rolling,ovenObj,loaf,swingPivot,swimRing,telescope;
    Transform[] people=new Transform[3],snowPile=new Transform[3];
    int atlasPage;
    string greeting="";
    float greetingUntil;
    bool visiting;
    string gesture="";
    Transform otherHand;
    [Serializable] class Visit {public string action;public int section;public float x,z;}
    [Serializable] class Landmarks {public Landmark[] nodes;}
    [Serializable] class Landmark {public string id; public float x,z;}
    Landmark[] landmarks;

    void PrepareOutdoors(Transform island){
        landmarks=JsonUtility.FromJson<Landmarks>(Resources.Load<TextAsset>("MeadowMap").text).nodes;
        bean=rig.human=Bundle(island,"Human visitor",new(1,0,-2));
        Part(bean,"E9A746",new(0,.73f,0),new(.82f,.69f,.76f),PrimitiveType.Capsule);
        Part(bean,"FFDEAA",new(0,1,-.22f),new(.74f,.63f,.45f),Ball);
        Part(bean,"9B4451",new(0,1.31f,0),new(.94f,.24f,.92f),Ball);
        Part(bean,"D56152",new(0,1.41f,0),new(.73f,.34f,.74f),Ball);
        Part(bean,"FFF0CC",new(0,1.61f,0),Vector3.one*.21f,Ball);
        Part(bean,"397575",new(0,.68f,0),new(.94f,.19f,.85f),Ball);
        boots=Bundle(bean,"Feet",Vector3.zero);
        foreach(int side in new[]{-1,1}){
            Part(bean,"412637",new(.15f*side,1.04f,-.43f),new(.072f,.12f,.06f),Ball);
            var arm=Part(bean,"C05B3A",new(side*.43f,.51f,0),new(.22f,.48f,.24f),Ball);
            if(side==1)hand=arm;else otherHand=arm;
            Part(boots,"693934",new(.2f*side,.13f,-.06f),new(.33f,.25f,.48f),Ball);
        }
        bean.gameObject.SetActive(false);
        rod=Bundle(island,"Fishing tackle",Vector3.zero);
        Part(rod,"94512F",new(.52f,1.36f,-.92f),new(.053f,1.32f,.053f),Disc).Rotate(-52,0,0);
        Part(rod,"F6C461",new(.53f,.86f,-.38f),Vector3.one*.18f,Ball);
        line=Part(rod,"EEE7C9",new(.52f,.71f,-1.96f),new(.012f,2.89f,.012f));
        bobber=Part(rod,"EE5242",new(.52f,-.78f,-1.96f),Vector3.one*.17f,Ball);
        catchFish=Part(rod,"64C9CD",Vector3.zero,new(.32f,.57f,.25f),Ball);
        Part(catchFish,"E9AF43",new(0,-.52f,0),new(1.31f,.28f,.72f),Ball);
        Part(catchFish,"30354B",new(0,.21f,-.42f),Vector3.one*.18f,Ball);
        rolling=Part(island,"E5F8FF",Vector3.zero,Vector3.one,Ball);
        for(int i=0;i<3;i++){
            snowPile[i]=Part(island,"FAFFFF",new(-1.43f+.49f*i,.25f,-1.78f),Vector3.one*.52f,Ball);
            var snow=people[i]=Bundle(island,"Snow friend",new(-1.65f+i*1.26f,0,1.25f));
            for(int j=0;j<3;j++)Part(snow,"F7FEFF",new(0,.45f+j*.535f,0),Vector3.one*(1.02f-j*.2f),Ball);
            Part(snow,"E65B43",new(0,1.29f,0),new(.81f,.16f,.78f),Ball);
            Part(snow,"F59430",new(0,1.51f,-.36f),new(.12f,.12f,.32f),Ball);
            Part(snow,"3F3347",new(0,1.89f,0),new(.48f,.14f,.48f),Disc);
            Part(snow,"3F3347",new(0,1.78f,0),new(.79f,.032f,.79f),Disc);
            foreach(int side in new[]{-1,1}){
                Part(snow,"323046",new(.113f*side,1.61f,-.28f),Vector3.one*.072f,Ball);
                Part(snow,"734C34",new(.51f*side,1.06f,0),new(.07f,.57f,.07f)).Rotate(0,0,-side*60);
            }
            snow.gameObject.SetActive(false);
            snowPile[i].gameObject.SetActive(false);
        }
        rod.gameObject.SetActive(false);
        rolling.gameObject.SetActive(false);
        ovenObj=Bundle(island,"Kitchen oven",new(-6.68f,.11f,4.35f));
        Part(ovenObj,"8B6F5C",new(0,.34f,0),new(.82f,.68f,.92f));
        Part(ovenObj,"B8593E",new(0,.92f,0),new(.74f,.58f,.82f),Ball);
        Part(ovenObj,"3B2825",new(.37f,.8f,0),new(.12f,.28f,.34f));
        Part(ovenObj,"FF8B36",new(.39f,.78f,0),new(.09f,.16f,.22f),Ball);
        Part(ovenObj,"5A4946",new(-.12f,1.35f,0),new(.16f,.6f,.16f),Disc);
        loaf=Part(ovenObj,"DF9F53",new(.4f,.69f,.25f),new(.28f,.16f,.22f),Ball);
        ovenObj.gameObject.SetActive(false);
        var swingTree=Bundle(island,"Shore swing",new(.92f,0,-10f));
        Part(swingTree,"7C4A2E",new(0,1.22f,0),new(.28f,1.22f,.28f),Disc);
        Part(swingTree,"589A55",new(.12f,2.45f,0),new(1.55f,1.05f,1.45f),Ball);
        Part(swingTree,"7C4A2E",new(-.48f,2.15f,0),new(1.1f,.16f,.16f));
        swingPivot=Bundle(swingTree,"Swing pivot",new(-.92f,2.12f,0));
        foreach(int side in new[]{-1,1})
            Part(swingPivot,"CBB286",new(side*.22f,-.78f,0),new(.03f,.78f,.03f),Disc);
        Part(swingPivot,"9E5D38",new(0,-1.56f,0),new(.52f,.07f,.26f));
        swimRing=Part(island,"E5FAFF",Vector3.zero,new(1.25f,.035f,1.25f),Disc);
        swimRing.gameObject.SetActive(false);
        telescope=Bundle(island,"Telescope",new(-6.05f,.13f,-8.55f));
        telescope.rotation=Quaternion.Euler(0,215,0);
        for(int i=0;i<3;i++){
            var leg=Part(telescope,"8B5536",new(Mathf.Cos(i*2.094f)*.22f,.42f,Mathf.Sin(i*2.094f)*.22f),new(.05f,.48f,.05f),Disc);
            leg.localRotation=Quaternion.Euler(Mathf.Sin(i*2.094f)*18,0,-Mathf.Cos(i*2.094f)*18);
        }
        var tube=Bundle(telescope,"Tube",new(0,.92f,0));
        tube.localRotation=Quaternion.Euler(-28,0,0);
        Part(tube,"D8A648",Vector3.zero,new(.16f,.42f,.16f),Disc).localRotation=Quaternion.Euler(90,0,0);
        Part(tube,"4C5566",new(0,0,-.4f),new(.19f,.06f,.19f),Disc).localRotation=Quaternion.Euler(90,0,0);
        telescope.gameObject.SetActive(false);
    }

    void OutdoorFrame(float t,float progress){
        if(!bean)return;
        if(rig.mode==MeadowCamera.Mode.Human && rig.visitorInside)
            door.localRotation=Quaternion.Euler(0,-96,0);
        var w=life.island;
        if(ocean)ocean.position=new(rig.center.x,ocean.position.y,rig.center.z);
        if(rig.mode==MeadowCamera.Mode.Atlas)RenderSettings.fog=false;
        bool here=!walking && life.route.Length==0;
        bool fishing=here && life.action=="fish";
        rod.gameObject.SetActive(fishing);
        if(fishing){
            rod.position=body.position;
            float pull=Mathf.Clamp01((4-life.remaining+progress)/3);
            float y=-.76f+.06f*Mathf.Sin(t*5)+pull*1.7f;
            bobber.localPosition=new(.52f,y,-1.96f);
            line.localScale=new(.012f,2.17f-y,.012f);
            line.localPosition=new(.52f,(2.17f+y)/2,-1.96f);
            catchFish.gameObject.SetActive(pull>.23f);
            catchFish.localPosition=bobber.localPosition+Vector3.down*.32f;
            catchFish.localRotation=Quaternion.Euler(0,0,24*Mathf.Sin(t*13));
        }
        for(int i=0;i<3;i++){
            snowPile[i].gameObject.SetActive(i<w.snowballs);
            people[i].gameObject.SetActive(i<w.snowmen);
        }
        rolling.gameObject.SetActive(here && life.action=="roll_snow");
        if(rolling.gameObject.activeSelf){
            float r=.09f+.22f*(1-(life.remaining-progress)/8f);
            rolling.position=body.position-body.forward*(.7f+r)+Vector3.up*r;
            rolling.localScale=Vector3.one*r*2;
            rolling.Rotate(120*Time.deltaTime,0,0);
        }
        if(ovenObj){
            ovenObj.gameObject.SetActive(w.oven);
            bool baking=here && life.action=="bake";
            loaf.gameObject.SetActive(w.loaves>0 || baking);
            if(baking){
                float rise=1+.25f*Mathf.Sin(t*4);
                loaf.localScale=new(.28f*rise,.16f*rise,.22f*rise);
            }else loaf.localScale=new(.28f,.16f,.22f);
        }
        if(telescope)telescope.gameObject.SetActive(life.purse!=null && life.purse.Has("stars"));
        CountryFrame(t,progress,here);
        bool swimming=here && life.action=="swim";
        if(swimRing){
            swimRing.gameObject.SetActive(swimming);
            if(swimming){
                float phase=(16-life.remaining+progress)/16f;
                float across=Mathf.Sin(phase*Mathf.PI);
                float stroke=Mathf.Sin(t*5);
                float wet=Mathf.SmoothStep(0,1,(across-.28f)*3);
                body.position=new Vector3(2.8f+2.23f*across,wet*(-.35f+.05f*stroke),-1.4f-1.02f*Mathf.Clamp01(across*3)+.17f*across);
                body.rotation=Quaternion.Euler(-20*wet,Mathf.Lerp(-90,90,Mathf.SmoothStep(0,1,(phase-.44f)*8)),0);
                for(int i=0;i<arms.Length;i++)arms[i].localRotation=Quaternion.Euler(55*stroke,0,(i==0?-1:1)*75);
                swimRing.position=new Vector3(body.position.x,.09f,body.position.z);
                float ringScale=1.1f+.25f*Mathf.Sin(t*5);
                swimRing.localScale=new(.66f*wet*ringScale,.005f,.32f*wet*ringScale);
            }
        }
        bool swinging=here && life.action=="swing";
        if(swingPivot){
            float arc=swinging?Mathf.Sin(t*2.4f)*32f:Mathf.Sin(t*.8f)*2.5f;
            swingPivot.localRotation=Quaternion.Euler(arc,0,0);
            if(swinging){
                var seat=swingPivot.TransformPoint(new Vector3(0,-1.48f,0));
                float mount=Mathf.Clamp01(Mathf.Min(14-life.remaining+progress,life.remaining-progress)*2);
                body.position=Vector3.Lerp(body.position,seat,mount);
                body.rotation=Quaternion.Euler(arc*.6f,0,0);
                for(int i=0;i<arms.Length;i++)arms[i].localRotation=Quaternion.Euler(15,0,(i==0?-1:1)*127);
            }
        }
        var keys=Keyboard.current;
        if(!expanded && keys!=null){
            if(keys.mKey.wasPressedThisFrame)OpenAtlas();
            if(keys.bKey.wasPressedThisFrame)ToggleHuman();
        }
        UpdateTouchPad();
        bean.gameObject.SetActive(rig.mode==MeadowCamera.Mode.Human);
        if(!bean.gameObject.activeSelf || expanded)return;
        var dir=new Vector3((keys!=null?(keys.dKey.isPressed?1:0)-(keys.aKey.isPressed?1:0):0)+rig.touchMove.x,0,
                           (keys!=null?(keys.wKey.isPressed?1:0)-(keys.sKey.isPressed?1:0):0)+rig.touchMove.y);
        if(dir.sqrMagnitude>1)dir.Normalize();
        bool sprint=keys!=null && keys.leftShiftKey.isPressed || rig.touchMove.magnitude>.85f;
        var step=Quaternion.Euler(0,rig.Heading,0)*dir*Mathf.Min(.22f,Time.deltaTime*(sprint?7:4));
        if(dir.sqrMagnitude>0){
            MoveBean(new(step.x,0,0));MoveBean(new(0,0,step.z));
            bean.rotation=Quaternion.Slerp(bean.rotation,Quaternion.LookRotation(-step),Time.deltaTime*13);
        }
        for(int i=0;i<2;i++)boots.GetChild(i).localPosition=new(i==0?-.2f:.2f,.13f,-.06f+(dir.sqrMagnitude>0?.17f*Mathf.Sin(12*t+i*Mathf.PI):0));
        bool wave=greetingUntil>t && gesture=="wave";
        bool embrace=greetingUntil>t && gesture=="hug" && Vector3.Distance(body.position,bean.position)<2.5f;
        if(embrace || wave){
            var facing=bean.position-body.position;facing.y=0;
            if(facing.sqrMagnitude>.001f)bean.rotation=Quaternion.LookRotation(facing);
        }
        otherHand.localPosition=new(-.43f,embrace?.79f:.51f,embrace?-.46f:0);
        otherHand.localRotation=Quaternion.Euler(embrace?90:0,0,0);
        hand.localPosition=new(.43f,wave?.91f:.51f,0);
        hand.localRotation=Quaternion.Euler(0,0,wave?40*Mathf.Sin(t*12):0);
        if(embrace){
            hand.localPosition=new(.43f,.79f,-.46f);
            hand.localRotation=Quaternion.Euler(90,0,0);
            if(here)foreach(var arm in arms)arm.localRotation=Quaternion.Euler(90,0,0);
        }
        if(wave && arms.Length>0 && here)arms[0].localRotation=Quaternion.Euler(0,0,110+35*Mathf.Sin(10*t));
        if(Vector3.Distance(bean.position,body.position)>4)return;
        if(keys!=null){
            if(keys.eKey.wasPressedThisFrame){
                expanded=rig.reading=true;
                ChangeTab(0);
            }else if(keys.fKey.wasPressedThisFrame)_=Interact("wave");
            else if(keys.gKey.wasPressedThisFrame)_=Interact("hug");
        }
    }

    void UpdateTouchPad(){
        rig.touchMove=Vector2.zero;
        rig.blockDrag=false;
        var touch=Touchscreen.current;
        if(touch==null || expanded || (rig.mode!=MeadowCamera.Mode.Human && rig.mode!=MeadowCamera.Mode.Free))return;
        var center=new Vector2(88,88);
        foreach(var t in touch.touches){
            if(!t.press.isPressed)continue;
            var pos=t.position.ReadValue();
            if(Vector2.Distance(pos,center)<=76){
                rig.blockDrag=true;
                rig.touchMove=Vector2.ClampMagnitude((pos-center)/52f,1);
                break;
            }
        }
    }

    bool Walkable(Vector3 p){
        int exp=life?.purse?.expansions??0;
        float r=12.95f+3f*exp;
        return p.x*p.x+p.z*p.z<r*r || Mathf.Abs(p.x)<.62f && p.z>=-15.3f-3f*exp && p.z<0;
    }

    void MoveBean(Vector3 step){
        var p=bean.position+step;
        bool annex=rig.hasAnnex && p.z>9.32f && p.z<13.73f && p.x> -5.48f && p.x<(life.family.rooms==2?2.56f:-.83f);
        if(!Walkable(p) && !annex)return;
        bool hall=p.x> -6.92f && p.x<.94f && p.z>3.72f && p.z<9.32f;
        bool doorLane=Mathf.Abs(p.x+3)<.53f && p.z>2.98f && p.z<3.76f;
        bool passage=rig.hasAnnex && Mathf.Abs(p.x+4.48f)<.45f && p.z>9.2f && p.z<10.12f;
        if(p.x> -7.66f && p.x<1.67f && p.z>3.02f && p.z<10.05f && !hall && !doorLane && !passage)return;
        if(annex && bean.position.z<9.32f && !passage)return;
        if(annex && Mathf.Abs(p.x+.45f)<.3f && Mathf.Abs(p.z-11.4f)>.43f)return;
        if(rig.hasAnnex && p.z>=9.95f && p.z<14.43f && p.x> -6.16f && p.x<(life.family.rooms==2?3.26f:-.14f) && !annex)return;
        if((p.x-4.48f)*(p.x-4.48f)+(p.z+1.4f)*(p.z+1.4f)<2.6f)return;
        rig.visitorInside=hall || annex || passage || doorLane;
        p.y=rig.visitorInside?.11f:Height(p);
        bean.position=p;
    }

    async Task Interact(string action){
        if(visiting)return;
        visiting=true;gesture="";
        var p=bean.position-Center(life.section);
        try{
            var v=new Visit{action=action,section=life.section,x=p.x,z=p.z};
            var result=await ApiPost(Api+"visit",JsonUtility.ToJson(v));
            if(result.ok)gesture=action;
            greeting=result.ok?JsonUtility.FromJson<Reply>(result.text).reply:"Move closer or wait a moment.";
        }catch(Exception){greeting="Unable to reach Everling.";}
        finally{visiting=false;greetingUntil=Time.time+3;}
    }

    void ToggleHuman(){
        if(rig.mode==MeadowCamera.Mode.Human){PreviewIsland(life.section);return;}
        expanded=rig.reading=false;
        rig.visitorInside=false;
        rig.mode=MeadowCamera.Mode.Human;
        bean.position=Center(life.section)+new Vector3(1,0,-2);
    }

    void OpenAtlas(int target=-1){
        expanded=rig.reading=false;
        if(target<0 && rig.mode==MeadowCamera.Mode.Atlas){PreviewIsland(0);return;}
        rig.atlasZoom=18+3.5f*rig.count;
        rig.atlasCenter=Vector3.zero;
        rig.mode=MeadowCamera.Mode.Atlas;
        StreamRows(life);
    }

    void DrawExplorer(){
        if(!bean || life==null || expanded)return;
        bool human=rig.mode==MeadowCamera.Mode.Human;
        if(GUI.Button(new Rect(Screen.width-152,54,140,31),human?"Leave Human   B":"Human   B"))ToggleHuman();
        if(GUI.Button(new Rect(Screen.width-152,91,140,31),"Island map   M"))OpenAtlas();
        if(GUI.Button(new Rect(Screen.width-152,128,140,28),"View   "+rig.mode))rig.CycleMode();
        if(GUI.Button(new Rect(Screen.width-152,160,68,28),"Eyes V"))rig.ToggleEyes();
        if(GUI.Button(new Rect(Screen.width-80,160,68,28),"Home C"))rig.ToggleCottage();
        if(human || rig.mode==MeadowCamera.Mode.Free){
            var pad=new Rect(24,Screen.height-152,128,128);
            GUI.Box(pad,"Move\n"+(rig.touchMove.sqrMagnitude>.05f?"*":""));
        }
        if(human){
            bool near=Vector3.Distance(bean.position,body.position)<=4;
            if(near){
                float bx=Screen.width/2-135,by=Screen.height-96;
                if(GUI.Button(new Rect(bx,by,84,34),"Talk (E)")){expanded=rig.reading=true;ChangeTab(0);}
                if(GUI.Button(new Rect(bx+92,by,84,34),"Wave (F)"))_=Interact("wave");
                if(GUI.Button(new Rect(bx+184,by,84,34),"Hug (G)"))_=Interact("hug");
            }
            GUI.Box(new Rect(Screen.width/2-210,Screen.height-54,420,36),Time.time<greetingUntil?greeting:
                near?"Tap or press E Talk, F Wave, G Hug":"WASD / Pad walk   Drag look");
        }
        if(rig.mode!=MeadowCamera.Mode.Atlas)return;
        GUI.Box(new Rect(Screen.width/2-110,Screen.height-49,220,32),$"Island diameter {26+rig.count*6}m");
    }

    void DrawChart(GUIStyle text,GUIStyle small){
        var w=life.island;
        if(GUILayout.Button("View island overview   /   M"))OpenAtlas();
        GUILayout.Label($"{w.bridges} bridges   {w.fish} fish   {w.loaves} loaves   {w.snowmen} snowmen",small);
        if(w.charted==0 || w.markers==null)return;
        GUILayout.Label(life.name+"'s favourite places",text);
        var area=GUILayoutUtility.GetRect(100,204,GUILayout.ExpandWidth(true));
        var mid=area.center;
        var old=GUI.color;
        void Dot(float x,float y,float width,float height,Color c){
            GUI.color=c;GUI.DrawTexture(new Rect(x-width/2,y-height/2,width,height),Texture2D.whiteTexture);
        }
        Dot(mid.x,mid.y,area.width,198,Ink("78BEC1"));
        for(int i=-30;i<=30;i++)Dot(mid.x,mid.y+i*3,Mathf.Sqrt(901-i*i)*5.8f,3,Ink("E6CE8E"));
        foreach(var pt in landmarks){
            int rank=Array.IndexOf(w.markers,pt.id);
            var x=mid.x+pt.x*6.1f;var y=mid.y-pt.z*6.1f;
            Dot(x,y,rank<0?4:17,rank<0?4:17,rank<0?Ink("748153"):Ink("A33A2D"));

        }
        GUI.color=old;
        for(int i=0;i<w.markers.Length;i++){
            var pt=Array.Find(landmarks,n=>n.id==w.markers[i]);
            if(pt==null)continue;
            float x=mid.x+pt.x*6.1f,y=mid.y-pt.z*6.1f;
            GUI.Label(new Rect(x-7,y-10,14,20),(i+1).ToString(),new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold});
            GUILayout.Label((i+1)+"   "+pt.id,small);
        }
    }
}
