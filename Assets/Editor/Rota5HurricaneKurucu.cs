using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class Rota5HurricaneKurucu
{
    const string ModelFolder="Assets/Models/Hurricane_Original/";
    const string ModelPath=ModelFolder+"Hurricane_Original.fbx";
    const string ScenePath="Assets/Generated/Rota5/Rota5.unity";
    const string Report="Rota5Checks/Hurricane/";
    [MenuItem("Hangar 01/Rota5/Ozgun Hurricane Gorselini Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Report);if(!File.Exists(Report+"Rota5.before.unity"))File.Copy(ScenePath,Report+"Rota5.before.unity");
        AssetDatabase.ImportAsset(ModelPath,ImportAssetOptions.ForceSynchronousImport);
        var importer=(ModelImporter)AssetImporter.GetAtPath(ModelPath);
        importer.globalScale=1;importer.useFileScale=true;importer.bakeAxisConversion=true;importer.importAnimation=false;importer.importCameras=false;importer.importLights=false;importer.addCollider=false;importer.isReadable=true;importer.importNormals=ModelImporterNormals.Import;importer.SaveAndReimport();
        importer.materialName=ModelImporterMaterialName.BasedOnMaterialName;importer.materialLocation=ModelImporterMaterialLocation.InPrefab;importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;importer.SaveAndReimport();
        var tex=(TextureImporter)AssetImporter.GetAtPath(ModelFolder+"Hurricane_Camo.png");
        tex.textureType=TextureImporterType.Default;tex.textureShape=TextureImporterShape.Texture2D;tex.sRGBTexture=true;tex.maxTextureSize=1024;tex.textureCompression=TextureImporterCompression.Uncompressed;tex.mipmapEnabled=true;tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=4;tex.wrapMode=TextureWrapMode.Clamp;tex.SaveAndReimport();
        var scene=SceneManager.GetSceneByPath(ScenePath);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
        try
        {
            var mission=All<Rota5GorevYoneticisi>(scene).Single();var plane=mission.ucak.fizikKoku;
            var colliders=plane.GetComponentsInChildren<Collider>(true);
            string before=Snapshot(mission,colliders);
            var model=plane.Find("HurricaneVisual");
            if(model==null)
            {
                var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath),scene);
                PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
                go.name="HurricaneVisual";model=go.transform;model.SetParent(plane,false);Undo.RegisterCreatedObjectUndo(go,"Original Hurricane visual");
                model.localPosition=Vector3.zero;model.localScale=Vector3.one;model.localRotation=Quaternion.identity;
                var nose=Find(model,"NoseReference");var prop=Find(model,"Pervane");var up=Find(model,"UpReference");
                Vector3 f=model.InverseTransformPoint(nose.position)-model.InverseTransformPoint(prop.position);
                Vector3 u=model.InverseTransformPoint(up.position);
                model.localRotation=Quaternion.Inverse(Quaternion.LookRotation(f.normalized,u.normalized));
            }
            // Disable only old rendering/animation. Keep their meshes, transforms and physics components.
            foreach(var r in plane.GetComponentsInChildren<Renderer>(true))if(!r.transform.IsChildOf(model)){Undo.RecordObject(r,"Swap Rota5 visible model");r.enabled=false;}
            foreach(var p in plane.GetComponentsInChildren<PervaneDondur>(true))if(!p.transform.IsChildOf(model)){Undo.RecordObject(p,"Disable old visual propeller");p.enabled=false;}
            foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=plane.gameObject.layer;
            foreach(var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                var materials=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath).GetComponentsInChildren<Renderer>().Single(r=>r.name==renderer.name).sharedMaterials;
                for(int i=0;i<materials.Length;i++)materials[i]=Material(materials[i]);
                renderer.sharedMaterials=materials;renderer.enabled=true;
            }
            var spinner=Find(model,"Pervane");var pivot=model.Find("HurricanePropellerPivot");
            if(pivot==null){var g=new GameObject("HurricanePropellerPivot");g.transform.SetParent(model,false);pivot=g.transform;pivot.position=spinner.position;pivot.rotation=plane.rotation;spinner.SetParent(pivot,true);Undo.RegisterCreatedObjectUndo(g,"Propeller animation axis");}
            var animation=Add<PervaneDondur>(pivot.gameObject);animation.enabled=true;
            var config=new SerializedObject(animation);config.FindProperty("donusEkseni").vector3Value=Vector3.forward;config.ApplyModifiedProperties();
            var left=Find(model,"BombMount_L");var right=Find(model,"BombMount_R");left.rotation=plane.rotation;right.rotation=plane.rotation;
            var adapter=Add<Rota5HurricaneGorseli>(model.gameObject);adapter.yuk=mission.yuk;adapter.sol=left;adapter.sag=right;
            mission.yuk.birakmaNoktasi=left;mission.ucak.gorselKok=model;
            foreach(var o in new UnityEngine.Object[]{mission.yuk,mission.ucak,adapter,animation})EditorUtility.SetDirty(o);
            if(Snapshot(mission,colliders)!=before)throw new Exception("Flight, collider, camera or mission configuration changed.");
            if(plane.GetComponentsInChildren<Collider>(true).Length!=colliders.Length)throw new Exception("Visual added physics colliders.");
            Vector3[] bounds=Bounds(model,plane);Vector3 size=bounds[1]-bounds[0];
            Vector3 direction=plane.InverseTransformPoint(Find(model,"NoseReference").position)-plane.InverseTransformPoint(pivot.position);
            if(Vector3.Dot(direction.normalized,Vector3.forward)<.999f||Mathf.Abs(size.x-12.2f)>.05f||Mathf.Abs(size.z-9.8f)>.05f||bounds[0].y<-.03f)throw new Exception("Imported scale/axis/ground clearance invalid: "+size+" min="+bounds[0]);
            if(model.GetComponentsInChildren<Renderer>().Length!=3||All<Rota5HurricaneGorseli>(scene).Length!=1||left==right||mission.depolar.Length!=4||mission.toplar.Length!=3)throw new Exception("Visual/mission references invalid.");
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            var used=AssetDatabase.GetDependencies(ScenePath,true);
            foreach(string guid in AssetDatabase.FindAssets("t:Material",new[]{ModelFolder.TrimEnd('/')}))
            {string path=AssetDatabase.GUIDToAssetPath(guid);if(path.EndsWith(".mat")&&!used.Contains(path))AssetDatabase.DeleteAsset(path);}
            Preview(mission);
            File.WriteAllText(Report+"scene.txt","PASS: Unity FBX import; visible bounds="+size+" ground minimum="+bounds[0].y+"; nose+Z/upY; separate prop/pivot and two bomb racks; three visual meshes and one adapter; original root/colliders/flight/Rigidbody/camera/HUD/radar/crash/mission unchanged; four depots/three guns retained. Original independent model, NOT instructor asset.\n"+before);
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    static string Snapshot(Rota5GorevYoneticisi m,Collider[] colliders)=>EditorJsonUtility.ToJson(m.ucus)+EditorJsonUtility.ToJson(m.ucak.govde)+EditorJsonUtility.ToJson(m.kaza)+EditorJsonUtility.ToJson(m)+EditorJsonUtility.ToJson(m.pist)+EditorJsonUtility.ToJson(m.ucus.transform)+string.Join("",colliders.Select(c=>EditorJsonUtility.ToJson(c)));
    static Transform Find(Transform root,string name)=>root.GetComponentsInChildren<Transform>(true).Single(t=>t.name==name);
    static Vector3[] Bounds(Transform model,Transform root)
    {
        Vector3 min=Vector3.one*float.PositiveInfinity,max=Vector3.one*float.NegativeInfinity;
        foreach(var filter in model.GetComponentsInChildren<MeshFilter>())foreach(var point in filter.sharedMesh.vertices){var p=root.InverseTransformPoint(filter.transform.TransformPoint(point));min=Vector3.Min(min,p);max=Vector3.Max(max,p);}
        return new[]{min,max};
    }
    static Material Material(Material source)
    {
        if(AssetDatabase.GetAssetPath(source).StartsWith(ModelFolder)&&AssetDatabase.GetAssetPath(source).EndsWith("_URP.mat"))return source;
        string name=source.name.Replace(" (Instance)","");string path=ModelFolder+name+"_URP.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);bool create=material==null;
        if(create)material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.name=name;
        Color color=source.HasProperty("_Color")?source.color:Color.gray;material.SetColor("_BaseColor",color);material.SetFloat("_Smoothness",.22f);
        if(name.Contains("Olive")||name.Contains("Slate")){var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(ModelFolder+"Hurricane_Camo.png");if(texture==null)throw new Exception("Original camouflage must import as a Texture2D.");material.SetColor("_BaseColor",Color.white);material.SetTexture("_BaseMap",texture);}
        if(name.Contains("Metal")||name.Contains("Exhaust")){material.SetFloat("_Metallic",.65f);material.SetFloat("_Smoothness",.35f);}
        if(name.Contains("Glass"))
        {
            material.SetColor("_BaseColor",new Color(.24f,.43f,.5f,.42f));material.SetFloat("_Surface",1);material.SetFloat("_ZWrite",0);material.SetFloat("_Smoothness",.8f);
            material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.SetOverrideTag("RenderType","Transparent");material.renderQueue=3000;
        }
        if(create)AssetDatabase.CreateAsset(material,path);else EditorUtility.SetDirty(material);return material;
    }
    static void Preview(Rota5GorevYoneticisi mission)
    {
        var go=new GameObject("Temporary Hurricane inspection camera");var camera=go.AddComponent<Camera>();camera.CopyFrom(All<Rota5GorevHUD>(mission.gameObject.scene).Single().kamera);
        camera.fieldOfView=40;go.transform.position=mission.ucus.transform.position+new Vector3(9,6,11);go.transform.LookAt(mission.ucus.transform.position+Vector3.up*1.3f);
        var rt=new RenderTexture(1280,800,24);var old=RenderTexture.active;
        try
        {
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;var image=new Texture2D(1280,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();File.WriteAllBytes(Report+"Unity_Hurricane_preview.png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
        }
        finally{RenderTexture.active=old;camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
    public static void Batch()
    {
        try
        {
            Apply();Apply();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            Directory.CreateDirectory("Rota5Checks/Phase5");string done="Rota5Checks/Phase5/play-done.txt";if(File.Exists(done))File.Delete(done);
            SessionState.SetBool("R5Hurricane",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){File.WriteAllText(Report+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;static Quaternion rotation;static bool propMoved;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Hurricane",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;var visual=UnityEngine.Object.FindFirstObjectByType<Rota5HurricaneGorseli>();
        if(visual.yuk.birakmaNoktasi!=visual.sol)throw new Exception("Bomb rack initial binding missing.");
        rotation=visual.transform.Find("HurricanePropellerPivot").localRotation;propMoved=false;
        new GameObject("Existing mission verification after visual swap").AddComponent<Rota5GorevKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        var visual=UnityEngine.Object.FindFirstObjectByType<Rota5HurricaneGorseli>();
        if(visual!=null&&visual.transform.Find("HurricanePropellerPivot")!=null&&Quaternion.Angle(rotation,visual.transform.Find("HurricanePropellerPivot").localRotation)>1)propMoved=true;
        string done="Rota5Checks/Phase5/play-done.txt";if(!File.Exists(done)&&EditorApplication.timeSinceStartup-started<150)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Hurricane",false);
        bool pass=File.Exists(done)&&File.ReadAllText(done).Contains("failures=0")&&propMoved;
        File.WriteAllText(Report+"play.txt",(pass?"PASS":"FAIL")+": existing Phase5 mission Play fixtures after visual replacement; propeller rotation observed="+propMoved+"; not manual flight testing.");EditorApplication.Exit(pass?0:1);
    }
}
