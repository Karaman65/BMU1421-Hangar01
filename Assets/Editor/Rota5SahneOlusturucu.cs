using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Week 5 Task 1 only: copy the saved scene; no gameplay/configuration changes.
public static class Rota5SahneOlusturucu
{
    public const string Source="Assets/Generated/Rota4/Rota4.unity";
    public const string Destination="Assets/Generated/Rota5/Rota5.unity";
    [MenuItem("Hangar 01/Rota5/Rota4 Kopyasini Olustur")]
    public static void Create()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        string before=Hash(Source);
        if(!AssetDatabase.IsValidFolder("Assets/Generated/Rota5"))AssetDatabase.CreateFolder("Assets/Generated","Rota5");
        if(!File.Exists(Destination)&&!AssetDatabase.CopyAsset(Source,Destination))throw new IOException("Scene copy failed.");
        var target=SceneManager.GetSceneByPath(Destination);
        bool opened=!target.IsValid()||!target.isLoaded;
        if(opened)target=EditorSceneManager.OpenScene(Destination,OpenSceneMode.Additive);
        try
        {
            foreach(var t in All<Transform>(target))
                if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            var m=All<SortieMission>(target).Single();var hud=All<SortieHUD>(target).Single();
            if(m.aircraft==null||m.view==null||m.runway==null||m.radar==null||m.crashDetector==null||m.objectives.Length!=3||m.objectives.Any(o=>o.landmark==null||o.trigger==null)||hud.mission!=m||m.aircraft.gameObject.scene!=target||m.view.gameObject.scene!=target)throw new Exception("Mission/aircraft/camera/HUD reference invalid.");
            if(All<Rota4GameOverUI>(target).Single().mission!=m||All<Rota4Career>(target).Single().mission!=m||All<Rota4Week4HUD>(target).Single().hud!=hud)throw new Exception("Game-over/career/HUD reference invalid.");
            var dependencies=AssetDatabase.GetDependencies(Destination,true);
            if(dependencies.Any(p=>p.StartsWith("Assets/")&&!File.Exists(p)))throw new Exception("Missing dependency.");
            if(Hash(Source)!=before)throw new Exception("Rota4 source changed.");
            Directory.CreateDirectory("Rota5Checks");
            File.WriteAllText("Rota5Checks/result.txt",$"PASS: Rota5 opened by Unity; {All<Transform>(target).Length} objects; no missing scripts; aircraft/camera/3 objectives/radar/crash/HUD/career references valid; {dependencies.Length} dependencies; Rota4 hash unchanged. Scene bytes identical to Rota4: {Hash(Destination)==before}. No Play test or gameplay changes.");
            Debug.Log("Rota5 Task 1 verified.");
        }
        finally{if(opened)EditorSceneManager.CloseScene(target,true);}
    }
    public static void Batch()
    {
        try{Create();EditorApplication.Exit(0);}
        catch(Exception e){Directory.CreateDirectory("Rota5Checks");File.WriteAllText("Rota5Checks/error.txt",e.ToString());Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static string Hash(string p){using(var s=File.OpenRead(p))using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(s));}
}
