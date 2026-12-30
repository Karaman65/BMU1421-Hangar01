using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Rota5TeslimSonDogrulama
{
    const string Dir="Rota5Checks/Finalize/";
    // Rota5-only layout: long straight attack lanes, clear departure/arrival corridor.
    public static void FeasibilityBatch()
    {
        try
        {
            var scene=EditorSceneManager.OpenScene("Assets/Generated/Rota5/Rota5.unity",OpenSceneMode.Single);
            var m=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Rota5GorevYoneticisi>(true)).Single();
            var terrain=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Terrain>(true)).First(t=>t.isActiveAndEnabled);
            Vector3 forward=Vector3.ProjectOnPlane(m.pist.forward,Vector3.up).normalized,right=Vector3.Cross(Vector3.up,forward),start=m.ucak.fizikKoku.position;
            for(int i=0;i<4;i++)
            {
                Vector3 p=start+right*(i<2?-260:260)+forward*(i%2==0?450:730);
                p.y=terrain.SampleHeight(p)+terrain.transform.position.y+3;
                Undo.RecordObject(m.depolar[i].transform,"Rota5 straight bombing corridor");m.depolar[i].transform.position=p;
            }
            var gun=m.toplar[0].transform;float offset=gun.position.y-gun.GetComponent<Renderer>().bounds.min.y;
            Vector3 gunPoint=start+forward*405+right*45;gunPoint.y=terrain.SampleHeight(gunPoint)+terrain.transform.position.y+offset;
            Undo.RecordObject(gun,"Clear runway departure");gun.position=gunPoint;
            Vector3 aim=start+forward*100-gun.position;aim.y=0;gun.rotation=Quaternion.LookRotation(aim.normalized);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Directory.CreateDirectory("Rota5Checks/Feasibility");
            File.WriteAllText("Rota5Checks/Feasibility/layout.txt","Two280m-separated targets per straight lane at X=-260/+260; primary gun moved beyond runway. Four depots, two bombs,180s,+90s, three guns and all sensor/weapon/flight parameters unchanged.\n"+string.Join("; ",m.depolar.Select(d=>d.transform.position.ToString()))+"\nPrimary gun="+gun.position);
            Batch();
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Dir);foreach(string name in new[]{"done.txt","error.txt","flight.csv"})if(File.Exists(Dir+name))File.Delete(Dir+name);
            var scene=EditorSceneManager.OpenScene("Assets/Generated/Rota5/Rota5.unity",OpenSceneMode.Single);
            var m=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Rota5GorevYoneticisi>(true)).Single();
            m.depoPuani=100;
            var hud=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Rota5GorevHUD>(true)).Single();
            hud.kokpit.missionText.fontSize=18;hud.kokpit.missionText.text="DEPOLAR 0/4\nBOMBA 2/2 · PUAN 0";
            EditorUtility.SetDirty(m);EditorUtility.SetDirty(hud.kokpit.missionText);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            var dependencies=AssetDatabase.GetDependencies(scene.path,true);if(dependencies.Any(p=>p.StartsWith("Assets/")&&!File.Exists(p)))throw new Exception("Missing scene dependency");
            File.WriteAllLines(Dir+"dependencies.txt",dependencies);
            if(m.ucak.gorselKok.GetComponent<Rota5HurricaneGorseli>()==null||m.ucak.gorselKok.GetComponentsInChildren<Renderer>().Length!=3||m.depolar.Length!=4||m.toplar.Length!=3)throw new Exception("Hurricane/mission references invalid");
            SessionState.SetBool("R5Submit",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){File.WriteAllText(Dir+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Submit",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;new GameObject("Final Rota5 input-only trials").AddComponent<Rota5SonUcusDeneyi>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        if(!File.Exists(Dir+"done.txt")&&EditorApplication.timeSinceStartup-started<240)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Submit",false);
        bool pass=File.Exists(Dir+"done.txt")&&File.ReadAllText(Dir+"done.txt").Contains("failures=0");if(!File.Exists(Dir+"done.txt"))File.WriteAllText(Dir+"error.txt","Input-only Play test timeout");EditorApplication.Exit(pass?0:1);
    }
}
