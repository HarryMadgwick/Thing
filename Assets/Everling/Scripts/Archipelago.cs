using UnityEngine;
using System.Collections.Generic;

public partial class EverlingView
{
    readonly Dictionary<int,Transform> islands=new();
    readonly HashSet<Mesh> coastMeshes=new();
    readonly Dictionary<int,Transform> crossings=new();
    readonly Dictionary<string,Material> coastColors=new();
    int shownSection=0,visibleCount=-1,visibleBridges=-1;
    static Vector3 Center(int i)=>Vector3.zero;

    void ShowSection(Life next){
        rig.count=next.purse?.expansions??0;
        rig.islandCenter=Vector3.zero;
        StreamRows(next);
    }

    void StreamRows(Life next){
        if(next?.island==null)return;
        foreach(var pair in coastColors){
            if(pair.Key=="91BF77" || pair.Key=="ADD47D" || pair.Key=="80BE95")
                pair.Value.color=next.island.season=="Winter"?Ink("CDDED8"):Ink(pair.Key);
        }
        if(visibleCount==rig.count && visibleBridges==next.island.bridges)return;
        visibleCount=rig.count;visibleBridges=next.island.bridges;
        if(beach){
            float d=27.8f+6f*rig.count;
            beach.localScale=new Vector3(d,.3f,d);
        }
        foreach(var p in pierParts) p.tr.position=p.pos+Vector3.back*(3f*rig.count);
        if(sculptedExpansions!=rig.count)Sculpt();
        for(int i=1;i<=rig.count;i++){
            if(!islands.ContainsKey(i))RenderIsland(i);
        }
        if(visibleBridges>0 && !crossings.ContainsKey(1))BuildCrossing(1);
    }

    void BuildCrossing(int index){
        var root=crossings[index]=Bundle(house.parent,"Pond bridge",new(4.3f,.05f,-1.4f));
        root.rotation=Quaternion.Euler(0,90,0);
        for(int j=0;j<10;j++)
            Part(root,j%2==0?"B56F42":"DB995A",new(0,.04f,(j-4.5f)*.36f),new(1.1f,.1f,.33f));
        foreach(int side in new[]{-1,1}){
            for(int j=0;j<3;j++)Part(root,"724233",new(side*.52f,-.12f,(j-1)*1.4f),new(.12f,1.2f,.12f));
            Part(root,"EEB55D",new(side*.52f,.52f,0),new(.09f,.09f,3.4f));
        }
    }

    void PreviewIsland(int index){
        shownSection=0;
        rig.LookAtIsland(Vector3.zero);
    }

    Mesh Pebble(){
        var points=new List<Vector3>();
        var triangles=new List<int>();
        for(int j=0;j<=6;j++)for(int i=0;i<10;i++){
            float a=i*Mathf.PI/5,b=(j-3)*Mathf.PI/6;
            points.Add(.5f*new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
            if(j==0)continue;
            int k=j*10+i,n=j*10+(i+1)%10;
            triangles.AddRange(new[]{k-10,k,n,n,n-10,k-10});
        }
        var mesh=new Mesh{name="Pebble"};
        mesh.SetVertices(points);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
        return mesh;
    }

    void ReleaseCoasts(){
        foreach(var mesh in coastMeshes)Destroy(mesh);
        if(shapes.TryGetValue(PrimitiveType.Sphere,out var pebble))Destroy(pebble);
    }

    void RenderIsland(int index){
        if(!shapes.ContainsKey(PrimitiveType.Sphere))shapes[PrimitiveType.Sphere]=Pebble();
        var extraLand=islands[index]=new GameObject("Expansion ring "+index).transform;
        extraLand.position=Vector3.zero;
        var rng=new System.Random(index);
        float Range(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
        const PrimitiveType ball=PrimitiveType.Sphere,disc=PrimitiveType.Cylinder;
        var batches=new Dictionary<Material,List<CombineInstance>>();
        void Add(PrimitiveType type,string hex,Vector3 at,Vector3 size){
            if(!coastColors.TryGetValue(hex,out var mat)){
                mat=new Material(marketColors[0]){color=Ink(hex)};
                marketColors.Add(mat);
                coastColors.Add(hex,mat);
            }
            if(!shapes.TryGetValue(type,out var mesh)){
                var source=GameObject.CreatePrimitive(type);
                mesh=shapes[type]=source.GetComponent<MeshFilter>().sharedMesh;
                source.SetActive(false);
                Destroy(source);
            }
            if(!batches.TryGetValue(mat,out var group))group=batches[mat]=new List<CombineInstance>();
            group.Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(at,Quaternion.identity,size)});
        }
        float inner=13.1f+3f*(index-1), outer=13.1f+3f*index;
        for(int i=0;i<36;i++){
            float a=i*2.4f,r=Range(outer+1.1f,outer+4.2f);
            Add(ball,i%2==0?"96DED9":"B7E8DD",new(r*Mathf.Cos(a),-.855f,r*Mathf.Sin(a)),new(Range(.45f,1.15f),.025f,.11f));
        }
        string[] blossom={"EC9474","FFD772","ECACCC","69A667"};
        for(int i=0;i<44;i++){
            float a=Range(0,6.283f),r=Range(inner+.5f,outer-.6f);
            var p=new Vector3(r*Mathf.Cos(a),0,r*Mathf.Sin(a));
            if(Mathf.Abs(p.x)<1.8f && p.z<-11f)continue;
            if(i<8){
                float h=Range(1.1f,2.3f);
                Add(disc,"925530",p+Vector3.up*h*.5f,new(.35f,h*.5f,.35f));
                Add(ball,"458B61",p+Vector3.up*h,new(2,1.85f,2));
                Add(ball,i%3==0?blossom[index%4]:"78B858",p+new Vector3(.26f,h+.65f,0),new(1.6f,1.55f,1.65f));
            }else if(i<16)Add(ball,"8F9993",p,new(1,Range(.6f,1.4f),.85f));
            else{
                Add(ball,"539045",p,new(.42f,.34f,.4f));
                Add(ball,blossom[(i+index)%3],p+Vector3.up*.19f,new(.23f,.21f,.23f));
            }
        }
        foreach(var batch in batches){
            var tr=Bundle(extraLand,"Ring",Vector3.zero);
            var mesh=new Mesh{name="Expansion batch",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            coastMeshes.Add(mesh);
            mesh.CombineMeshes(batch.Value.ToArray());
            tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            tr.gameObject.AddComponent<MeshRenderer>().sharedMaterial=batch.Key;
        }
    }
    readonly Dictionary<PrimitiveType,Mesh> shapes=new();
}
