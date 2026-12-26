using UnityEngine;

// All coordinates are in the same space as MeadowMap. The front and roof lift
// together, so the interior is the same room seen through the windows.
public static partial class EverlingSetup
{
    static Transform Group(Transform parent,string label){
        var root=new GameObject(label).transform;
        root.SetParent(parent,false);
        return root;
    }

    static void Cottage(Transform island)
    {
        var house=Group(island,"Home");
        var shell=Group(house,"Shell");
        const string oak="89543D", pine="C98250", white="FFF0CB", beam="673B35",
            wall="F3CC96", red="B95239", mint="438A84", gold="FFC75A";
        Transform Box(Transform p,string c,float x,float y,float z,float w,float h,float d)
            =>Shape(p,PrimitiveType.Cube,c,new(x,y,z),new(w,h,d));
        Transform Ball(Transform p,string c,float x,float y,float z,float w,float h,float d)
            =>Shape(p,PrimitiveType.Sphere,c,new(x,y,z),new(w,h,d));
        void B(string c,float x,float y,float z,float w,float h,float d)
            =>Box(house,c,x,y,z,w,h,d);
        void Vase(float x,float y,float z){
            Ball(house,mint,x,y+.16f,z,.29f,.39f,.29f);
            for(int i=-1;i<=1;i++){
                B("557348",x+i*.06f,y+.42f,z,.023f,.34f,.023f);
                Ball(house,i==0?gold:"FE908A",x+i*.09f,y+.57f-i*i*.06f,z,.16f,.15f,.14f);
            }
        }
        void Rug(float x,float z,float w,float d,string color){
            B(color,x,.081f,z,w,.024f,d);
            B("F3CA87",x,.096f,z,w-.23f,.013f,d-.23f);
            B(color,x,.105f,z,w-.33f,.012f,d-.33f);
            foreach(int sign in new[]{-1,1})
                for(int i=0;i<6;i++) B(white,x+sign*(w/2+.04f),.08f,z+d*(i-2.5f)/7,.12f,.022f,.05f);
        }
        for(int j=0;j<20;j++)
            B(j%3==0?"DDA56F":"D49A61",-3,.005f,3.55f+j*.31f,8.6f,.12f,.302f);
        B(wall,-3,1.53f,9.65f,8.7f,3.06f,.18f);
        foreach(int sign in new[]{-1,1}){
            float x=-3+4.3f*sign;
            B(wall,x,1.48f,6.5f,.16f,3,6.3f);
            B(oak,x,.46f,6.5f,.22f,.84f,6.3f);
            B(beam,x,3,6.5f,.26f,.19f,6.5f);
            B(beam,x,1.53f,3.39f,.26f,3.12f,.26f);
            for(int i=0;i<4;i++) B(beam,x,1.5f,4.7f+i*1.55f,.22f,3,.14f);
            float center=-3+sign*2.61f;
            Box(shell,wall,center,1.48f,3.4f,3.37f,3,.19f);
            Box(shell,oak,center,.35f,3.27f,3.37f,.69f,.13f);
            Box(shell,beam,center,1.62f,3.27f,1.72f,1.54f,.2f);
            Box(shell,"FFD788",center,1.62f,3.14f,1.51f,1.32f,.09f);
            Box(shell,beam,center,1.62f,3.06f,1.65f,.086f,.09f);
            Box(shell,beam,center,1.62f,3.06f,.09f,1.45f,.09f);
            Box(shell,pine,center,.89f,3.04f,1.99f,.17f,.41f);
            for(int i=-2;i<=2;i++)
                Ball(shell,i%2==0?"F99676":"759143",center+i*.31f,1.05f,2.97f,.35f,.31f,.34f);
            Box(shell,beam,-3+sign*.94f,1.26f,3.31f,.19f,2.53f,.3f);
            var slab=Box(shell,red,-3,3.94f,6.5f+sign*1.84f,9.56f,.24f,4.33f);
            slab.Rotate(sign*29,0,0);
            for(int i=0;i<6;i++){
                float dist=.18f+i*.68f;
                Box(shell,i%2==0?"B9543B":"C06042",-3,5.12f-dist*.554f,6.5f+sign*dist,
                    9.64f,.22f,.87f).Rotate(sign*29,0,0);
            }
            for(int i=0;i<14;i++){
                float span=6.4f-i*.45f;
                Box(shell,wall,x,3.05f+i*.13f,6.5f,.18f,.14f,span);
            }
        }
        Box(shell,beam,-3,2.75f,3.41f,8.74f,.5f,.34f);
        Box(shell,"914531",-3,5.21f,6.5f,9.7f,.26f,.4f);
        Box(shell,"99614B",-5.8f,4.86f,7.51f,.68f,2.68f,.72f);
        Box(shell,beam,-5.8f,6.16f,7.51f,.87f,.23f,.88f);
        Transform door=Group(shell,"Door");
        door.position=new Vector3(-3.85f,0,3.29f);
        Box(door,mint,.85f,1.26f,0,1.7f,2.52f,.16f);
        for(int i=1;i<5;i++) Box(door,"33716C",i*.34f,1.26f,-.085f,.022f,2.46f,.022f);
        Ball(door,gold,1.41f,1.07f,-.13f,.2f,.2f,.2f);
        Box(door,white,.85f,1.81f,-.11f,.6f,.6f,.07f).Rotate(0,0,45);
        Box(door,"F3AD55",.85f,1.81f,-.16f,.46f,.46f,.07f).Rotate(0,0,45);
        B(beam,-3,3,9.59f,8.7f,.17f,.26f);
        B(oak,-3,.47f,9.5f,8.48f,.85f,.14f);
        B(pine,-3,.91f,9.47f,8.55f,.11f,.19f);
        for(int i=0;i<5;i++) B(beam,-7.21f+2.1f*i,1.53f,9.48f,.18f,3,.21f);
        // Bed, quilt, pillow and bedside lamp.
        Rug(-5.49f,7.16f,2.83f,3.36f,"598E95");
        B(beam,-5.88f,.35f,7.76f,1.96f,.44f,2.75f);
        B(oak,-5.88f,.87f,9,2.04f,1.45f,.18f);
        B(white,-5.88f,.61f,7.7f,1.9f,.31f,2.52f);
        B("468383",-5.88f,.8f,7.29f,1.99f,.21f,1.8f);
        for(int i=0;i<4;i++) B("84BCAC",-5.88f,.915f,6.74f+.35f*i,2,.032f,.095f);
        Ball(house,white,-5.88f,.91f,8.56f,1.51f,.39f,.74f);
        B(pine,-4.49f,.49f,8.91f,.66f,.88f,.72f);
        B(beam,-4.49f,1.1f,8.91f,.07f,.51f,.07f);
        Ball(house,gold,-4.49f,1.44f,8.91f,.52f,.53f,.52f);
        // Painted plaster and frame. Artwork is fetched by its permanent archive ID.
        B(beam,-3,1.98f,9.34f,2.45f,1.73f,.18f);
        B(gold,-3,1.98f,9.22f,2.31f,1.6f,.11f);
        var canvas=Box(house,white,-3,1.98f,9.13f,2.18f,1.44f,.09f);
        canvas.name="Canvas";
        // Hearth, log basket and woven round rug.
        B("8C6353",-1.13f,1.24f,9.04f,1.06f,2.4f,.79f);
        B("49302D",-1.13f,.63f,8.61f,.78f,1.02f,.11f);
        B(beam,-1.13f,1.33f,9,1.37f,.14f,1);
        for(int i=-1;i<=1;i++)
            Ball(house,i==0?gold:"EF7842",-1.13f+i*.17f,.47f,8.5f,.28f,.64f-.22f*i*i,.26f).name="Ember"+i;
        Vase(-1.12f,1.4f,8.74f);
        Rug(-2.98f,6.52f,2.58f,2.53f,"A94842");
        for(int i=0;i<4;i++) B("EDB269",-3,.123f,5.9f+.41f*i,.24f,.018f,.24f);
        // Kitchen with stove, crockery, cutting board and ingredients.
        for(int i=0;i<3;i++){
            float z=4.14f+i*.82f;
            B(mint,-6.72f,.55f,z,.81f,1,.8f);
            B("81B1A0",-6.29f,.5f,z,.055f,.76f,.68f);
            Ball(house,gold,-6.24f,.77f,z,.11f,.1f,.1f);
            B(white,-6.7f,1.1f,z,.94f,.14f,.82f);
        }
        B("434047",-6.7f,1.21f,4.15f,.73f,.06f,.65f);
        Shape(house,PrimitiveType.Cylinder,red,new(-6.72f,1.39f,4.15f),new(.49f,.17f,.49f));
        Ball(house,beam,-6.72f,1.59f,4.15f,.13f,.14f,.13f);
        B(pine,-6.69f,1.19f,5.17f,.67f,.065f,.74f);
        for(int i=0;i<3;i++) Ball(house,"FD9645",-6.88f+i*.18f,1.27f,5.17f,.15f,.15f,.39f);
        B(oak,-6.89f,1.94f,5.04f,.53f,.11f,1.69f);
        for(int i=0;i<4;i++) B(i%2==0?white:gold,-6.82f,2.17f,4.49f+.34f*i,.2f,.31f,.2f);
        // Writing desk, easel, paper and upright piano.
        for(int i=-1;i<=1;i+=2)
            B(beam,.61f,.48f,6+i*.88f,.51f,.93f,.11f);
        B(pine,.61f,1.02f,6,.99f,.15f,2.07f);
        B(white,.46f,1.12f,5.89f,.58f,.03f,.79f);
        B(beam,.53f,1.16f,5.97f,.05f,.04f,.58f);
        Vase(.63f,1.1f,6.72f);
        B(beam,.32f,.77f,8.32f,1.45f,1.46f,.77f);
        for(int i=0;i<12;i++) {
            B(white,-.32f+i*.116f,1.01f,7.78f,.104f,.12f,.42f);
            if(i%3!=0) B("383340",-.36f+i*.116f,1.1f,7.91f,.053f,.1f,.21f);
        }
        Rug(-.31f,5.44f,1.73f,2.72f,"478694");
        for(int i=0;i<3;i++){
            var light=Group(house,"Lamplight").gameObject.AddComponent<Light>();
            light.transform.position=new Vector3(-5.6f+i*2.6f,2.38f,6.83f);
            light.color=new Color(1,.74f,.48f);
            light.range=5.3f;light.intensity=3.2f;
        }
    }
}
