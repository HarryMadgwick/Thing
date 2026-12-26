using System;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using UnityEngine;

public partial class EverlingView
{
    [Serializable] class Work {
        public string title,theme,kind,text,description,style;
        public int tempo;
        public long seq;
    }
    [Serializable] class Collection { public Work[] items; }
    [Serializable] class Reading { public string label; public float value; }
    [Serializable] class Dashboard {
        public Reading[] needs,scores,traits,learned;
        public float familiarity,trust,affection;
        public string selected,goal;
        public long seq;
    }
    [Serializable] class CopyResult { public string filename; }
    [Serializable] class StreamStatus { public bool configured, enabled, running; public string error; }
    [Serializable] class StreamCmd { public string action, key; }

    int tab, page;
    Work[] works=Array.Empty<Work>();
    Work selected;
    Dashboard stats;
    StreamStatus streamStatus;
    Texture2D picture;
    Vector2 panelScroll;
    bool loading, confirmStop;
    string message="", youtubeKey="";
    readonly string[] tabs={"Chat","Island","Gallery","Monitor","Settings","Shop"};
    readonly string[] modes={"Eco 30","Balanced 60","High 120"};

    async Task LoadPanel(string action,Work work=null)
    {
        if(loading) return;
        loading=true;
        message="Loading...";
        try {
            string path=action;
            if(action=="older") path="gallery?before="+works[works.Length-1].seq;
            if(action=="backup"){
                var response=await ApiPost(Api+"backup","{}");
                if(response.status==429){message="Please wait 15 seconds between backups.";return;}
                if(!response.ok)throw new Exception("Backup failed");
                message="Saved in Data/backups  "+JsonUtility.FromJson<CopyResult>(response.text).filename;
                return;
            }
            if(work!=null) path="gallery/"+work.seq+"/"+action;
            var result=await ApiGet(Api+path);
            if(!result.ok)throw new Exception("Request failed");
            var bytes=result.bytes;
            if(stop.IsCancellationRequested) return;
            message="";
            switch(action) {
                case "dashboard":
                    stats=JsonUtility.FromJson<Dashboard>(Encoding.UTF8.GetString(bytes)); break;
                case "livestream":
                    streamStatus=JsonUtility.FromJson<StreamStatus>(Encoding.UTF8.GetString(bytes)); break;
                case "gallery": case "older":
                    var list=JsonUtility.FromJson<Collection>(Encoding.UTF8.GetString(bytes)).items;
                    if(action=="older" && list.Length==0){message="Beginning of the collection.";break;}
                    works=list;
                    page=action=="older"?page+1:0;
                    selected=null; panelScroll=Vector2.zero;
                    break;
                case "png":
                    if(picture) Destroy(picture);
                    picture=new Texture2D(2,2);
                    if(!picture.LoadImage(bytes)) throw new IOException("Picture could not be decoded.");
                    break;
                case "wav":
                    if(bytes.Length<46 || Encoding.ASCII.GetString(bytes,0,4)!="RIFF") throw new IOException("Invalid audio.");
                    var audio=new float[(bytes.Length-44)/2];
                    for(int i=0;i<audio.Length;i++) audio[i]=BitConverter.ToInt16(bytes,44+2*i)/32768f;
                    music.Stop();
                    if(music.clip) Destroy(music.clip);
                    music.clip=AudioClip.Create(work.title,audio.Length,1,22050,false);
                    music.clip.SetData(audio,0); PlayForeground(music);
                    break;
                case "mid": case "export":
                    string folder=Path.Combine(Application.persistentDataPath,"Exports");
                    Directory.CreateDirectory(folder);
                    string name=action=="mid" ? "Music-"+work.seq+".mid" :
                        "Everling-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".zip";
                    using(var file=File.Open(Path.Combine(folder,name),FileMode.CreateNew,FileAccess.Write))
                        file.Write(bytes,0,bytes.Length);
                    message="Saved "+name;
                    break;
            }
        } catch(OperationCanceledException){message="Request cancelled.";}
          catch(Exception e){message=e.Message;}
        finally {loading=false;}
    }

    void ChangeTab(int next)
    {
        tab=next; panelScroll=Vector2.zero; selected=null;
        message=""; gifting=false; settings=false; confirmStop=false; GUI.FocusControl(null);
        if(tab==2) _=LoadPanel("gallery");
        if(tab==3) _=LoadPanel("dashboard");
        if(tab==4) _=LoadPanel("livestream");
        if(tab==0){ focusDraft=true; _=Request("mind"); }
    }

    void DrawIslandPanel(GUIStyle text, GUIStyle small)
    {
        var w=life?.island;
        if(w==null && tab!=4){GUILayout.Label("Waiting for island data. Restart an older backend from the Everling menu.",text);return;}
        GUI.enabled=!loading;
        panelScroll=GUILayout.BeginScrollView(panelScroll,GUILayout.ExpandHeight(true));
        if(tab==1){
            GUILayout.Label($"{w.season}   /   Day {w.day}   /   {w.weather}",text);
            GUILayout.Space(12);
            if(life.family is Household f && f.planned){
                GUILayout.Label("Cottage extensions",text);
                if(f.rooms>0 && GUILayout.Button("View cottage and new rooms")){
                    rig.showRooms=true;
                    rig.mode=MeadowCamera.Mode.Cottage;
                    rig.reading=expanded=false;
                }
                GUILayout.Label($"New shoreline plots   {f.land}     Rooms   {f.rooms}     Bed   {(f.bed?"Ready":"Planned")}",small);
                if(!string.IsNullOrEmpty(f.name)){
                    GUILayout.Label($"{f.name}   /   {f.activity}     Games together   {f.bond}",text);
                    Meter("Energy",f.energy);
                    Meter("Hunger",f.hunger);
                }else if(f.hatch_at>0)GUILayout.Label($"Hatching in {f.hatch_at-life.seq} seconds",small);
                else if(life.purse.Has("friend"))GUILayout.Label("Taking the egg home",small);
                GUILayout.Space(8);
            }
            DrawChart(text,small);
            GUILayout.Label("Farm and bakery",text);
            GUILayout.Label(w.farm?"Wheat, tomatoes, pumpkins, sunflowers, sweetcorn and peas":"No beds by the lagoon yet",small);
            if(w.farm)Meter("Field growth",w.field_growth);
            GUILayout.Label($"Harvests {w.harvest_rounds}   /   Wheat {w.wheat}   /   Flour {w.flour}   /   Loaves baked {w.loaves}",small);
            GUILayout.Label($"Mill {(w.mill?"built":"planned")}   /   Oven {(w.oven?"built":"planned")}",small);
            GUILayout.Label($"{(w.windy?"Breezy":"Still")}   /   Kite flights {w.flights}   /   Fireflies {w.jar}   /   Releases {w.releases}",small);
            GUILayout.Label("Vegetable garden",text);
            GUILayout.Label(w.growth==0?"Empty bed":w.growth==100?"Ready to harvest":"Carrots growing",small);
            Meter("Growth",w.growth);
            Meter("Moisture",100f*w.moisture/180);
            GUILayout.Space(12);
            if(life.purse?.Has("fruit")==true){
                GUILayout.Label($"Strawberries   {w.berries}%     Harvests   {w.berry_picks}",small);
                Meter("Berries",w.berries);
            }
            if(life.purse?.Has("boat")==true)GUILayout.Label($"Sailing trips   {w.voyages}",small);
            GUILayout.Label("Needlework",text);
            GUILayout.Label(string.IsNullOrEmpty(w.sewing)?"Try asking me to sew a patchwork bag.":"Stitching a "+w.sewing,small);
            if(w.sewn?.Length>0)GUILayout.Label("Made so far   "+string.Join(", ",w.sewn),small);
            GUILayout.Label("Pantry & tools",text);
            GUILayout.Label($"{w.seeds} seeds     {w.food} carrots     {w.wood} branches",text);
            GUILayout.Label($"{w.harvests} harvests    /    "+(w.bench?"Bench built":"Bench needs three branches"),small);
            GUILayout.Space(14);
            GUILayout.Label(w.last_change,text);
            if(life.home!=null){
                var h=life.home;
                GUILayout.Space(10);
                GUILayout.Label("Long-term project",small);
                GUILayout.Label(h.project,text);
                GUILayout.Label(h.intention,small);
                GUILayout.Label("Favourite place    "+h.preferred,small);
                GUILayout.Label("Flowerpot    "+h.pot+"     Lantern    "+h.lantern,small);
                if(!string.IsNullOrEmpty(h.moving_to)) GUILayout.Label("Taking the "+h.item+" to "+h.moving_to,small);
                if(h.structures!=null) GUILayout.Label("Built    "+string.Join(", ",h.structures),small);
                GUILayout.Space(10);
                var shop=h.workshop;
                if(shop?.furniture!=null)foreach(var p in shop.furniture)GUILayout.Label(p.kind+" near the "+p.near,small);
                GUILayout.Label("Island diary",text);
                if(h.changes!=null) for(int i=h.changes.Length-1;i>=0;i--) GUILayout.Label(h.changes[i],small);
            }
            GUILayout.Space(14);
            GUILayout.Label($"Creative works    {w.completed}",text);
            if(w.completed>0) GUILayout.Label(w.medium+"    "+w.title,small);
        } else if(tab==2){
            if(selected==null){
                GUILayout.BeginHorizontal();
                if(GUILayout.Button(page==0?"Refresh":"Newest")) _=LoadPanel("gallery");
                if(works.Length==20 && GUILayout.Button("Older")) _=LoadPanel("older");
                GUILayout.EndHorizontal();
                if(works.Length==0 && !loading) GUILayout.Label("No works yet. The first project usually takes a few minutes.",text);
                foreach(var item in works){
                    if(GUILayout.Button(item.kind+"   /   "+item.title,GUILayout.Height(32))){
                        selected=item; panelScroll=Vector2.zero;
                        if(item.kind=="Painting") _=LoadPanel("png",item);
                    }
                }
            } else {
                var item=selected;
                if(GUILayout.Button("Back to collection")) {selected=null;panelScroll=Vector2.zero;}
                GUILayout.Label(item.title,text);
                GUILayout.Label(item.theme,small);
                GUILayout.Label(item.description,small);
                GUILayout.Space(12);
                if(item.kind=="Painting"){
                    if(picture && !loading) GUILayout.Label(picture,GUILayout.Width(Mathf.Min(320,Screen.width-80)),GUILayout.Height(213));
                    GUILayout.Label(item.style,small);
                } else if(item.kind=="Music"){
                    GUILayout.Label(item.tempo+" BPM",small);
                    if(GUILayout.Button(music.isPlaying?"Stop":"Listen",GUILayout.Height(32))){
                        if(music.isPlaying){ music.Stop(); MixIsland(); } else _=LoadPanel("wav",item);
                    }
                    if(GUILayout.Button("Save MIDI")) _=LoadPanel("mid",item);
                } else GUILayout.Label(item.text,text);
            }
        } else if(tab==3){
            if(GUILayout.Button("Refresh readings")) _=LoadPanel("dashboard");
            if(stats!=null){
                GUILayout.Label($"Tick {stats.seq}    /    {stats.selected}",text);
                GUILayout.Label(stats.goal,small);
                foreach(var n in stats.needs) Meter(n.label,n.value);
                void ListValues(string section,Reading[] readings) {
                    GUILayout.Space(10);GUILayout.Label(section,text);
                    foreach(var v in readings) GUILayout.Label($"{v.label}    {v.value:F2}",small);
                }
                ListValues("Current action scores",stats.scores);
                ListValues("Learned preferences",stats.learned);
                ListValues("Traits",stats.traits);
                GUILayout.Label($"Familiarity {stats.familiarity:P0}   Trust {stats.trust:P0}   Affection {stats.affection:P0}",small);
            }
        } else if(tab==5){
            DrawShop(text,small);
        } else if(tab==4){
            ConnectionSettings(text,small);
            GUILayout.Label("Frame limit and shadows",text);
            int index=GUILayout.Toolbar(profile,modes);
            if(index!=profile) SetProfile(index);
            GUILayout.Space(12);
            AudioSettings(text,small);
            GUILayout.Space(12);
            DrawLivestreamSettings(text,small);
            GUILayout.Space(16);
            if(!Remote){
            GUILayout.Label("Local save",text);
            if(GUILayout.Button("Back up now",GUILayout.Height(29))) _=LoadPanel("backup");
            if(GUILayout.Button("Export creature archive",GUILayout.Height(29))) _=LoadPanel("export");
            if(GUILayout.Button("Open exports folder")){
                string path=Path.Combine(Application.persistentDataPath,"Exports");
                Directory.CreateDirectory(path);
                Application.OpenURL(new Uri(path).AbsoluteUri);
            }
            GUILayout.Label("Exports include your conversation history. Keep them private.",small);
            GUILayout.Space(10);
            if(!Application.isEditor){
                if(GUILayout.Button(confirmStop?"Confirm stop and close":"Stop backend and close")){
                    if(confirmStop){
                        if(Directory.Exists(DataRoot)){
                            File.WriteAllText(Path.Combine(DataRoot,"stop.request"),"");
                            Application.Quit();
                        } else message="Stop the server in its original folder.";
                    }
                    confirmStop=true;
                }
                GUILayout.Label("Closing the window normally leaves the creature running.",small);
            }
            }
        }
        GUILayout.EndScrollView();
        GUI.enabled=true;
        GUILayout.Label(message,small);
    }

    async Task SendStreamCmd(string action){
        loading=true;
        message="Updating livestream...";
        try{
            var payload=JsonUtility.ToJson(new StreamCmd{action=action,key=youtubeKey.Trim()});
            var res=await ApiPost(Api+"livestream",payload);
            if(res.ok){
                streamStatus=JsonUtility.FromJson<StreamStatus>(res.text);
                youtubeKey="";
                message=streamStatus.running?"24h livestream started.":action=="stop"?"Livestream stopped.":"Stream key saved.";
            }else{
                message=res.text;
            }
        }catch(Exception e){message=e.Message;}
        finally{loading=false;}
    }

    void DrawLivestreamSettings(GUIStyle text,GUIStyle small){
        GUILayout.Label("YouTube 24h Livestream",text);
        string statusText=streamStatus==null?"Checking server..."
            :streamStatus.running?"Live (streaming WebGL without UI)"
            :streamStatus.enabled?"Starting..."
            :streamStatus.configured?"Stopped (key saved on server)"
            :"Not configured";
        GUILayout.Label(statusText,small);
        if(streamStatus!=null && !string.IsNullOrEmpty(streamStatus.error))
            GUILayout.Label(streamStatus.error,small);
        GUILayout.Label("YouTube stream key (stored securely on server)",small);
        youtubeKey=GUILayout.PasswordField(youtubeKey,'*',64);
        GUILayout.BeginHorizontal();
        if(GUILayout.Button("Start 24h stream"))_=SendStreamCmd("start");
        if(GUILayout.Button("Stop stream"))_=SendStreamCmd("stop");
        GUILayout.EndHorizontal();
    }

    void Meter(string label,float value)
    {
        var rect=GUILayoutUtility.GetRect(110,21,GUILayout.ExpandWidth(true));
        GUI.Label(new Rect(rect.x,rect.y,130,21),label);
        float span=Mathf.Max(8,rect.width-173);
        GUI.Box(new Rect(rect.x+130,rect.y+1,span,19),GUIContent.none,inset);
        int count=Mathf.RoundToInt(Mathf.Clamp01(value/100)*8);
        for(int i=0;i<count;i++){
            float step=(span-12)/8;
            GUI.Box(new Rect(rect.x+136+i*step,rect.y+5,step-2,11),GUIContent.none,honey);
        }
        GUI.Label(new Rect(rect.xMax-36,rect.y,36,21),value.ToString("F0"));
    }
}
