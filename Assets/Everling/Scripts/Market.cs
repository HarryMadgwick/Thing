using System;
using System.Collections.Generic;
using UnityEngine;

public partial class EverlingView
{
    [Serializable] public class Product {
        public string key,name;
        public int price;
    }
    [Serializable] public class Purse {
        public bool chimes_hung;
        public int gift_count,expansions,coins,paid_day,spent,reserve;
        public string goal,plan;
        public string[] owned,ledger;
        public Product[] catalog;
        public bool Has(string key)=>owned!=null && Array.IndexOf(owned,key)>=0;
    }

    readonly List<Material> marketColors=new();
    Transform stall,cart,umbrella,bells;
    float nextRing;
    Texture2D purseIcon;

    Texture2D DrawCoinBag(){
        var tex=new Texture2D(48,38,TextureFormat.RGBA32,false);
        varnish.Add(tex);
        for(int y=0;y<38;y++)for(int x=0;x<48;x++){
            Color c=Color.clear;
            float dx=(x-17)/15f,dy=(y-14)/13f;
            float d=dx*dx+dy*dy;
            if(d<1 || (y>21 && y<35 && Mathf.Abs(x-17)<(y-16)*.72f))
                c=Color.Lerp(Ink("A75125"),Ink("4A1C24"),Mathf.Clamp01(d));
            if(y>=23 && y<27 && Mathf.Abs(x-17)<10)c=y==26?Ink("FFEA88"):Ink("DE8215");
            if(Mathf.Abs(x-15)+Mathf.Abs(y-14)<6)c=Ink("FFCB46");
            for(int i=0;i<2;i++){
                float radius=Vector2.Distance(new Vector2(x,y),new Vector2(36-i*8,16-i*6));
                if(radius<=10)c=radius>8?Ink("6C2820"):radius>6?Ink("FFF095"):
                    Mathf.Abs(x-(36-i*8))<2?Ink("FFE37D"):Ink("ED9012");
            }
            tex.SetPixel(x,y,c);
        }
        tex.Apply(false,true);
        return tex;
    }

    void PrepareMarket(Transform island,Material source){
        Transform Group(string label,Vector3 position){
            var root=new GameObject(label).transform;
            root.SetParent(island,false);
            root.position=position;
            return root;
        }
        Material Paint(string color){
            var m=new Material(source){color=Ink(color)};
            marketColors.Add(m);
            return m;
        }
        var oak=Paint("A25D36");var dark=Paint("57312C");var gold=Paint("FFC347");
        var red=Paint("E75F39");var cream=Paint("FFF0B7");var teal=Paint("298F85");
        Transform Make(Transform root,Material mat,Vector3 point,Vector3 scale,PrimitiveType type=PrimitiveType.Cube){
            var part=GameObject.CreatePrimitive(type);
            Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(root,false);
            part.transform.localPosition=point;
            part.transform.localScale=scale;
            part.GetComponent<Renderer>().sharedMaterial=mat;
            return part.transform;
        }
        stall=Group("Wish shop",new(-4.8f,0,-5.35f));
        stall.rotation=Quaternion.Euler(0,225,0);
        Make(stall,oak,new(0,.39f,0),new(1.65f,.78f,.81f));
        Make(stall,dark,new(0,.81f,0),new(1.89f,.1f,.99f));
        Make(stall,gold,new(0,.44f,-.42f),new(.34f,.34f,.07f),PrimitiveType.Sphere);
        for(int i=-3;i<=3;i++){
            var stripe=i%2==0?cream:red;
            Make(stall,stripe,new(i*.28f,1.95f,0),new(.282f,.12f,1.2f)).Rotate(-12,0,0);
            Make(stall,stripe,new(i*.28f,1.71f,-.55f),new(.282f,.26f,.11f));
            Make(stall,stripe,new(i*.28f,1.59f,-.55f),new(.28f,.21f,.11f),PrimitiveType.Sphere);
        }
        cart=Group("Handcart",Vector3.zero);
        Make(cart,oak,new(0,.33f,0),new(1.18f,.12f,1.38f));
        foreach(int sign in new[]{-1,1}){
            Make(stall,dark,new(sign*.79f,1.38f,.21f),new(.09f,1.25f,.09f));
            Make(stall,sign==1?gold:teal,new(sign*.41f,1,0),new(.34f,.32f,.34f));
            Make(stall,cream,new(sign*.41f,1,0),new(.06f,.34f,.36f));
            Make(cart,oak,new(sign*.56f,.47f,0),new(.08f,.26f,1.38f));
            Make(cart,dark,new(sign*.35f,.36f,-.94f),new(.055f,.065f,1.1f));
            Make(cart,dark,new(sign*.65f,.29f,0),new(.58f,.09f,.58f),PrimitiveType.Cylinder).Rotate(0,0,90);
            Make(cart,gold,new(sign*.75f,.29f,0),new(.14f,.14f,.14f),PrimitiveType.Sphere);
        }
        umbrella=Group("Rain umbrella",Vector3.zero);
        Make(umbrella,oak,new(.51f,1.25f,0),new(.06f,1.36f,.06f));
        Make(umbrella,teal,new(0,1.96f,0),new(2.1f,.53f,2.1f),PrimitiveType.Sphere);
        Make(umbrella,gold,new(0,2.24f,0),Vector3.one*.15f,PrimitiveType.Sphere);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            Make(umbrella,i%2==0?teal:cream,new(.88f*Mathf.Cos(a),1.87f,.88f*Mathf.Sin(a)),
                new(.48f,.23f,.48f),PrimitiveType.Sphere);
        }
        bells=Group("Porch chimes",new(-4.12f,2.71f,2.84f));
        Make(bells,oak,new(0,-.04f,0),new(.57f,.08f,.13f));
        for(int i=-2;i<=2;i++){
            Make(bells,dark,new(i*.113f,-.2f,0),new(.013f,.34f,.013f));
            Make(bells,gold,new(i*.113f,-.48f,0),new(.064f,.18f+.025f*i,.064f),PrimitiveType.Cylinder);
        }
        foreach(var item in new[]{bells,umbrella,cart})item.gameObject.SetActive(false);
    }

    void MarketFrame(float t){
        var p=life.purse;
        if(p==null)return;
        bool riding=p.Has("furniture") && !string.IsNullOrEmpty(life.home.workshop?.cargo);
        cart.gameObject.SetActive(p.Has("furniture"));
        cart.rotation=Quaternion.Euler(0,body.eulerAngles.y,0);
        var at=body.position+cart.forward*1.53f;
        at.y=rig.inside?.11f:Height(at);
        cart.position=riding?at:new Vector3(-6.65f,0,-5.45f);
        if(!riding) cart.rotation=Quaternion.Euler(0,28,0);
        umbrella.gameObject.SetActive(p.Has("rain") && life.island.weather=="Rain" && !rig.inside);
        umbrella.position=body.position;
        umbrella.rotation=Quaternion.Euler(0,body.eulerAngles.y,0);
        bool hung=p.Has("chimes") && life.purse.chimes_hung;
        bells.gameObject.SetActive(hung);
        if(!hung)return;
        bells.localRotation=Quaternion.Euler(0,0,7*Mathf.Sin(t*2.6f));
        if(t>nextRing && !music.isPlaying && Vector3.Distance(body.position,bells.position)<4){
            nextRing=t+65;
            if(volume>0)PlayForeground(chime);
        }
    }

    void DrawPurse(){
        var p=life?.purse;
        if(p==null || expanded)return;
        if(!purseIcon)purseIcon=DrawCoinBag();
        var button=new Rect(18,124,240,43);
        var style=new GUIStyle(GUI.skin.button){padding=new RectOffset(48,10,5,5),fontSize=13};
        bool open=GUI.Button(button,$"Purse   {p.coins} gold   /   Shop",style);
        GUI.DrawTexture(new Rect(29,128,43,34),purseIcon);
        if(open){
            rig.reading=expanded=true;
            ChangeTab(5);
        }
    }

    void DrawShop(GUIStyle text,GUIStyle small){
        var p=life.purse;
        if(p==null){GUILayout.Label("Waiting for the island purse.",text);return;}
        var title=new GUIStyle(text){fontStyle=FontStyle.Bold,fontSize=16};
        title.normal.textColor=shineColor;
        GUILayout.Label($"{life.name}'s purse     {p.coins} gold",title);
        GUILayout.Label("Daily allowance  +10      Rent  -1      Electricity  -1",small);
        GUILayout.Label($"Net per day  +8      Savings cushion  {p.reserve}      Spent  {p.spent}",small);
        GUILayout.Space(8);
        GUILayout.Label(p.plan,text);
        GUILayout.Label($"Island expansions   {p.expansions}    /    100 gold each",text);
        if(p.expansions>0){
            GUILayout.Label($"Island diameter: {26+p.expansions*6}m (base 26m + {p.expansions*6}m)",small);
            if(GUILayout.Button("View island overview   /   M"))OpenAtlas();
        }
        GUILayout.Space(12);
        GUILayout.Label("Wish shop",title);
        GUILayout.Label("I choose what to buy from my board and save up for it.",small);
        foreach(var item in p.catalog ?? Array.Empty<Product>()){
            GUILayout.BeginHorizontal();
            GUILayout.Label(item.name,text,GUILayout.ExpandWidth(true));
            GUILayout.Label(item.price+" gold",small,GUILayout.Width(63));
            string state=p.Has(item.key)?"Owned":item.key!=p.goal?"In stock":
                p.coins>=item.price+(item.key=="expansion"?0:p.reserve)?"Ready":"Saving";
            if(item.key=="friend" && !p.Has("friend") && life.family?.bed==false)state="Needs bed";
            GUILayout.Label(state,small,GUILayout.Width(82));
            GUILayout.EndHorizontal();
        }
        GUILayout.Space(10);
        GUILayout.Label("A friend egg needs a furnished bedroom. I can extend the shore and build one with wood.",small);
        GUILayout.Label("Recent transactions",title);
        foreach(var line in p.ledger ?? Array.Empty<string>())GUILayout.Label(line,small);
    }
}
