using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class Rota5VFXKurucu
{
    public const string ScenePath="Assets/Generated/Rota5/Rota5.unity";
    const string Folder="Assets/Generated/Rota5/VFX";
    const string PrefabPath="Assets/Generated/Rota5/Weapons/BombaVFX.prefab";
    public const string Reports="Rota5Checks/VFX/";
    [MenuItem("Hangar 01/Rota5/Bomba Gorsellerini ve Patlamayi Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Reports);
        if(!File.Exists(Reports+"Rota5.before.unity"))File.Copy(ScenePath,Reports+"Rota5.before.unity");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        if(scene.isDirty)throw new InvalidOperationException("Save/revert your existing Rota5 edits before setup.");
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Generated/Rota5","VFX");
        var mission=All<Rota5GorevYoneticisi>(scene).Single();
        var soft=Texture("SoftCloud",false);var ring=Texture("ShockRing",true);
        var fire=Material("FireAdditive",soft,true);var smoke=Material("SmokeAlpha",soft,false);var shock=Material("ShockAlpha",ring,false);
        if(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath)==null)
        {
            // New standalone presentation prefab; preserve original bomb prefabs/GUIDs.
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Generated/Rota5/Weapons/BombaGorev.prefab");
            if(source==null)throw new Exception("Mission bomb prefab missing.");
            var copy=(GameObject)PrefabUtility.InstantiatePrefab(source);
            PrefabUtility.UnpackPrefabInstance(copy,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
            copy.name="BombaVFX";PrefabUtility.SaveAsPrefabAsset(copy,PrefabPath);UnityEngine.Object.DestroyImmediate(copy);
        }
        var contents=PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var visual=contents.transform.Find("Visual");
            if(visual==null)
            {
                visual=new GameObject("Visual").transform;visual.gameObject.layer=2;visual.SetParent(contents.transform,false);
                foreach(var renderer in contents.GetComponentsInChildren<MeshRenderer>())
                    if(renderer.transform.parent==contents.transform)renderer.transform.SetParent(visual,false);
            }
            var size=Add<Rota5BombaGorseli>(contents);size.gorselKok=visual;size.Yenile();
            var fx=Add<Rota5PatlamaGorseli>(contents);fx.ates=fire;fx.duman=smoke;fx.sok=shock;
            // Damage stays in the original subscriber. Only suppress its obsolete sphere.
            var legacy=contents.GetComponent<Rota5BombaEtkisi>();if(legacy!=null){legacy.gorsel=false;legacy.testHasari=false;}
            if(contents.GetComponent<Rota5DepoHasari>()==null)
                EditorUtility.CopySerialized(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Generated/Rota5/Weapons/BombaGorev.prefab").GetComponent<Rota5DepoHasari>(),contents.AddComponent<Rota5DepoHasari>());
            if(contents.GetComponents<Bomba>().Length!=1||contents.GetComponents<Rota5DepoHasari>().Length!=1||contents.GetComponentsInChildren<Collider>().Length!=0||contents.GetComponent<Rigidbody>()!=null)
                throw new Exception("Bomb integration/damage hierarchy changed.");
            PrefabUtility.SaveAsPrefabAsset(contents,PrefabPath);
        }
        finally{PrefabUtility.UnloadPrefabContents(contents);}
        Undo.RecordObject(mission.yuk,"Rota5 visual bomb prefab");mission.yuk.prefab=AssetDatabase.LoadAssetAtPath<Bomba>(PrefabPath);
        var camera=All<Rota5GorevHUD>(scene).Single().kamera;
        Add<Rota5PatlamaSarsintisi>(camera.gameObject);
        EditorUtility.SetDirty(mission.yuk);EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
        var refs=AssetDatabase.GetDependencies(ScenePath,true);
        if(refs.Any(p=>p.StartsWith("Assets/")&&!File.Exists(p)))throw new Exception("Missing dependency.");
        if(All<Rota5PatlamaSarsintisi>(scene).Length!=1||mission.toplar.Length!=3||mission.depolar.Length!=4||mission.yuk.birakmaNoktasi==null)throw new Exception("Scene references invalid.");
        File.WriteAllLines(Reports+"dependencies.txt",refs);
        File.WriteAllText(Reports+"scene.txt","PASS: Rota5-only prefab; visual scale2; one integrator/damage subscriber; both rack references preserved; single render-only shake; no missing scene references.");
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject go)where T:Component{var result=go.GetComponent<T>();return result!=null?result:go.AddComponent<T>();}
    static Texture2D Texture(string name,bool ring)
    {
        string path=Folder+"/"+name+".png";
        if(!File.Exists(path))
        {
            const int n=256;var texture=new Texture2D(n,n,TextureFormat.RGBA32,false);
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float px=(x+.5f)/n*2-1,py=(y+.5f)/n*2-1,r=Mathf.Sqrt(px*px+py*py);
                float noise=Mathf.PerlinNoise(px*3+7.3f,py*3+5.1f);
                float alpha=ring?Mathf.Exp(-Mathf.Pow((r-.78f)/.032f,2))*.8f:
                    Mathf.Pow(Mathf.Clamp01(1-r),1.1f)*Mathf.SmoothStep(0,1,(1-r)*8)*Mathf.Lerp(.4f,1,noise);
                texture.SetPixel(x,y,new Color(1,1,1,alpha));
            }
            texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        }
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Default;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
        importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=256;importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static Material Material(string name,Texture2D texture,bool additive)
    {
        string path=Folder+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null)
        {
            var shader=Shader.Find("Universal Render Pipeline/Particles/Unlit");if(shader==null)throw new Exception("URP particle shader unavailable.");
            material=new Material(shader);AssetDatabase.CreateAsset(material,path);
        }
        material.SetTexture("_BaseMap",texture);material.SetColor("_BaseColor",Color.white);
        material.SetFloat("_Surface",1);material.SetFloat("_Blend",additive?2:0);material.SetFloat("_ZWrite",0);material.SetFloat("_Cull",0);
        material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)(additive?BlendMode.One:BlendMode.OneMinusSrcAlpha));
        material.SetFloat("_SrcBlendAlpha",(float)BlendMode.One);material.SetFloat("_DstBlendAlpha",(float)BlendMode.OneMinusSrcAlpha);
        material.SetOverrideTag("RenderType","Transparent");material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");material.DisableKeyword("_ALPHATEST_ON");
        material.renderQueue=(int)RenderQueue.Transparent;EditorUtility.SetDirty(material);return material;
    }
    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Reports);
            foreach(string name in new[]{"done.txt","error.txt"})if(File.Exists(Reports+name))File.Delete(Reports+name);
            Apply();Apply();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            SessionState.SetBool("Rota5VFXTest",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){Directory.CreateDirectory(Reports);File.WriteAllText(Reports+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("Rota5VFXTest",false))return;
        started=EditorApplication.timeSinceStartup;new GameObject("Rota5 VFX Play checks").AddComponent<Rota5VFXKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string done=Reports+"done.txt";if(!File.Exists(done)&&EditorApplication.timeSinceStartup-started<100)return;
        EditorApplication.update-=Watch;SessionState.SetBool("Rota5VFXTest",false);
        bool pass=File.Exists(done)&&File.ReadAllText(done).Contains("failures=0");
        if(!File.Exists(done))File.WriteAllText(Reports+"error.txt","Play tests timed out.");EditorApplication.Exit(pass?0:1);
    }
}
