using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class EverlingView
{
    [Serializable] public class Mind { public string mood, goal, reflection; public int ambitions_met; }
    [Serializable] class Turn { public string message, reply; }
    [Serializable] class Visitor { public string model; public Turn[] recent; public int visits; }
    [Serializable] class Profile { public Visitor visitor; }
    [Serializable] class Reply { public string reply, source; }
    [Serializable] class Chat { public string message; }
    [Serializable] class Model { public string model; }

    readonly HttpClient local = new HttpClient(new HttpClientHandler {UseProxy=false,AllowAutoRedirect=false}) {
        Timeout = TimeSpan.FromSeconds(130)
    };
    int Port => Array.IndexOf(Environment.GetCommandLineArgs(), "-everlingSmoke") >= 0 ? 8766 : 8765;
    string Api => endpointOverride ?? $"http://127.0.0.1:{Port}/v1/";
    bool expanded, busy, settings, focusDraft;
    string draft="", model="", transcript="", notice="";
    Vector2 scroll;
    int turns;

    [Serializable] class Gift { public string identity; public int amount,gift_count; }
    string giftAmount="10";
    bool gifting;

    async Task GiveGold(){
        if(Remote || busy || !online || life?.purse==null ||
           !int.TryParse(giftAmount,out int amount) || amount<1 || amount>999999)return;
        var gift=new Gift{identity=life.identity,amount=amount,gift_count=life.purse.gift_count};
        await Request("gift",gift);
    }

    void DrawGift(GUIStyle text,GUIStyle small){
        GUILayout.Label($"Purse    {life?.purse?.coins??0} gold",text);
        GUILayout.Label("One-time gift   /   Enter 1 to 999,999 gold",small);
        GUI.enabled=!busy && online && life?.purse!=null;
        GUILayout.BeginHorizontal();
        foreach(var preset in new[]{"10","50","100"}){
            if(GUILayout.Button(preset,GUILayout.Width(47))){giftAmount=preset;GUI.FocusControl(null);}
        }
        GUI.SetNextControlName("GoldAmount");
        giftAmount=GUILayout.TextField(giftAmount,6,GUILayout.MinWidth(48),GUILayout.ExpandWidth(true));
        GUI.enabled=GUI.enabled && int.TryParse(giftAmount,out int amount) && amount>0;
        if(GUILayout.Button("Give",GUILayout.Width(65)))_=GiveGold();
        GUILayout.EndHorizontal();
        GUI.enabled=true;
    }

    async Task Request(string path, object payload=null)
    {
        if (busy) return;
        busy=true;
        notice=path=="chat" && model.Length>0 ? "Waiting for Ollama. The first reply can take longer." : "Connecting...";
        try {
            using var data = payload==null ? null : new StringContent(JsonUtility.ToJson(payload),Encoding.UTF8,"application/json");
            using var response = data==null ? await local.GetAsync(Api+path,stop.Token) :
                await local.PostAsync(Api+path,data,stop.Token);
            if (!response.IsSuccessStatusCode) {
                if(path=="gift"){
                    notice=(int)response.StatusCode==409?"Purse changed. Check the ledger before giving again.":"Gift declined. Check the amount and backend version.";
                    return;
                }
                notice = (int)response.StatusCode==404 ? "Choose Everling > Restart Backend to enable chat." :
                    "Request failed ("+(int)response.StatusCode+"). Check the input and try again.";
                return;
            }
            string raw = await response.Content.ReadAsStringAsync();
            if(path=="gift"){
                var receipt=JsonUtility.FromJson<Purse>(raw);
                var gift=(Gift)payload;
                notice=$"Gave {gift.amount} gold. Balance after gift: {receipt.coins}.";
                gifting=false;
                focusDraft=true;
            } else if(path=="mind"){
                Visitor v=JsonUtility.FromJson<Profile>(raw).visitor;
                turns=v.visits;
                model=v.model ?? "";
                var history=new StringBuilder();
                foreach(var item in v.recent ?? Array.Empty<Turn>())
                    history.AppendLine("You   "+item.message).AppendLine("   "+item.reply).AppendLine();
                transcript=history.ToString();
                notice=model.Length>0 ? model : "Offline conversation";
            } else if(path=="chat"){
                var answer=JsonUtility.FromJson<Reply>(raw);
                transcript+="You   "+draft+"\n   "+answer.reply+"\n\n";
                if(transcript.Length>12000) transcript=transcript.Substring(transcript.Length-10000);
                draft="";
                turns++;
                notice=answer.source=="Offline" && model.Length>0 ? "Offline reply. Check the local model." : answer.source;
            } else {
                model=JsonUtility.FromJson<Model>(raw).model;
                notice=model.Length>0 ? "Selected "+model : "Offline conversation";
                settings=false;
            }
            scroll.y=100000;
        } catch(Exception e) when (e is HttpRequestException || e is OperationCanceledException) {
            notice=path=="gift"?"Gift unconfirmed. Check the shop ledger before retrying.":"Can't reach the backend. Try Everling > Restart Backend.";
        } finally { busy=false; }
    }

    void SubmitDraft(){
        if(!expanded || tab!=0 || settings || gifting || busy || string.IsNullOrWhiteSpace(draft))return;
        focusDraft=true;
        _=Request("chat",new Chat{message=draft});
    }

    void ChatKeys(){
        var keys=Keyboard.current;
        if(keys!=null && (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame))
            SubmitDraft();
    }

    void DrawConversation()
    {
        float width=Mathf.Min(458,Screen.width-24);
        float height=Mathf.Min(500,Screen.height-68);
        float left=Screen.width-width-12;
        if(GUI.Button(new Rect(Screen.width-152,14,140,34),expanded ? "Close journal" : "Talk & journal")){
            expanded=!expanded;
            rig.reading=expanded;
            GUI.FocusControl(null);
            if(expanded){ ChangeTab(online?0:4); focusDraft=online; }
        }
        if(!expanded) return;
        Rect panel=new Rect(left,55,width,height);
        Wood(panel);
        var text=new GUIStyle(GUI.skin.label){wordWrap=true,richText=false,fontSize=14};
        var small=new GUIStyle(text){fontSize=12};
        GUILayout.BeginArea(new Rect(left+15,68,width-30,height-26));
        GUI.enabled=!loading && !busy;
        var tabStyle=new GUIStyle(GUI.skin.button){fontSize=width<418?10:12};
        tabStyle.padding=new RectOffset(3,3,5,5);
        int next=GUILayout.Toolbar(tab,tabs,tabStyle,GUILayout.Height(30));
        GUI.enabled=true;
        if(next!=tab) ChangeTab(next);
        GUILayout.Space(8);
        if(tab!=0){
            DrawIslandPanel(text,small);
            GUILayout.EndArea();
            return;
        }
        GUILayout.BeginHorizontal();
        GUILayout.Label((life?.name??"")+"   /   "+(life?.mind?.mood??"Connecting"),text);
        GUI.enabled=!busy;
        if(!Remote && !settings && GUILayout.Button(gifting?"Back":"Give gold",GUILayout.Width(91))){
            gifting=!gifting;
            focusDraft=!gifting;
            GUI.FocusControl(null);
        }
        if(!Remote && !gifting && GUILayout.Button(settings?"Back":"Model",GUILayout.Width(72))) settings=!settings;
        GUI.enabled=true;
        GUILayout.EndHorizontal();
        GUILayout.Space(6);
        if(settings){
            GUILayout.Label("Local Ollama model",text);
            GUILayout.Label("Enter an installed local model tag. Leave blank for offline replies. Recent messages and memories are sent to Ollama on this computer.",small);
            GUI.enabled=!busy;
            model=GUILayout.TextField(model,100,GUILayout.Height(27));
            if(GUILayout.Button("Save model",GUILayout.Height(29))) _=Request("model",new Model{model=model.Trim()});
            GUI.enabled=true;
            GUILayout.FlexibleSpace();
        } else {
            scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));
            if(life?.mind!=null){
                GUILayout.Label(life.mind.goal, text);
                GUILayout.Label(life.mind.reflection,small);
            }
            GUILayout.Space(6);
            GUILayout.Label(transcript.Length==0 ? "Try “My name is ...” or “What are your plans?”" : transcript,text,GUILayout.Width(width-55));
            GUILayout.EndScrollView();
            if(gifting)DrawGift(text,small);
            else {
            var row=GUILayoutUtility.GetRect(1,36,GUILayout.ExpandWidth(true));
            var e=Event.current;
            bool enter=e.type==EventType.KeyDown && (e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter)
                && GUI.GetNameOfFocusedControl()=="VisitorMessage";
            if(enter)e.Use();
            GUI.enabled=!busy;
            GUI.SetNextControlName("VisitorMessage");
            draft=GUI.TextField(new Rect(row.x,row.y,row.width-80,35),draft,400);
            if(focusDraft && !busy && Event.current.type==EventType.Repaint){
                GUI.FocusControl("VisitorMessage");
                focusDraft=false;
            }
            GUI.enabled=!busy && !string.IsNullOrWhiteSpace(draft);
            if(GUI.Button(new Rect(row.xMax-73,row.y,73,35),"Send") || enter)SubmitDraft();
            }
            GUI.enabled=true;
        }
        GUILayout.Label(notice+"   /   "+turns+" exchanges",small,GUILayout.Height(34));
        GUILayout.EndArea();
    }
}
