using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

public partial class EverlingView
{
    [Serializable] public class Island {
        public int day,minute,growth,moisture,seeds,wood,food,harvests,completed;
        public string season,weather,last_change,title,medium;
        public bool bench,blanket,oven,farm,mill,windy;
        public int field_growth,harvest_rounds,wheat,flour,flights,jar,releases;
        public int berries,berry_picks,voyages,bridges,snowballs,snowmen,fish,loaves,swims,swings,stargazed;
        public long charted,greeted;
        public string[] markers;
        public string sewing;
        public string[] sewn;
    }

    Light sun;
    Transform bench,beach;
    Renderer lawn;
    Material turf;
    readonly List<(Transform item,Vector3 scale,Vector3 pos)> crops=new();
    readonly List<(Transform item,Vector3 pos)> ripples=new();
    readonly List<(Transform tr,Vector3 pos)> pierParts=new();
    readonly List<Transform> drops=new();
    AudioSource music, breeze;
    int profile;
    float volume;
    long paintedTick=-1;
    string bootError="";
    string PlayerRoot => Directory.GetParent(Application.dataPath).FullName;
    string ServerPath => Path.Combine(PlayerRoot,"Server","Server.exe");
    string DataRoot => Path.Combine(Application.isEditor || File.Exists(ServerPath) ? PlayerRoot : Directory.GetParent(PlayerRoot).FullName,
        Port==8766 ? "Data/Smoke" : "Data");

    async Task StartPortable(bool manual=false)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        await Task.CompletedTask;
#else
        if(Remote || (Application.isEditor && !manual)) return;
        bootError="";
        try {
            using var check = await local.GetAsync(Api.Replace("/v1/","/health"),stop.Token);
            if(!check.IsSuccessStatusCode) bootError="Check the service on port "+Port;
            return;
        } catch(HttpRequestException) {} catch(OperationCanceledException) {return;}
        if(stop.IsCancellationRequested) return;
        try {
            bool packaged=File.Exists(ServerPath);
            string root=Application.isEditor || packaged ? PlayerRoot : Directory.GetParent(PlayerRoot).FullName;
            if(!packaged && !File.Exists(Path.Combine(root,"Backend","server.py"))) {
                bootError="Cannot locate the Everling server.";
                return;
            }
            string python=Path.Combine(root,".venv","Scripts","python.exe");
            using var process=Process.Start(new ProcessStartInfo {
                FileName=packaged ? ServerPath : File.Exists(python) ? python : "python.exe",
                WorkingDirectory=root, CreateNoWindow=true, UseShellExecute=false,
                Arguments=(packaged ? "" : "-m Backend.server ")+"--editor --wait-for-view"+(Port==8766?" --smoke":"")
            });
            await Task.Delay(2800);
            if(process.HasExited && !online) bootError="See Data/editor-server.log";
        } catch(Exception e) {bootError=e.Message;}
#endif
    }

    void PrepareIsland()
    {
        sun=GameObject.Find("Afternoon")?.GetComponent<Light>();
        var haven=GameObject.Find("Haven");
        if(haven){
            BindWorld(haven.transform);
            Material timber=null, rain=null;
            foreach(var renderer in haven.GetComponentsInChildren<MeshRenderer>()){
                var tr=renderer.transform;
                var id=renderer.sharedMaterial.name;
                var pos=tr.position;
                if(id=="72C9D2" && tr.localScale.x>=100){ocean=tr;tr.localScale=new Vector3(950,tr.localScale.y,950);}
                if(id=="EAD19B" && tr.localScale.x>=27f) beach=tr;
                if((id=="BA7E50" || id=="CC905E" || id=="815648") && pos.z<=-12f && Mathf.Abs(pos.x)<=1.2f)
                    pierParts.Add((tr,pos));
                if(id=="C88855") timber=renderer.sharedMaterial;
                if(id=="96DED9" || id=="B7E8DD"){
                    ripples.Add((tr,pos));
                    rain=renderer.sharedMaterial;
                }
                if(Mathf.Abs(pos.x+4.35f)<.65f && Mathf.Abs(pos.z+1.25f)<1 &&
                    (id=="EF774A" || id=="FFAE48" || id=="40896D"))
                    crops.Add((tr,tr.localScale,pos));
            }
            bench=new GameObject("Handmade bench").transform;
            bench.SetParent(haven.transform);
            bench.position=new Vector3(-1.54f,0,2.18f);
            void Plank(Vector3 position,Vector3 size){
                var plank=GameObject.CreatePrimitive(PrimitiveType.Cube);
                plank.transform.SetParent(bench,false);
                plank.transform.localPosition=position;
                plank.transform.localScale=size;
                plank.GetComponent<Renderer>().sharedMaterial=timber;
            }
            foreach(int side in new[]{-1,1}){
                Plank(new Vector3(side*.42f,.21f,0),new Vector3(.1f,.42f,.45f));
                Plank(new Vector3(side*.42f,.56f,.18f),new Vector3(.09f,.64f,.08f));
            }
            Plank(new Vector3(0,.44f,0),new Vector3(1.18f,.09f,.52f));
            Plank(new Vector3(0,.79f,.18f),new Vector3(1.15f,.19f,.08f));
            bench.gameObject.SetActive(false);
            for(int i=0;i<125;i++){
                var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(obj.GetComponent<Collider>());
                obj.transform.SetParent(haven.transform,false);
                obj.transform.localScale=new Vector3(.013f,.19f,.013f);
                obj.transform.localRotation=Quaternion.Euler(0,0,-12);
                obj.GetComponent<Renderer>().sharedMaterial=rain;
                obj.SetActive(false);
                drops.Add(obj.transform);
            }
        }
        foreach(var root in gameObject.scene.GetRootGameObjects()){
            var r=root.GetComponent<MeshRenderer>();
            if(rig.expandedWorld && r && r.sharedMaterial && r.sharedMaterial.name=="95705B")
                root.transform.position=Vector3.down*1.08f;
            if(r && r.sharedMaterial && r.sharedMaterial.name=="91BF77"){
                lawn=r; turf=r.material;
            }
        }
        if(!lens.TryGetComponent<AudioListener>(out _)) lens.gameObject.AddComponent<AudioListener>();
        music=gameObject.AddComponent<AudioSource>();
        breeze=gameObject.AddComponent<AudioSource>();
        var random=new System.Random(403);
        float[] wind=new float[22050*9];
        float sample=0;
        for(int i=0;i<wind.Length;i++){
            sample=.965f*sample+.035f*((float)random.NextDouble()*2-1);
            wind[i]=sample*(.53f+.25f*Mathf.Sin(i*.000098f))*Mathf.Clamp01(Mathf.Min(i,wind.Length-i)/600f);
        }
        breeze.clip=AudioClip.Create("Shore wind",wind.Length,1,22050,false);
        breeze.clip.SetData(wind,0);
        breeze.loop=true;
        volume=PlayerPrefs.GetFloat("EverlingVolume",.45f);
        music.volume=volume;
        breeze.volume=volume*.23f;
        StartSoundtrack();
        SetProfile(PlayerPrefs.GetInt("EverlingProfile",1));
    }

    void SetProfile(int index){
        profile=Mathf.Clamp(index,0,2);
        PlayerPrefs.SetInt("EverlingProfile",profile);
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=new[]{30,60,120}[profile];
        if(sun) sun.shadows=profile==0?LightShadows.None:profile==1?LightShadows.Hard:LightShadows.Soft;
    }

    void IslandFrame(float time)
    {
        Island w=life.island;
        if(w==null) return;
        if(life.seq!=paintedTick){
            paintedTick=life.seq;
            float elevation=Mathf.Cos((w.minute-720)*Mathf.PI/720);
            float day=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.27f,.44f,elevation));
            if(sun){
                sun.color=Color.Lerp(new Color(.52f,.65f,1f),
                    Color.Lerp(new Color(1,.67f,.46f),new Color(1,.96f,.9f),Mathf.Clamp01(elevation*2)),day);
                sun.intensity=Mathf.Lerp(.44f,w.weather=="Clear"?1.32f:.93f,day);
                sun.transform.rotation=Quaternion.Euler(24+37*Mathf.Abs(elevation),w.minute*.25f-210,0);
            }
            RenderSettings.ambientLight=Color.Lerp(new Color(.32f,.37f,.57f),new Color(.68f,.71f,.8f),day);
            RenderSettings.fog=w.weather=="Mist" && !rig.cutaway;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=24;
            RenderSettings.fogEndDistance=55;
            RenderSettings.fogColor=Color.Lerp(new Color(.18f,.23f,.34f),new Color(.78f,.86f,.89f),day);
            if(turf) turf.color=w.season=="Winter"?new Color(.75f,.86f,.82f):
                w.season=="Autumn"?new Color(.83f,.67f,.33f):
                w.season=="Summer"?new Color(.45f,.71f,.35f):new Color(.57f,.75f,.47f);
            if(bench) bench.gameObject.SetActive(w.bench);
            float growth=w.growth/100f;
            foreach(var c in crops){
                c.item.gameObject.SetActive(w.growth>0);
                c.item.localScale=c.scale*(.16f+.84f*growth);
                c.item.position=c.pos+Vector3.down*((c.pos.y-.18f)*(1-growth)*.84f);
            }
            for(int i=0;i<drops.Count;i++)
                drops[i].gameObject.SetActive((w.weather=="Rain" || w.weather=="Snow") && (profile>0 || i<42));
        }
        if(w.weather=="Rain" || w.weather=="Snow"){
            bool snow=w.weather=="Snow";
            for(int i=0;i<drops.Count;i++){
                drops[i].localScale=snow?Vector3.one*.068f:new Vector3(.013f,.19f,.013f);
                float y=Mathf.Repeat(i*1.13f-time*(snow?1.6f:6),6);
                drops[i].position=rig.center+new Vector3(Mathf.Repeat(i*7.366f,26)-13+y*.2f,y,Mathf.Repeat(i*5.243f,26)-13);
            }
        }
        foreach(var r in ripples) r.item.position=r.pos+Vector3.right*.19f*Mathf.Sin(time*1.2f+r.pos.z);
    }
}
