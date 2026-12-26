using UnityEngine;
using System.Collections.Generic;

public partial class EverlingView
{
    Transform berryBed, vines, fruit, skiff, stitches, quilt, needle;
    readonly List<Transform> pools=new(), glassDrops=new();
    readonly Dictionary<string,Material> fabrics=new();
    const PrimitiveType Ball=PrimitiveType.Sphere, Disc=PrimitiveType.Cylinder;

    Transform Part(Transform parent,string color,Vector3 pos,Vector3 scale,PrimitiveType type=PrimitiveType.Cube){
        if(!fabrics.TryGetValue(color,out var mat)){
            mat=new Material(marketColors[0]){color=Ink(color)};
            fabrics[color]=mat;
            marketColors.Add(mat);
        }
        var part=GameObject.CreatePrimitive(type);
        Destroy(part.GetComponent<Collider>());
        part.transform.SetParent(parent,false);
        part.transform.localPosition=pos;
        part.transform.localScale=scale;
        part.GetComponent<Renderer>().sharedMaterial=mat;
        return part.transform;
    }

    Transform Bundle(Transform parent,string label,Vector3 pos){
        var tr=new GameObject(label).transform;
        tr.SetParent(parent,false);
        tr.localPosition=pos;
        return tr;
    }

    void PreparePastimes(Transform island){
        // Replace only the two solid simulated window panels at runtime.
        foreach(Transform part in front){
            var p=part.localPosition;
            if(Mathf.Abs(Mathf.Abs(p.x+3)-2.61f)>.01f)continue;
            if(Mathf.Abs(p.z-3.4f)<.01f || Mathf.Abs(p.z-3.27f)<.01f && p.y>1 || Mathf.Abs(p.z-3.14f)<.01f)
                part.gameObject.SetActive(false);
        }
        foreach(int side in new[]{-1,1}){
            var frame=Bundle(front,"Rain window",new(-3+side*2.61f,1.62f,3.4f));
            foreach(int sign in new[]{-1,1}){
                Part(frame,"F3CC96",new(sign*1.22f,-.14f,0),new(.93f,3,.19f));
                Part(frame,"673B35",new(sign*.815f,0,-.12f),new(.12f,1.54f,.32f));
                Part(frame,"673B35",new(0,sign*.71f,-.12f),new(1.6f,.1f,.32f));
            }
            Part(frame,"F3CC96",new(0,-1.15f,0),new(1.51f,.98f,.19f));
            Part(frame,"F3CC96",new(0,1.01f,0),new(1.51f,.7f,.19f));
            var pane=Part(frame,"A2E7EC",Vector3.zero,new(1.52f,1.33f,.023f));
            var mat=pane.GetComponent<Renderer>().sharedMaterial;
            mat.color=new Color(.49f,.85f,.97f,.22f);
            mat.SetFloat("_Surface",1);
            mat.SetInt("_SrcBlend",5);
            mat.SetInt("_DstBlend",10);
            mat.SetInt("_ZWrite",0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue=3000;
            pane.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            for(int i=0;i<12;i++)
                glassDrops.Add(Part(frame,"C5F6FF",new(-.68f+i*.123f,0,-.024f),new(.024f,.065f,.023f),Ball));
        }
        berryBed=Bundle(island,"Strawberry planter",new(-6.08f,0,-1.25f));
        Part(berryBed,"73412D",new(0,.11f,0),new(1.5f,.22f,2.4f));
        foreach(int side in new[]{-1,1}){
            Part(berryBed,"CB8150",new(.73f*side,.18f,0),new(.1f,.33f,2.45f));
            Part(berryBed,"CB8150",new(0,.18f,1.17f*side),new(1.5f,.33f,.1f));
        }
        vines=Bundle(berryBed,"Leaves",Vector3.up*.23f);
        fruit=Bundle(vines,"Strawberries",Vector3.zero);
        for(int i=0;i<8;i++){
            var p=new Vector3((i%2-.5f)*.69f,.09f,(i/2-1.5f)*.56f);
            foreach(int sign in new[]{-1,1})
                Part(vines,sign>0?"53953D":"337455",p+Vector3.right*.13f*sign,new(.38f,.14f,.38f),Ball).Rotate(0,0,sign*28);
            Part(fruit,"EB3944",p+new Vector3(0,.09f,-.12f),new(.225f,.275f,.22f),Ball);
            Part(fruit,"7DBC42",p+new Vector3(0,.23f,-.12f),new(.2f,.055f,.17f),Ball);
            for(int j=0;j<3;j++)Part(fruit,"FFE49D",p+new Vector3((j-1)*.05f,.07f+j%2*.06f,-.22f),Vector3.one*.026f,Ball);
        }
        skiff=Bundle(island,"Little sailboat",Vector3.zero);
        Part(skiff,"703D31",new(0,-.18f,0),new(2.04f,.86f,3.68f),Ball);
        Part(skiff,"D99255",new(0,.12f,0),new(1.96f,.12f,3.55f),Disc);
        Part(skiff,"91502F",new(.42f,1.83f,-1.16f),new(.09f,1.75f,.09f),Disc);
        for(int i=0;i<18;i++){
            float width=1.39f-i*.073f;
            Part(skiff,i%6<2?"E86242":"FFEDBF",new(.42f,1.45f+i*.114f,-1.16f+width*.5f),new(.045f,.12f,width));
        }
        Part(skiff,"E5433A",new(.42f,3.53f,-.82f),new(.06f,.29f,.69f));
        stitches=Bundle(body,"Needlework",new(0,.71f,-.68f));
        Part(stitches,"A53D59",Vector3.zero,new(.88f,.08f,.53f));
        for(int i=0;i<7;i++)Part(stitches,"FCD487",new((i-3)*.116f,.05f,0),new(.068f,.023f,.42f));
        needle=Part(stitches,"E5EEFF",new(.23f,.11f,0),new(.024f,.23f,.024f),Disc);
        foreach(var tr in new[]{stitches,skiff,berryBed})tr.gameObject.SetActive(false);
    }

    Transform sewnDisplay;
    string displayedTextile;
    void DisplaySewing(Island w){
        if(w.sewn==null || w.sewn.Length==0)return;
        string item=System.Array.Find(w.sewn,x=>!x.Contains("blanket") && !x.Contains("quilt"));
        if(item==null || item==displayedTextile)return;
        displayedTextile=item;
        if(sewnDisplay)Destroy(sewnDisplay.gameObject);
        sewnDisplay=Bundle(house,"Handmade "+item,new(1.09f,2.02f,5.47f));
        sewnDisplay.localRotation=Quaternion.Euler(0,90,0);
        int seed=0;
        foreach(char c in item)seed=(seed*31+c)%65521;
        var pattern=new System.Random(seed);
        string color=new[]{"AC3F54","276E80","7474AA","CF6743"}[seed%4];
        bool bag=item.Contains("bag") || item.Contains("purse");
        bool scarf=item.Contains("scarf") || item.Contains("belt");
        bool pillow=item.Contains("pillow") || item.Contains("cushion");
        float width=scarf?.28f:.78f,height=scarf?1.32f:bag?.59f:.77f;
        Part(sewnDisplay,"885034",new(0,height/2+.11f,0),new(width+.16f,.08f,.08f));
        Part(sewnDisplay,color,Vector3.zero,new(width,height,pillow?.28f:.09f),pillow?Ball:PrimitiveType.Cube);
        for(int i=0;i<5;i++)for(int j=0;j<5;j++){
            if(pattern.Next(3)==0)continue;
            var at=new Vector3((i-2)*width*.18f,(j-2)*height*.18f,pillow?-.13f:-.05f);
            Part(sewnDisplay,(i+j)%2==0?"FFD895":"F9EDC4",at,new(width*.096f,height*.096f,.016f)).Rotate(0,0,45);
        }
        if(bag){
            foreach(int side in new[]{-1,1})
                Part(sewnDisplay,"835337",new(.16f*side,.43f,0),new(.063f,.34f,.07f));
            Part(sewnDisplay,"835337",new(0,.59f,0),new(.38f,.06f,.07f));
        }
    }

    void SyncPastimes(Workshop workshop){
        var w=life.island;
        DisplaySewing(w);
        berryBed.gameObject.SetActive(life.purse?.Has("fruit")==true);
        vines.gameObject.SetActive(w.berries>0);
        vines.localScale=Vector3.one*Mathf.Lerp(.32f,1,Mathf.Clamp01(w.berries/65f));
        fruit.gameObject.SetActive(w.berries>=85);
        skiff.gameObject.SetActive(life.purse?.Has("boat")==true);
        if(w.blanket && !quilt && movable.TryGetValue("bed",out var bed)){
            quilt=Bundle(bed,"Handsewn quilt",new(0,.96f,-.48f));
            for(int i=0;i<6;i++)for(int j=0;j<5;j++){
                var p=new Vector3((i-2.5f)*.33f,0,(j-2)*.35f);
                Part(quilt,(i+j)%2==0?"BE4759":"FFCF88",p,new(.329f,.055f,.349f));
                Part(quilt,"FFF0CC",p+Vector3.up*.03f,new(.105f,.018f,.105f)).Rotate(0,45,0);
            }
        }
        int used=0;
        foreach(var hole in workshop.earth){
            if(hole.water<=0 || hole.height>=0)continue;
            if(used==pools.Count){
                var pool=Part(house.parent,"4BBECD",Vector3.zero,Vector3.one,Disc);
                Part(pool,"AAE9E4",new(.13f,1.06f,.12f),new(.31f,.1f,.04f),Ball);
                Part(pool,"468463",new(-.21f,1.08f,-.09f),new(.18f,.2f,.18f),Disc);
                pools.Add(pool);
            }
            var tr=pools[used++];
            tr.gameObject.SetActive(true);
            float fill=hole.water*.0096f;
            float diameter=2*hole.size*Mathf.Sqrt(1-Mathf.Sqrt(1-fill));
            tr.localScale=new(diameter,.011f,diameter);
            tr.position=hole.Point+Vector3.up*(hole.height*(1-fill)-.009f);
        }
        for(int i=used;i<pools.Count;i++)pools[i].gameObject.SetActive(false);
    }

    void AnimatePastimes(string action,float t,float progress){
        bool sewingNow=action=="sew";
        stitches.gameObject.SetActive(sewingNow);
        if(sewingNow)needle.localPosition=new(.24f,.1f+.14f*Mathf.Sin(t*4.5f),0);
        for(int i=0;i<glassDrops.Count;i++){
            var drop=glassDrops[i];
            drop.gameObject.SetActive(life.island.weather=="Rain");
            if(drop.gameObject.activeSelf){
                var p=drop.localPosition;
                p.y=.6f-Mathf.Repeat(i*.37f+t*(.21f+i%4*.08f),1.2f);
                drop.localPosition=p;
            }
        }
        if(!skiff.gameObject.activeSelf)return;
        bool sailing=rig.sailing=action=="sail";
        float angle=sailing?Mathf.Clamp01((36-life.remaining+progress)/36f)*Mathf.PI*2:0;
        float pierOffset=-3f*(life.purse?.expansions??0);
        skiff.position=new Vector3(2+5*Mathf.Sin(angle),-.55f+.055f*Mathf.Sin(t*2),-16.77f+pierOffset-6*(1-Mathf.Cos(angle)));
        skiff.rotation=Quaternion.Euler(0,Mathf.Atan2(5*Mathf.Cos(angle),-6*Mathf.Sin(angle))*Mathf.Rad2Deg,3*Mathf.Sin(t*2));
        if(sailing){
            body.position=skiff.TransformPoint(-.16f,.23f,.64f);
            body.rotation=skiff.rotation*Quaternion.Euler(0,180,0);
        }
    }
}
