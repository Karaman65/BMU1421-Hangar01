using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Rota5AtesKurucu
{
    const string ScenePath="Assets/Generated/Rota5/Rota5.unity";
    const string Folder="Assets/Generated/Rota5/Weapons";
    [MenuItem("Hangar 01/Rota5/Uc Ucaksavar ve Mermileri Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory("Rota5Checks/Phase3");
        if(!File.Exists("Rota5Checks/Phase3/Rota5.before.unity"))File.Copy(ScenePath,"Rota5Checks/Phase3/Rota5.before.unity");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
        try
        {
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Generated/Rota5","Weapons");
            var mission=All<SortieMission>(scene).Single();
            var health=Add<Saglik>(mission.aircraft.gameObject);mission.health=health;EditorUtility.SetDirty(mission);
            var history=mission.aircraft.GetComponent<UcakSesGecmisi>();
            if(history==null)throw new Exception("Phase 2 history is missing.");
            var prototype=mission.radar.gameObject;
            var prefab=AssetDatabase.LoadAssetAtPath<Mermi>(Folder+"/Mermi.prefab");
            if(prefab==null)
            {
                var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(1,.65f,.12f));AssetDatabase.CreateAsset(mat,Folder+"/Mermi.mat");
                var temp=GameObject.CreatePrimitive(PrimitiveType.Sphere);temp.name="Mermi";temp.layer=2;temp.transform.localScale=new Vector3(.08f,.08f,.45f);
                UnityEngine.Object.DestroyImmediate(temp.GetComponent<Collider>());temp.GetComponent<Renderer>().sharedMaterial=mat;temp.AddComponent<Mermi>();
                PrefabUtility.SaveAsPrefabAsset(temp,Folder+"/Mermi.prefab");UnityEngine.Object.DestroyImmediate(temp);
                prefab=AssetDatabase.LoadAssetAtPath<Mermi>(Folder+"/Mermi.prefab");
            }
            var terrain=All<Terrain>(scene).Single(t=>t.isActiveAndEnabled);
            Vector3 forward=Vector3.ProjectOnPlane(mission.runway.forward,Vector3.up).normalized;
            Vector3 right=Vector3.Cross(Vector3.up,forward);
            for(int i=0;i<3;i++)
            {
                GameObject gun=prototype;
                if(i>0)
                {
                    string name="Ucaksavar_0"+(i+1);gun=scene.GetRootGameObjects().FirstOrDefault(g=>g.name==name);
                    if(gun==null){gun=UnityEngine.Object.Instantiate(prototype);gun.name=name;SceneManager.MoveGameObjectToScene(gun,scene);Undo.RegisterCreatedObjectUndo(gun,"Rota5 AA position");}
                    Vector3 p=mission.aircraft.transform.position+forward*(i==1?560:940)+right*(i==1?-100:130);
                    float offset=gun.transform.position.y-gun.GetComponent<Renderer>().bounds.min.y;
                    p.y=terrain.SampleHeight(p)+terrain.transform.position.y+Mathf.Max(.1f,offset);gun.transform.position=p;
                    var direction=mission.aircraft.transform.position+forward*(i==1?450:830)-p;direction.y=0;gun.transform.rotation=Quaternion.LookRotation(direction.normalized);
                }
                foreach(var t in gun.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
                var radar=gun.GetComponent<Rota5Radar>();radar.hedef=mission.aircraft.transform;
                var ears=gun.GetComponent<SesDinleyici>();ears.gecmis=history;
                var barrel=gun.transform.Find("Namlu");if(barrel==null)throw new Exception("Existing barrel missing.");
                var tip=barrel.Find("AtesNoktasi");if(tip==null){var t=new GameObject("AtesNoktasi");t.transform.SetParent(barrel,false);t.layer=2;tip=t.transform;Undo.RegisterCreatedObjectUndo(t,"Muzzle point");}
                tip.localPosition=new Vector3(0,0,2.9f);tip.localRotation=Quaternion.identity;
                var fire=Add<TopcuAtes>(gun);fire.radar=radar;fire.ses=ears;fire.namlu=barrel;fire.atesNoktasi=tip;fire.mermiPrefab=prefab;fire.hedefSaglik=health;fire.gorev=mission;
                fire.atisAraligi=.6f;fire.hasar=25;fire.bandDisiSacilma=6;
                foreach(var obj in new UnityEngine.Object[]{gun,radar,ears,fire,tip})EditorUtility.SetDirty(obj);
            }
            var guns=All<TopcuAtes>(scene);
            if(guns.Length!=3||guns.Any(g=>g.mermiPrefab==null||g.radar==null||g.ses==null||g.atesNoktasi==null||g.hedefSaglik!=health||g.ses.gecmis!=history))throw new Exception("AA references invalid.");
            if((prefab.carpismaMaskesi.value&(1<<mission.aircraft.gameObject.layer))==0||prefab.GetComponent<Collider>()!=null)throw new Exception("Projectile mask/collider invalid.");
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllText("Rota5Checks/Phase3/scene.txt","PASS: 3 AA positions, existing meshes/barrels and Phase2 sensors, one shared aircraft Saglik/history, mission health binding, projectile prefab/mask, no missing scripts. Speed260m/s; damage25; interval0.6s; spread below15=6deg, 15..460=0, above460=4.2deg. World-Y altitude; 6deg is a tuning default, NOT an instructor number. Positions: "+string.Join("; ",guns.Select(g=>g.name+"="+g.transform.position)));
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    public static void Batch()
    {
        try
        {
            Apply();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            SessionState.SetBool("R5Phase3",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){File.WriteAllText("Rota5Checks/Phase3/error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Phase3",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;new GameObject("Rota5 Phase3 verification").AddComponent<Rota5MermiKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string path="Rota5Checks/Phase3/play-done.txt";
        if(!File.Exists(path)&&EditorApplication.timeSinceStartup-started<120)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Phase3",false);
        bool pass=File.Exists(path)&&File.ReadAllText(path).Contains("failures=0");
        if(!File.Exists(path))File.WriteAllText("Rota5Checks/Phase3/error.txt","Play verification timeout.");
        EditorApplication.Exit(pass?0:1);
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
}
