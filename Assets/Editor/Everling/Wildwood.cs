using UnityEngine;
using System.Linq;

public static partial class EverlingSetup
{
    static void Wildwood(){
        var map=JsonUtility.FromJson<Map>(Resources.Load<TextAsset>("MeadowMap").text);
        var island=SceneManagerRoot();
        Cottage(island);
        const PrimitiveType ball=PrimitiveType.Sphere, box=PrimitiveType.Cube, trunk=PrimitiveType.Cylinder;
        var landscape=Group(island,"Woodland");
        void Tree(Transform root,int seed){
            float h=1.5f+.17f*(seed%4);
            Shape(root,trunk,"77503E",new(0,h*.52f,0),new(.39f,h*.52f,.39f));
            for(int j=0;j<3;j++){
                var p=new Vector3((j-1)*.52f,h+(j==1?.7f:0),j%2*.22f);
                Shape(root,ball,seed%3==0?"528665":seed%3==1?"347A6D":"86AD56",p,new(1.58f,1.82f,1.51f));
            }
            if(seed%2==0) for(int i=0;i<5;i++)
                Shape(root,ball,"EA8547",new((i-2)*.33f,h+.11f+(i%2)*.46f,-.7f),new(.2f,.2f,.2f));
        }
        Vector3[] clusters={new(-10,0,4),new(-11.4f,0,-.6f),new(-9.8f,0,-2.2f),new(-7.9f,0,-7.5f),
          new(-8.96f,0,8.45f),new(-4.6f,0,10.82f),new(-2,0,11.45f),new(.6f,0,11.61f),
          new(2.69f,0,9.11f),new(5.63f,0,9.82f),new(7.61f,0,8.08f),new(10,0,3.16f),
          new(6.21f,0,1.42f),new(4.21f,0,1.32f),new(10.46f,0,-4.39f),new(8.3f,0,-7.47f),
          new(-10.4f,0,-5.94f),new(6.24f,0,-9.1f)};
        for(int i=0;i<clusters.Length;i++){
            var root=Group(landscape,"Tree "+i);
            root.position=clusters[i];
            Tree(root,i);
        }
        var plots=Group(island,"Plots");
        for(int i=0;i<map.trees.Length;i++){
            var site=map.trees[i];
            var root=Group(plots,site.id);
            root.position=site.Point;
            Shape(root,trunk,"916448",new(0,.13f,0),new(.48f,.13f,.48f));
            Shape(root,trunk,"D59F60",new(0,.27f,0),new(.42f,.02f,.42f));
            var crown=Group(root,"Tree");Tree(crown,i);
            var flowers=Group(root,"Flowers");
            for(int j=0;j<14;j++){
                var p=new Vector3(Mathf.Cos(j*2.4f),0,Mathf.Sin(j*2.4f))*(.58f+.12f*(j%5));
                Shape(flowers,trunk,"528665",p+Vector3.up*.15f,new(.05f,.15f,.05f));
                Shape(flowers,ball,j%2==0?"FFB349":"FBA7AF",p+Vector3.up*.32f,new(.28f,.21f,.28f));
            }
        }
        var projects=Group(island,"Projects");
        var arch=Group(projects,"pergola");
        arch.position=new Vector3(-8.7f,0,1.85f);
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
            Shape(arch,box,"985F41",new(i*.96f,1.35f,j*.97f),new(.15f,2.7f,.15f));
        for(int i=-3;i<=3;i++){
            Shape(arch,box,"C08151",new(i*.38f,2.76f,0),new(.19f,.13f,2.63f));
            Shape(arch,ball,i%2==0?"538553":"679C52",new(i*.39f,2.82f,.68f),new(.68f,.56f,1.5f));
        }
        var deck=Group(projects,"lookout");
        deck.position=new Vector3(-5.8f,0,-8.3f);
        for(int i=-3;i<=3;i++) Shape(deck,box,"B17B56",new(i*.4f,.052f,0),new(.38f,.105f,2.41f));
        for(int i=-1;i<=1;i++) Shape(deck,box,"85563B",new(i*1.24f,.57f,-1.14f),new(.16f,1.14f,.16f));
        Shape(deck,box,"D19858",new(0,1.1f,-1.14f),new(2.75f,.16f,.16f));
        var lamps=Group(projects,"lanterns");
        foreach(int i in new[]{-1,1})for(int j=0;j<3;j++){
            var p=new Vector3(i*.83f,0,-12.6f-j*1.18f);
            Shape(lamps,box,"774C39",p+Vector3.up*.69f,new(.12f,1.6f,.12f));
            Shape(lamps,box,"FFD071",p+Vector3.up*1.58f,new(.36f,.46f,.36f));
            Shape(lamps,box,"673B35",p+Vector3.up*1.86f,new(.49f,.11f,.49f));
        }
        var shelf=Group(projects,"bookshelf");
        shelf.position=new Vector3(-6.88f,0,6.49f);
        Shape(shelf,box,"734837",new(0,.91f,0),new(.48f,1.82f,1.36f));
        for(int i=0;i<7;i++) for(int j=0;j<3;j++)
            Shape(shelf,box,new[]{"DB8D51","3C7971","FFDE86","B75549"}[(i+j)%4],new(.19f,.45f+j*.54f,-.52f+i*.17f),new(.32f,.32f+.04f*(i%4),.14f));
        var nest=Group(projects,"birdhouse");
        nest.position=new Vector3(7.36f,0,5.87f);
        Shape(nest,trunk,"91553A",new(0,.94f,0),new(.15f,.94f,.15f));
        Shape(nest,box,"F6CC81",new(0,2,0),new(.81f,.85f,.72f));
        Shape(nest,ball,"442F34",new(0,2.1f,-.37f),new(.27f,.27f,.07f));
        Shape(nest,box,"D65B3A",new(0,2.47f,0),new(1,.15f,.89f));
        var light=Group(island,"PortableLantern");
        Shape(light,trunk,"FFE898",new(0,.35f,0),new(.42f,.27f,.42f));
        foreach(float y in new[]{.08f,.62f})
            Shape(light,trunk,"574144",new(0,y,0),new(.55f,.07f,.55f));
        Shape(light,ball,"B66943",new(0,.74f,0),new(.19f,.18f,.19f));
        for(int i=0;i<4;i++)
            Shape(light,box,"574144",new(i%2==0?.16f:-.16f,.35f,i<2?.16f:-.16f),new(.045f,.54f,.045f));
        var pot=Group(island,"Flowerpot");
        Shape(pot,trunk,"D57247",new(0,.22f,0),new(.54f,.22f,.54f));
        Shape(pot,trunk,"A94B39",new(0,.43f,0),new(.63f,.066f,.63f));
        for(int i=-1;i<=1;i++){
            Shape(pot,ball,"538553",new(i*.13f,.61f,0),new(.18f,.45f,.2f)).Rotate(0,0,-i*26);
            Shape(pot,ball,"FFD071",new(i*.19f,.85f-i*i*.11f,0),new(.23f,.24f,.26f));
        }
        foreach(Transform child in projects)child.gameObject.SetActive(false);
    }
    static Transform SceneManagerRoot()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Single(o=>o.name=="Haven").transform;
}
