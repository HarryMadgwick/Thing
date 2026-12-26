using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class EverlingView
{
    [Serializable] public class Spot {
        public string kind,near;
        public float x,z,yaw,size,height;
        public int water;
        public Vector3 Point => new Vector3(x,0,z);
    }
    [Serializable] public class Workshop {
        public Spot[] furniture,earth,parts,pending;
        public Spot target;
        public string cargo,purpose;
        public string[] requests;
        public int revision;
    }

    readonly Dictionary<string,Transform> movable=new();
    readonly List<Transform> beams=new();
    readonly List<(Transform tr,Vector3 pos)> stones=new();
    readonly List<Transform> shrubs=new();
    Mesh ground;
    Vector3[] flat,raised;
    int terrainCount=-1, revision=-1, sculptedExpansions=-1;
    Spot lastHill;
    float lastHeight;
    int note;
    string latest;
    bool folded;

    void BindFurniture(){
        movable["bench"]=bench;
        void Collect(string id,float x,float z,float halfX,float halfZ){
            var group=new GameObject(id).transform;
            group.SetParent(house,false);
            group.position=new Vector3(x,0,z);
            foreach(var tr in house.Cast<Transform>().ToArray()){
                if(!tr.GetComponent<Renderer>() || tr.position.y<.16f)continue;
                Vector3 d=tr.position-group.position;
                if(Mathf.Abs(d.x)<=halfX && Mathf.Abs(d.z)<=halfZ)tr.SetParent(group,true);
            }
            movable[id]=group;
        }
        Collect("desk",.61f,6,.38f,.92f);
        Collect("piano",.32f,8.32f,.71f,.59f);
        Collect("bed",-5.88f,7.76f,.98f,1.32f);
        foreach(Transform tr in house.parent){
            if(!tr.TryGetComponent<Renderer>(out var renderer))continue;
            var mat=renderer.sharedMaterial;
            if(mat && (mat.name=="5CA55A" || mat.name=="418265"))shrubs.Add(tr);
            if(Mathf.Abs(tr.position.y-.006f)<.001f && tr.GetComponent<Renderer>())stones.Add((tr,tr.position));
        }
    }

    float Height(Vector3 point){
        var hills=life?.home?.workshop?.earth;
        if(hills==null)return 0;
        foreach(var p in hills){
            float dx=point.x-p.x,dz=point.z-p.z;
            float f=1-(dx*dx+dz*dz)/(p.size*p.size);
            if(f>0)return f*f*p.height;
        }
        return 0;
    }

    void Sculpt(){
        if(!lawn)return;
        int exp=life?.purse?.expansions??0;
        if(!ground || sculptedExpansions!=exp){
            sculptedExpansions=exp;
            float maxRadius=13.1f+3f*exp;
            const int rings=76, sides=288;
            if(!ground) ground=new Mesh{name="Sculpted grass"};
            flat=new Vector3[(rings+1)*sides];
            raised=new Vector3[flat.Length];
            var indices=new List<int>();
            for(int i=0;i<=rings;i++)for(int j=0;j<sides;j++){
                float angle=2*Mathf.PI*j/sides;
                float radius=maxRadius*Mathf.Min(i+1,rings)/rings;
                int k=i*sides+j, next=i*sides+(j+1)%sides;
                flat[k]=new Vector3(Mathf.Cos(angle)*radius,i==rings?-.27f:0,Mathf.Sin(angle)*radius);
                if(i==0){
                    if(j>0 && j<sides-1) indices.AddRange(new[]{0,next,k});
                }else indices.AddRange(new[]{k-sides,next-sides,k,k,next-sides,next});
            }
            ground.Clear();
            ground.vertices=flat;
            ground.triangles=indices.ToArray();
            lawn.GetComponent<MeshFilter>().sharedMesh=ground;
        }
        for(int i=0;i<flat.Length;i++){
            var v=flat[i];
            v.y+=Height(v);
            raised[i]=lawn.transform.InverseTransformPoint(v);
        }
        ground.vertices=raised;
        ground.RecalculateNormals();
        ground.RecalculateBounds();
        foreach(var path in stones){
            Vector3 p=path.pos,dx=Vector3.right*.08f,dz=Vector3.forward*.08f;
            var normal=new Vector3(Height(p-dx)-Height(p+dx),.16f,Height(p-dz)-Height(p+dz));
            path.tr.position=p+Vector3.up*(Height(p)+.015f);
            path.tr.rotation=Quaternion.FromToRotation(Vector3.up,normal.normalized);
        }
    }

    void UpdateWorkshop(Workshop w){
        if(w==null || revision==w.revision)return;
        if(movable.Count==0)BindFurniture();
        revision=w.revision;
        if(w.earth!=null && (terrainCount!=w.earth.Length || (w.earth.Length>0 && (w.earth.Last().x!=lastHill?.x || w.earth.Last().z!=lastHill?.z || w.earth.Last().height!=lastHill?.height)))){
            lastHill=w.earth.LastOrDefault();
            terrainCount=w.earth.Length;
            Sculpt();
        }
        if(w.furniture!=null)foreach(var p in w.furniture){
            Transform tr;
            if(p.kind=="flowerpot")tr=pot;
            else if(p.kind=="lantern")tr=lantern;
            else if(!movable.TryGetValue(p.kind,out tr))continue;
            bool room=p.x> -7.25f && p.x<1.25f && p.z>3.2f && p.z<9.59f;
            tr.position=p.Point+Vector3.up*(room?.11f:Height(p.Point));
            tr.rotation=Quaternion.Euler(0,p.yaw,0);
            tr.localScale=Vector3.one;
        }
        foreach(var bush in shrubs){
            bool clear=w.furniture?.Any(p=>Vector3.Distance(p.Point,bush.position)<(p.kind=="bed"?2:1.18f))==true
                || w.parts?.Any(p=>Vector3.Distance(p.Point,bush.position)<.72f)==true;
            bush.gameObject.SetActive(!clear);
        }
        if(w.parts==null)return;
        while(beams.Count<w.parts.Length){
            var beam=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(beam.GetComponent<Collider>());
            beam.transform.SetParent(house.parent,false);
            beams.Add(beam.transform);
        }
        for(int i=0;i<beams.Count;i++){
            var tr=beams[i];
            tr.gameObject.SetActive(i<w.parts.Length);
            if(i>=w.parts.Length)continue;
            var p=w.parts[i];
            bool roof=p.kind=="roof",post=p.kind=="post";
            tr.name=p.kind;
            tr.position=p.Point+Vector3.up*(Height(p.Point)+(post?p.height*.5f:p.height));
            tr.rotation=Quaternion.Euler(0,p.yaw,0);
            tr.localScale=post?new Vector3(.16f,p.height,.16f):new Vector3(p.size,p.kind=="panel"?p.height:.17f,roof?p.size:.12f);
            tr.GetComponent<Renderer>().sharedMaterial=(roof?front:bench).GetComponentInChildren<Renderer>(true).sharedMaterial;
        }
    }

    void CarryFurniture(Workshop w,float t){
        if(string.IsNullOrEmpty(w?.cargo) || !movable.TryGetValue(w.cargo,out var tr))return;
        if(cart.gameObject.activeSelf){
            tr.position=cart.TransformPoint(0,.42f,0);
            tr.rotation=cart.rotation;
            tr.localScale=Vector3.one*.58f;
            return;
        }
        tr.position=body.TransformPoint(0,.6f+.04f*Mathf.Sin(stride),-1.14f);
        tr.rotation=Quaternion.Euler(0,body.eulerAngles.y,4*Mathf.Sin(t*3));
        tr.localScale=Vector3.one*.62f;
    }

    void RequestBoard(){
        var notes=life?.home?.workshop?.requests;
        if(notes==null || expanded)return;
        if(note>=notes.Length)note=0;
        if(notes.Length>0 && latest!=notes[0]){latest=notes[0];note=0;}
        float width=Mathf.Min(362,Screen.width-36),height=folded?45:157;
        var box=new Rect(18,Screen.height-height-18,width,height);
        GUI.BeginGroup(box);
        Wood(new Rect(0,0,width,height));
        var heading=new GUIStyle(GUI.skin.label){fontSize=14,fontStyle=FontStyle.Bold};
        heading.normal.textColor=new Color(1,.83f,.56f);
        GUI.Label(new Rect(18,12,width-60,24),"REQUEST BOARD   /   "+life.name,heading);
        if(GUI.Button(new Rect(width-46,9,34,27),folded?"+":"-"))folded=!folded;
        if(!folded){
            var text=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true};
            text.normal.textColor=Color.white;
            GUI.Label(new Rect(19,43,width-38,70),notes.Length>0?notes[note]:"I'm still thinking about what I'd like.",text);
            GUI.Label(new Rect(19,115,140,24),notes.Length>0?$"Wish {note+1} of {notes.Length}":"No requests yet");
            if(notes.Length>1){
                if(GUI.Button(new Rect(width-170,112,73,30),"Newer"))note=(note+notes.Length-1)%notes.Length;
                if(GUI.Button(new Rect(width-92,112,73,30),"Older"))note=(note+1)%notes.Length;
            }
        }
        GUI.EndGroup();
    }
}
