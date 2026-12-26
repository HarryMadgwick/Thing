using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Linq;

public static partial class EverlingSetup
{
    const string Folder = "Assets/Everling/Generated";
    const string Path = Folder + "/Wildwood.unity";
    

    static Transform Shape(Transform parent, PrimitiveType kind, string hex, Vector3 pos, Vector3 scale)
    {
        var obj = GameObject.CreatePrimitive(kind);
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;
        {
            string file = Folder+"/"+hex+".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(file);
            if (!mat) {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                ColorUtility.TryParseHtmlString("#"+hex,out var color);
                mat.color = color;
                mat.SetFloat("_Smoothness",.12f);
                AssetDatabase.CreateAsset(mat,file);
            }
            obj.GetComponent<Renderer>().sharedMaterial = mat;
        }
        return obj.transform;
    }

    [MenuItem("Everling/Project Setup")]
    public static void Setup()
    {
        if (File.Exists(Path)) { Validate(); return; }
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Everling","Generated");
        
        var prior = SceneManager.GetActiveScene();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        try {
            var view = new GameObject("Everling").AddComponent<EverlingView>();
            var cam = view.lens = new GameObject("Meadow camera").AddComponent<Camera>();
            cam.transform.position = new Vector3(0,8,-13);
            cam.transform.LookAt(Vector3.up*.6f);
            cam.orthographic = true;
            cam.orthographicSize = 10.6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.71f,.85f,.91f);
            var sun = new GameObject("Afternoon").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.intensity = 1.28f;
            sun.transform.rotation = Quaternion.Euler(48,-35,0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.68f,.71f,.8f);
            const PrimitiveType ball = PrimitiveType.Sphere, log = PrimitiveType.Cylinder;
            Shape(null,log,"95705B",new(0,-.65f,0),new(26,.6f,26));
            Shape(null,log,"91BF77",new(0,-.1f,0),new(26.2f,.1f,26.2f));
            for(int i=0;i<78;i++){
                float a=i*2.4f, r=5.2f+(i%17)*.4f;
                if(Mathf.Sin(a)*r>2.6f && Mathf.Cos(a)*r<1.7f) continue;
                if (Mathf.Abs(Mathf.Sin(a)*r+1.4f)<1.4f && Mathf.Abs(Mathf.Cos(a)*r)>3) continue;
                Vector3 flower = new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
                Shape(null,ball,"609758",flower+Vector3.up*.095f,new(.06f,.23f,.06f));
                Shape(null,ball,i%3==0?"F9AE47":i%3==1?"FF999B":"FFF3D6",flower+Vector3.up*.225f,new(.19f,.16f,.19f));
            }
            Landscape();
            Wildwood();

            view.egg = Shape(null,ball,"FFF1BF",new(0,.7f,0),new(1,1.45f,1));
            var b = view.body = new GameObject("Sprout").transform;
            Shape(b,ball,"57C6AF",new(0,.73f,0),new(1.34f,1.4f,1.18f));
            Shape(b,ball,"FFF1BF",new(0,.65f,-.24f),new(1.1f,1,.82f));
            view.eyes = new GameObject("Blink").transform;
            view.eyes.SetParent(b,false);
            view.eyes.localPosition = new(0,.86f,-.56f);
            foreach(int side in new[]{-1,1}){
                Shape(b,ball,"347E76",new(side*.32f,.16f,-.21f),new(.4f,.32f,.54f));
                Shape(b,ball,"BCE568",new(side*.18f,1.51f,0),new(.28f,.65f,.26f)).Rotate(0,0,-side*42);
                Shape(view.eyes,ball,"242039",new(side*.23f,0,0),new(.26f,.34f,.16f));
                Shape(view.eyes,ball,"FFFFFF",new(side*.23f-.04f,.07f,-.07f),Vector3.one*.08f);
            }
            foreach(int side in new[]{-1,1}){
                Shape(b,ball,"FF999B",new(side*.369f,.675f,-.54f),new(.132f,.071f,.055f));
                Shape(b,ball,"42AFA0",new(side*.588f,.56f,-.19f),new(.25f,.44f,.29f)).Rotate(0,0,side*26);
            }
            Shape(b,ball,"382D43",new(0,.655f,-.651f),new(.085f,.047f,.032f));
            b.gameObject.SetActive(false);
            if(!EditorSceneManager.SaveScene(scene,Path)) throw new IOException(Path);
        } finally {
            if (!Application.isBatchMode) SceneManager.SetActiveScene(prior);
            if (!Application.isBatchMode) EditorSceneManager.CloseScene(scene,true);
        }
        Validate();
    }

    [MenuItem("Everling/Validate Project")]
    public static void Validate()
    {
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Path)) throw new IOException(Path);
        var preview = EditorSceneManager.OpenPreviewScene(Path);
        try {
            var roots = preview.GetRootGameObjects();
            var view = roots.SelectMany(o=>o.GetComponentsInChildren<EverlingView>(true)).Single();
            if (!view.body || !view.lens || !view.eyes || !view.egg || !view.eyes.IsChildOf(view.body))
                throw new InvalidDataException("Creature or camera references missing");
            var island = roots.Single(o=>o.name=="Haven").transform;
            var map = JsonUtility.FromJson<Map>(Resources.Load<TextAsset>("MeadowMap").text);
            foreach(var node in map.nodes) {
                var marker = island.Find(node.id);
                if(!marker || Vector3.Distance(marker.position,node.Point)>.001f)
                    throw new InvalidDataException("Landmark mismatch " + node.id);
            }
            Debug.Log("Everling scene and landmark checks passed");
        } finally { EditorSceneManager.ClosePreviewScene(preview); }
    }

    [MenuItem("Everling/Build Windows")]
    public static void Build()
    {
        Setup();
        var report = BuildPipeline.BuildPlayer(new[]{Path},"Builds/Everling.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result != BuildResult.Succeeded) throw new IOException("Build failed");
    }

    [MenuItem("Everling/Build WebGL")]
    public static void BuildWebGL()
    {
        Setup();
        var report = BuildPipeline.BuildPlayer(new[]{Path},"Builds/WebGL",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result != BuildResult.Succeeded) throw new IOException("WebGL build failed — install WebGL Build Support in Unity Hub first");
    }
}


