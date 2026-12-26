using UnityEngine;
using System.Linq;

public static partial class EverlingSetup
{
    [System.Serializable] class Map { public Node[] nodes,trees; }
    [System.Serializable] class Node {
        public string id;
        public float x,z;
        public string[] links;
        public Vector3 Point => new Vector3(x,0,z);
    }

    static void Landscape()
    {
        var map = JsonUtility.FromJson<Map>(Resources.Load<TextAsset>("MeadowMap").text);
        Vector3 At(string id) => map.nodes.Single(n=>n.id==id).Point;
        const PrimitiveType ball = PrimitiveType.Sphere, box = PrimitiveType.Cube, disc = PrimitiveType.Cylinder;
        Transform group = new GameObject("Haven").transform;
        Transform Add(PrimitiveType type,string color,Vector3 pos,Vector3 scale) =>
            Shape(group,type,color,pos,scale);

        Add(disc,"72C9D2",new(0,-.98f,0),new(120,.12f,120));
        Add(disc,"EAD19B",new(0,-.57f,0),new(27.8f,.3f,27.8f));
        for(int i=0;i<56;i++){
            float angle = i*2.4f;
            float radius = 14.1f+(i%9)*.85f;
            Add(ball,i%2==0?"B7E8DD":"96DED9",new(Mathf.Cos(angle)*radius,-.855f,Mathf.Sin(angle)*radius),
                new(.4f+.19f*(i%5),.024f,.09f));
        }
        foreach(var node in map.nodes) {
            var marker = new GameObject(node.id).transform;
            marker.SetParent(group);
            marker.position = node.Point;
            foreach(var link in node.links) {
                if(string.CompareOrdinal(node.id,link)>=0) continue;
                Vector3 end = At(link);
                int count = Mathf.CeilToInt(Vector3.Distance(end,node.Point)/.55f);
                for(int i=1;i<count;i++){
                    Vector3 p = Vector3.Lerp(node.Point,end,(float)i/count);
                    if(p.z>3.25f && p.x>-7.35f && p.x<1.35f || p.z< -12.25f) continue;
                    Add(disc,i%2==0?"C6CE8B":"C9CD8D",p+Vector3.up*.006f,new(.44f,.009f,.34f)).Rotate(0,33*i,0);
                }
            }
        }
        Vector3 pond = At("pond")+Vector3.right*1.68f;
        Add(disc,"DCD69A",pond+Vector3.up*.025f,new(3.12f,.03f,2.48f));
        Add(disc,"56B5C6",pond+Vector3.up*.06f,new(2.89f,.02f,2.26f));
        for(int i=0;i<6;i++){
            float a=i*1.23f;
            var p=pond+new Vector3(.95f*Mathf.Cos(a),.095f,.76f*Mathf.Sin(a));
            Add(disc,"40896D",p,new(.37f,.013f,.32f));
            if(i%2==0) Add(ball,"FFB3B8",p+Vector3.up*.085f,new(.18f,.14f,.18f));
        }
        Vector3 garden = At("garden")+Vector3.left*1.55f;
        Add(box,"835640",garden+Vector3.up*.08f,new(1.65f,.16f,2.4f));
        for(int side=-1;side<=1;side+=2){
            Add(box,"C88855",garden+new Vector3(side*.8f,.17f,0),new(.12f,.34f,2.52f));
            Add(box,"C88855",garden+new Vector3(0,.17f,side*1.2f),new(1.7f,.34f,.12f));
        }
        for(int i=0;i<12;i++){
            var p=garden+new Vector3((i%3-1)*.5f,.23f,(i/3-1.5f)*.56f);
            Add(ball,i%3==0?"FFAE48":"EF774A",p,new(.35f,.32f,.35f));
            Add(ball,"40896D",p+Vector3.up*.18f,new(.17f,.24f,.16f)).Rotate(0,0,i%2==0?-32:32);
        }
        for(int i=0;i<9;i++)
            Add(box,i%2==0?"BA7E50":"CC905E",new(0,.045f,-12.45f-i*.33f),new(1.46f,.12f,.31f));
        foreach(int side in new[]{-1,1})
            for(int i=0;i<3;i++)
                Add(disc,"815648",new(.69f*side,-.18f,-12.55f-i*1.2f),new(.2f,.58f,.2f));
        // Clusters leave the walking corridors and dock open.
        for(int i=0;i<40;i++){
            float a=i*2.4f;
            Vector3 p = new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*12.69f;
            if(Mathf.Abs(p.x)<1.55f && p.z<0) continue;
            float size=.34f+.13f*(i%4);
            Add(ball,i%2==0?"8A9C94":"AEB4A1",p,new(size,.65f*size,size*.83f));
            if(i%3==0) continue;
            Vector3 shrub=p*.88f;
            for(int j=-1;j<=1;j++){
                float h=j==0?.73f:.49f;
                Add(ball,i%2==0?"5CA55A":"418265",shrub+new Vector3(.31f*j,.1f,.16f*j),
                    new(h,h*1.22f,h));
            }
        }
        for(int i=0;i<8;i++){
            Vector3 post = new Vector3(-5.65f,.35f,-3.02f+i*.5f);
            Add(box,"F5DAA4",post,new(.16f,.7f,.13f));
            Add(ball,"F5DAA4",post+Vector3.up*.35f,new(.16f,.19f,.13f));
        }
        for(int i=0;i<2;i++)
            Add(box,"EBBE86",new(-5.62f,.21f+i*.33f,-1.26f),new(.09f,.11f,3.7f));
        for(int i=0;i<10;i++){
            float angle=i*.62f;
            var p=pond+new Vector3(1.51f*Mathf.Cos(angle),.08f,1.18f*Mathf.Sin(angle));
            if(p.x>3.34f)
                Add(ball,i%2==0?"91A29D":"CEC2A1",p,new(.32f,.25f,.36f));
        }
    }
}
