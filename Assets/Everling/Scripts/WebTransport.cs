using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public partial class EverlingView
{
    struct ApiResponse {
        public int status;
        public byte[] bytes;
        public string text => bytes == null ? "" : Encoding.UTF8.GetString(bytes);
        public bool ok => status >= 200 && status < 300;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    async Task<ApiResponse> ApiGet(string url){
        using var req=UnityWebRequest.Get(url);
        if(!string.IsNullOrEmpty(pairedKey)) req.SetRequestHeader("Authorization","Bearer "+pairedKey);
        var done=new TaskCompletionSource<bool>();
        req.SendWebRequest().completed+=_=>done.TrySetResult(true);
        await done.Task;
        return new ApiResponse{status=(int)req.responseCode,bytes=req.downloadHandler?.data};
    }

    async Task<ApiResponse> ApiPost(string url,string json){
        var body=Encoding.UTF8.GetBytes(json??"{}");
        using var req=new UnityWebRequest(url,"POST"){
            uploadHandler=new UploadHandlerRaw(body),
            downloadHandler=new DownloadHandlerBuffer()
        };
        req.SetRequestHeader("Content-Type","application/json");
        if(!string.IsNullOrEmpty(pairedKey)) req.SetRequestHeader("Authorization","Bearer "+pairedKey);
        var done=new TaskCompletionSource<bool>();
        req.SendWebRequest().completed+=_=>done.TrySetResult(true);
        await done.Task;
        return new ApiResponse{status=(int)req.responseCode,bytes=req.downloadHandler?.data};
    }

    bool streamMode;

    void InitWebClient(){
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-everlingStream")>=0)streamMode=true;
        if(string.IsNullOrEmpty(endpointOverride)){
            var u=new Uri(Application.absoluteURL);
            endpointOverride=u.GetLeftPart(UriPartial.Authority)+"/v1/";
            var q=u.Query.TrimStart('?').Split('&');
            foreach(var part in q){
                var kv=part.Split('=');
                if(kv.Length==2 && kv[0]=="stream" && kv[1]=="1")streamMode=true;
                if(kv.Length==2 && kv[0]=="key")pairedKey=Uri.UnescapeDataString(kv[1]);
            }
        }
        if(string.IsNullOrEmpty(pairedKey))
            pairedKey=PlayerPrefs.GetString("EverlingWebKey","");
        keyInput=pairedKey;
        if(streamMode && rig){
            rig.hidden=true;
            rig.mode=MeadowCamera.Mode.Cinema;
            SetProfile(0);
        }
    }

    void DrawWebAuth(){
        if(online || string.IsNullOrEmpty(endpointOverride))return;
        if(!string.IsNullOrEmpty(pairedKey) && bootError.Length==0)return;
        var box=new Rect(Screen.width/2-180,Screen.height/2-65,360,130);
        Wood(box);
        GUI.Label(new Rect(box.x+16,box.y+12,box.width-32,24),"Enter server pairing key (Data/remote.key)");
        keyInput=GUI.PasswordField(new Rect(box.x+16,box.y+42,box.width-32,28),keyInput,'*',48);
        if(GUI.Button(new Rect(box.x+16,box.y+82,120,30),"Connect")){
            pairedKey=keyInput.Trim();
            PlayerPrefs.SetString("EverlingWebKey",pairedKey);
            bootError="";
        }
    }
#else
    async Task<ApiResponse> ApiGet(string url){
        using var r=await local.GetAsync(url,stop.Token);
        return new ApiResponse{status=(int)r.StatusCode,bytes=await r.Content.ReadAsByteArrayAsync()};
    }

    async Task<ApiResponse> ApiPost(string url,string json){
        using var content=new System.Net.Http.StringContent(json??"{}",Encoding.UTF8,"application/json");
        using var r=await local.PostAsync(url,content,stop.Token);
        return new ApiResponse{status=(int)r.StatusCode,bytes=await r.Content.ReadAsByteArrayAsync()};
    }

    bool streamMode;
    void InitWebClient(){
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-everlingStream")>=0){
            streamMode=true;
            if(rig){rig.hidden=true;rig.mode=MeadowCamera.Mode.Cinema;}
        }
    }
    void DrawWebAuth(){}
#endif
}
