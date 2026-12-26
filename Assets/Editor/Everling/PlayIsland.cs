using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

public static partial class EverlingSetup
{
    [Serializable] class Health { public string service; public int cognition; }
    static bool Smoke => Array.IndexOf(Environment.GetCommandLineArgs(), "-everlingSmoke") >= 0;
    static string Root => Directory.GetParent(Application.dataPath).FullName;
    static string SaveRoot => System.IO.Path.Combine(Root, Smoke ? "Data/Smoke" : "Data");

    [InitializeOnLoadMethod]
    static void RegisterBackend()
    {
        EditorApplication.playModeStateChanged -= HandlePlay;
        EditorApplication.playModeStateChanged += HandlePlay;
    }

    static void HandlePlay(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && UnityEngine.Object.FindAnyObjectByType<EverlingView>())
            Manage(false,false);
    }

    [MenuItem("Everling/Play Island",priority=1)]
    static void PlayIsland()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!File.Exists(Path)) Setup();
        EditorSceneManager.OpenScene(Path);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Everling/Restart Backend",priority=2)]
    static void RestartBackend() => Manage(true,false);

    [MenuItem("Everling/Stop Backend",priority=3)]
    static void StopBackend() => Manage(false,true);

    static async Task<Health> Probe(HttpClient client)
    {
        try {
            var raw = await client.GetStringAsync("http://127.0.0.1:"+(Smoke ? 8766 : 8765)+"/health");
            var status = JsonUtility.FromJson<Health>(raw);
            if (status == null || status.service != "everling")
                throw new IOException("Another service occupies the Everling port.");
            return status;
        } catch (HttpRequestException ex) when (ex.InnerException != null) { return null; }
    }

    static async void Manage(bool restart, bool stopOnly)
    {
        const string key = "Everling.BackendBusy";
        if (SessionState.GetBool(key,false)) return;
        SessionState.SetBool(key,true);
        try {
            using var client = new HttpClient(new HttpClientHandler {UseProxy=false,AllowAutoRedirect=false});
            client.Timeout = TimeSpan.FromSeconds(3);
            var status = await Probe(client);
            if (status != null && (restart || stopOnly)) {
                Directory.CreateDirectory(SaveRoot);
                File.WriteAllText(System.IO.Path.Combine(SaveRoot,"stop.request"),"");
                for(int i=0;i<45 && status!=null;i++) {
                    await Task.Delay(300);
                    status = await Probe(client);
                }
                if (status!=null) throw new IOException("Server still running. Check Data/server.log.");
                await Task.Delay(500);
            }
            if (stopOnly) return;
            if (status != null) {
                if(status.cognition==0) Debug.LogWarning("For conversation, choose Everling > Restart Backend once.");
                return;
            }
            Directory.CreateDirectory(SaveRoot);
            string python = System.IO.Path.Combine(Root,".venv","Scripts","python.exe");
            if (!File.Exists(python)) python = "python.exe";
            var start = new ProcessStartInfo {
                FileName=python, WorkingDirectory=Root, CreateNoWindow=true, UseShellExecute=false,
                Arguments="-m Backend.server --editor --wait-for-view"+(Smoke ? " --smoke" : "")
            };
            using var process = Process.Start(start);
            for (int i=0; i<60; i++) {
                await Task.Delay(250);
                if (process.HasExited) throw new IOException("Python exited. Check Python dependencies and Data/editor-server.log.");
                if (await Probe(client)!=null) return;
            }
            throw new TimeoutException("Check Data/editor-server.log for startup progress.");
        } catch(Exception ex) {
            Debug.LogError("Everling could not manage the local backend. "+ex.Message);
        } finally { SessionState.SetBool(key,false); }
    }
}
