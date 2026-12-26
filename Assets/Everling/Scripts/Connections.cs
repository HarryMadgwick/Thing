using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class EverlingView
{
    static string endpointOverride, pairedKey;
    bool Remote => endpointOverride!=null;
    string address="127.0.0.1", servicePort="8767", keyInput="", connectionNote="";
    bool connecting;
    [Serializable] class PairInfo {public string service; public int version;}

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearPairing(){endpointOverride=pairedKey=null;}

    void SwitchServer(string url,string key){
        endpointOverride=url;
        pairedKey=key;
        var scene=gameObject.scene;
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(scene.buildIndex);
#endif
    }

    async Task Pair(){
        if(connecting)return;
        if(!IPAddress.TryParse(address.Trim(),out var ip) ||
           !ushort.TryParse(servicePort,out var port) || port==0 ||
           !System.Text.RegularExpressions.Regex.IsMatch(keyInput.Trim(),"^[A-Za-z0-9_-]{43}$")){
            connectionNote="Check the IP, port and 43-character pairing key.";
            return;
        }
        connecting=true;
        string key=keyInput.Trim();
        try{
            string url=new UriBuilder(IPAddress.IsLoopback(ip)?"http":"https",ip.ToString(),port,"/v1/").Uri.AbsoluteUri;
            using var probe=new HttpClient(new HttpClientHandler{UseProxy=false,AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(8)};
            probe.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",key);
            using var result=await probe.GetAsync(url+"paired",stop.Token);
            if(result.StatusCode==HttpStatusCode.Unauthorized){connectionNote="Key rejected.";return;}
            result.EnsureSuccessStatusCode();
            var info=JsonUtility.FromJson<PairInfo>(await result.Content.ReadAsStringAsync());
            if(info.service!="everling" || info.version!=1)throw new InvalidDataException();
            var state=JsonUtility.FromJson<Life>(await probe.GetStringAsync(url+"state"));
            if(state?.island==null || state.purse==null)throw new InvalidDataException();
            if(!stop.IsCancellationRequested)SwitchServer(url,key);
        }catch(Exception){connectionNote="Could not pair. Check the tunnel or HTTPS certificate, IP and port.";}
        finally{connecting=false;}
    }

    async Task PollRemote(){
        while(!stop.IsCancellationRequested){
            try{
                using var timeout=System.Threading.CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
                timeout.CancelAfter(6000);
                using var result=await local.GetAsync(Api+"state",timeout.Token);
                result.EnsureSuccessStatusCode();
                var json=await result.Content.ReadAsStringAsync();
                var state=JsonUtility.FromJson<Life>(json);
                if(state?.island==null)throw new InvalidDataException();
                incoming="{\"version\":1,\"state\":"+json+"}";
                online=true;
            }catch(Exception){online=false;bootError="Remote disconnected. Retrying...";}
            await Task.Delay(1000);
        }
    }

    async Task LaunchLocal(){
        connecting=true;
        try{await StartPortable(true);connectionNote=online?"Local backend is running.":bootError;}
        finally{connecting=false;}
    }

    void ConnectionSettings(GUIStyle text,GUIStyle small){
        GUILayout.Label((Remote?"Remote   "+endpointOverride:"Local   127.0.0.1 / "+Port)+(online?"   Connected":"   Offline"),text);
        GUI.enabled=!connecting;
        if(Remote){
            if(GUILayout.Button("Return to local island"))SwitchServer(null,null);
        }else{
            if(GUILayout.Button(online?"Check local backend":"Start local backend"))_=LaunchLocal();
            string path=Path.Combine(DataRoot,"remote.key");
            if(online && File.Exists(path) && GUILayout.Button("Copy server API key")){
                try{GUIUtility.systemCopyBuffer=File.ReadAllText(path).Trim();connectionNote="Copied. Share only with trusted visitors.";}
                catch(Exception){connectionNote="Unable to read the local key.";}
            }
        }
        GUILayout.Label("Remote IP and port   /   HTTPS or a local tunnel to 8767",small);
        GUILayout.BeginHorizontal();
        address=GUILayout.TextField(address,64);
        servicePort=GUILayout.TextField(servicePort,5,GUILayout.Width(72));
        GUILayout.EndHorizontal();
        GUILayout.Label("Server API key   /   session only",small);
        keyInput=GUILayout.PasswordField(keyInput,'*',48);
        if(GUILayout.Button(connecting?"Connecting...":"Connect to remote island"))_=Pair();
        GUI.enabled=true;
        GUILayout.Label(connectionNote,small);
        GUILayout.Space(10);
    }
}
