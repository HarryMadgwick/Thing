using UnityEngine;

public partial class EverlingView
{
    Transform farmBeds, sprouts, produce, grainMill, sails, patchwork, cord, jarGlass, lid;
    readonly Transform[] lightsInJar=new Transform[5];

    void PrepareCountry(Transform island){
        farmBeds=Bundle(island,"Lagoon farm",new(6,.07f,-4.05f));
        sprouts=Bundle(farmBeds,"Shoots",Vector3.zero);
        produce=Bundle(sprouts,"Harvest",Vector3.zero);
        string[] colors={"F4C464","E54D35","E88121","FFD94F","FFE695","9CCD52"};
        for(int i=0;i<6;i++){
            Vector3 p=new((i%3-1)*.85f,0,(i/3-.5f)*1.09f);
            Part(farmBeds,"BF8654",p,new(.8f,.17f,1.02f));
            Part(farmBeds,"694334",p+Vector3.up*.09f,new(.71f,.04f,.93f));
            for(int j=0;j<4;j++){
                Vector3 basePoint=p+new Vector3(j%2==0?-.16f:.16f,.1f,j<2?-.23f:.23f);
                float h=i==2?.13f:i==3?.75f:i==4?.62f:.4f;
                Part(sprouts,i==0?"B4B957":"518848",basePoint+Vector3.up*h*.5f,new(.04f,h,.04f));
                Part(sprouts,"82B747",basePoint+Vector3.up*h*.39f,new(.32f,.09f,.16f),Ball).localRotation=Quaternion.Euler(0,0,j%2==0?25:-25);
                var top=basePoint+Vector3.up*h;
                var size=i==2?new Vector3(.3f,.25f,.29f):i==3?new Vector3(.29f,.29f,.12f):
                    i==1?Vector3.one*.19f:new Vector3(i==0?.08f:.12f,.27f,.1f);
                Part(produce,colors[i],top,size,Ball);
                if(i==3)Part(produce,"713921",top+Vector3.back*.053f,new(.16f,.16f,.06f),Ball);
            }
        }
        grainMill=Bundle(island,"Trail grain mill",new(-8,0,-2.95f));
        Part(grainMill,"E3B982",new(0,.67f,0),new(.91f,.67f,.91f),Disc);
        Part(grainMill,"AE4931",new(0,1.37f,0),new(1.16f,.63f,1.16f),Ball);
        sails=Bundle(grainMill,"Sails",new(0,1.06f,-.61f));
        Part(sails,"865039",Vector3.zero,Vector3.one*.22f,Ball);
        for(int i=0;i<4;i++){
            var vane=Bundle(sails,"Vane",Vector3.zero);
            vane.localRotation=Quaternion.Euler(0,0,i*90);
            Part(vane,"75432C",new(0,.43f,0),new(.04f,.85f,.04f));
            Part(vane,"FFE6AD",new(.095f,.55f,0),new(.18f,.57f,.035f));
        }
        patchwork=Bundle(island,"Patchwork kite",Vector3.zero);
        for(int i=0;i<4;i++)
            Part(patchwork,i%3==0?"FF7355":"FFE081",new(i%2==0?-.27f:.27f,i<2?-.27f:.27f,0),new(.54f,.54f,.04f));
        for(int i=0;i<7;i++)
            Part(patchwork,i%2==0?"38BEBA":"F2634A",new(-.61f-i*.13f,-.61f-i*.13f,.11f*Mathf.Sin(i)),new(.22f,.09f,.08f));
        cord=Part(island,"F8EAC4",Vector3.zero,Vector3.one);
        jarGlass=Bundle(island,"Firefly lantern",Vector3.zero);
        for(int i=0;i<4;i++)
            Part(jarGlass,"AADAE3",new(i%2==0?-.13f:.13f,0,i<2?-.1f:.1f),new(.018f,.36f,.018f));
        Part(jarGlass,"96C6D2",new(0,-.19f,0),new(.36f,.021f,.36f),Disc);
        lid=Part(jarGlass,"AF6943",new(0,.19f,0),new(.36f,.032f,.36f),Disc);
        for(int i=0;i<5;i++){
            lightsInJar[i]=Part(island,"FFF276",Vector3.zero,Vector3.one*.06f,Ball);
            var glow=lightsInJar[i].GetComponent<Renderer>().sharedMaterial;
            glow.EnableKeyword("_EMISSION");
            glow.SetColor("_EmissionColor",new Color(2,2,.32f));
        }
        foreach(var prop in new[]{farmBeds,grainMill,patchwork,cord,jarGlass})prop.gameObject.SetActive(false);
        foreach(var light in lightsInJar)light.gameObject.SetActive(false);
    }

    void CountryFrame(float t,float progress,bool here){
        var w=life.island;
        farmBeds.gameObject.SetActive(w.farm);
        sprouts.gameObject.SetActive(w.field_growth>0);
        sprouts.localScale=new(1,.2f+.008f*w.field_growth,1);
        produce.gameObject.SetActive(w.field_growth>=75);
        grainMill.gameObject.SetActive(w.mill);
        sails.Rotate(0,0,Time.deltaTime*(here && life.action=="mill"?145:w.windy?36:0));
        var grip=body.TransformPoint(new(.48f,.63f,-.43f));
        bool flying=here && life.action=="fly_kite";
        patchwork.gameObject.SetActive(flying);
        cord.gameObject.SetActive(flying);
        if(flying){
            float lift=Mathf.Clamp01(Mathf.Min(21-life.remaining+progress,life.remaining-progress)/3);
            patchwork.position=grip+new Vector3(1.1f+lift*(2+Mathf.Sin(t)),.65f+lift*(3.6f+.44f*Mathf.Cos(2*t)),lift*1.4f);
            patchwork.rotation=Quaternion.Euler(-18,14,45+Mathf.Sin(t*3)*12);
            var offset=patchwork.position-grip;
            cord.position=grip+offset*.5f;
            cord.up=offset;
            cord.localScale=new(.015f,offset.magnitude,.015f);
        }
        bool catching=here && life.action=="catch_flies",opening=here && life.action=="release";
        bool carryingJar=catching || w.jar>0;
        jarGlass.gameObject.SetActive(carryingJar);
        jarGlass.position=grip;
        lid.gameObject.SetActive(!opening && !catching);
        for(int i=0;i<5;i++){
            var bug=lightsInJar[i];
            bug.gameObject.SetActive(carryingJar);
            if(!carryingJar)continue;
            float flight=opening?Mathf.Clamp01((8-life.remaining+progress-i*.65f)/5):
                catching?Mathf.Clamp01((life.remaining-progress-i*.8f)/4):0;
            float a=t*2+i*2.51f;
            bug.position=grip+new Vector3(Mathf.Cos(a)*(.08f+flight*1.7f),
                .1f*Mathf.Sin(a*1.8f)+flight*(opening?2.4f:1),Mathf.Sin(a)*(.07f+flight));
            bug.localScale=Vector3.one*(.054f+.022f*Mathf.Cos(4*a)+flight*.05f);
        }
    }
}
