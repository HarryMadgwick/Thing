using System;
using System.IO;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public partial class EverlingView : MonoBehaviour
{
    [Serializable] public class Life {
        public string identity, name, action, destination;
        public string[] route;
        public Mind mind;
        public Island island;
        public Home home;
        public Household family;
        public Purse purse;
        public long seq;
        public float x,z;
        public int remaining,section,trail;
    }
    [Serializable] class Packet { public int version; public Life state; }
    public Transform body, egg, eyes;
    public Camera lens;
    readonly CancellationTokenSource stop = new CancellationTokenSource();
    string incoming;
    volatile bool online;
    Life life;
    float stride;

    MeadowCamera rig;
    float arrival, turn;
    Vector3 origin, goal;
    bool walking;
    Transform[] feet;
    Vector3[] soles;

    void Start()
    {
        rig = lens.gameObject.AddComponent<MeadowCamera>();
        rig.subject = body;
        rig.eyes = eyes;
        feet = Array.FindAll(body.GetComponentsInChildren<Transform>(true),
            part => part.parent == body && part.localPosition.y < .25f);
        soles = Array.ConvertAll(feet, part => part.localPosition);
        PrepareIsland();
        InitWebClient();
        if(Remote){
#if !UNITY_WEBGL || UNITY_EDITOR
            local.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",pairedKey);
#endif
            _=PollRemote();
        }else{
            _ = StartPortable();
            _ = Listen(stop.Token);
        }
    }
    void OnDestroy() {
        DropTheme();
        stop.Cancel(); local.Dispose();
        if(picture) Destroy(picture);
        if(turf) Destroy(turf);
        ReleaseCoasts();
        ReleaseWorld();
        if(chime && chime.clip)Destroy(chime.clip);
        if(music && music.clip) Destroy(music.clip);
        if(breeze && breeze.clip) Destroy(breeze.clip);
    }

    async Task Listen(CancellationToken token)
    {
        int port = Port;
        var endpoint = new Uri($"ws://127.0.0.1:{port}/v1/live");
        var bytes = new byte[131072];
        while (!token.IsCancellationRequested) {
            try {
                using var socket = new ClientWebSocket();
                await socket.ConnectAsync(endpoint, token);
                while (socket.State == WebSocketState.Open) {
                    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
                    timeout.CancelAfter(6000);
                    int size = 0;
                    WebSocketReceiveResult part;
                    do {
                        part = await socket.ReceiveAsync(new ArraySegment<byte>(bytes,size,bytes.Length-size), timeout.Token);
                        if (part.MessageType != WebSocketMessageType.Text) throw new IOException();
                        size += part.Count;
                        if (size == bytes.Length) throw new IOException();
                    } while (!part.EndOfMessage);
                    incoming = System.Text.Encoding.UTF8.GetString(bytes,0,size);
                    online = true;
                }
            } catch (Exception e) when (e is OperationCanceledException || e is WebSocketException || e is IOException) {}
            online = false;
            if (!token.IsCancellationRequested) await Task.Delay(1500);
        }
    }

    void Update()
    {
        MixIsland();
        ChatKeys();
        string raw = Interlocked.Exchange(ref incoming,null);
        if (raw != null) {
            var packet = JsonUtility.FromJson<Packet>(raw);
            if (packet.version == 1 && packet.state != null) {
                Life next = packet.state;
                Vector3 travelPosition = Vector3.Lerp(origin,goal,Mathf.Clamp01(Time.time-arrival));
                ShowSection(next);
                goal = Center(next.section)+new Vector3(next.x,0,next.z);
                bool reconcile = life == null || next.section!=life.section && next.trail==0 || next.identity != life.identity ||
                                 Math.Abs(next.seq-life.seq)>2;
                origin = reconcile ? goal : travelPosition;
                arrival = Time.time;
                life = next;
            }
        }
        if (life == null) return;
        float t = Time.time;
        StreamRows(life);
        IslandFrame(t);
        float progress = Mathf.Clamp01(t-arrival);
        Vector3 delta = goal-origin;
        walking = delta.sqrMagnitude > .0001f && progress < 1;
        body.position = Vector3.Lerp(origin,goal,progress);
        if (walking) {
            turn = Mathf.Atan2(-delta.x,-delta.z)*Mathf.Rad2Deg;
            stride += Time.deltaTime*(delta.magnitude>.8f?14:9);
        } else turn = Face(t);
        float heading = Mathf.MoveTowardsAngle(body.eulerAngles.y,turn,Time.deltaTime*280);
        bool asleep = !walking && life.action == "sleep" && life.route.Length==0;
        bool eating = !walking && (life.action == "eat" || life.action == "drink" || life.action == "plant" || life.action == "harvest" || life.action == "water");
        bool playing = !walking && (life.action == "play" || life.action=="together") && life.route.Length==0;
        bool hatching = life.action == "hatch";
        float hatch = hatching ? Mathf.Clamp01((life.remaining-progress)/.85f) : 0;
        egg.gameObject.SetActive(hatching);
        body.gameObject.SetActive(hatch < 1);
        egg.localRotation = Quaternion.Euler(0,0,Mathf.Sin(t*9)*(9-life.remaining)*2);
        egg.localScale = new Vector3(1,1.45f,1)*hatch;
        egg.localPosition = Vector3.up*(.7f+.8f*Mathf.Sin(hatch*Mathf.PI));
        float sway = walking ? Mathf.Sin(stride)*6 : 0;
        body.rotation = Quaternion.Euler(eating ? -14+10*Mathf.Cos(t*4) : 0,heading,sway);
        float bounce = walking ? .07f*Mathf.Abs(Mathf.Sin(stride)) : .026f*Mathf.Sin(t*3);
        if (playing) body.position += Vector3.up*.32f*Mathf.Abs(Mathf.Sin(t*4));
        body.localScale = new Vector3(1,(asleep ? .65f : 1)+bounce,1)*(1-hatch);
        eyes.localScale = new Vector3(1,asleep || t%4 < .14f ? .09f : 1,1);
        AnimateWorld(t,progress,asleep,hatching);
        OutdoorFrame(t,progress);
        for (int i=0;i<feet.Length;i++) {
            float phase = stride + i*Mathf.PI;
            feet[i].localPosition = soles[i] + (walking ?
                new Vector3(0,.14f*Mathf.Max(0,Mathf.Sin(phase)),.16f*Mathf.Cos(phase)) : Vector3.zero);
        }
    }

    void OnGUI()
    {
        if (!rig || rig.hidden || streamMode) return;
        if(!amber)MakeTheme();
        var original=GUI.skin;
        GUI.skin=amber;
        try { DrawOverlay(); }
        finally { GUI.skin=original; }
    }

    void DrawOverlay(){
        var style = new GUIStyle(GUI.skin.label) {fontSize=16, alignment=TextAnchor.MiddleLeft};
        var hint = new GUIStyle(style) { fontSize=13 };
        float width=Mathf.Min(395,Screen.width-184);
        Wood(new Rect(16,14,width,73));
        string status = "Connecting to Everling...";
        if (online && life != null) {
            string activity = life.route?.Length > 0 ? "walking to " + life.destination : life.action;
            status = life.action == "hatch" ? "Something is stirring..." : life.name+"    /    "+activity;
        }
        if(Remote) status="Remote / "+status;
        GUI.Label(new Rect(34,23,310,26),status,style);
        hint.normal.textColor=shineColor;
        GUI.Label(new Rect(34,48,width-28,24),rig.mode+"   V eyes   Tab view   C home   H hide   " +
            (rig.mode == MeadowCamera.Mode.Free ? "WASD move" : rig.mode==MeadowCamera.Mode.Eyes ? "RMB look" : "RMB orbit"),hint);
        GUI.color = Color.white;
        if(life?.island!=null) {
            var w=life.island;
            GUI.Box(new Rect(18,87,width-4,33),$"Day {w.day}    {w.minute/60:00}:{w.minute%60:00}    {w.season}    {w.weather}");
        }
        if(bootError.Length>0 && !online) GUI.Label(new Rect(18,170,475,50),bootError);
        DrawWebAuth();
        DrawExplorer();
        if(rig.mode==MeadowCamera.Mode.Atlas && !expanded)return;
        Thoughts();
        RequestBoard();
        DrawPurse();
        DrawConversation();
    }
}
