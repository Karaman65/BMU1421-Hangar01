using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Rota5FinalDogrulama
{
    const string Dir="Rota5Checks/Final/";
    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            Directory.CreateDirectory("Rota5Checks/Phase2");
            foreach(string name in new[]{"done.txt","error.txt"})if(File.Exists(Dir+name))File.Delete(Dir+name);
            var scene=EditorSceneManager.OpenScene(Rota5GorevKurucu.Path,OpenSceneMode.Single);
            Rota5AlgilamaKurucu.Test();
            foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            var deps=AssetDatabase.GetDependencies(scene.path,true);if(deps.Any(p=>p.StartsWith("Assets/")&&!File.Exists(p)))throw new Exception("Missing dependency");File.WriteAllLines(Dir+"dependencies.txt",deps);
            SessionState.SetBool("R5Final",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){File.WriteAllText(Dir+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Final",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;new GameObject("Rota5 Final experiments").AddComponent<Rota5FinalDeneyleri>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string path=Dir+"done.txt";if(!File.Exists(path)&&EditorApplication.timeSinceStartup-started<240)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Final",false);
        bool pass=File.Exists(path)&&File.ReadAllText(path).Contains("failures=0");if(!File.Exists(path))File.WriteAllText(Dir+"error.txt","Final Play timeout");EditorApplication.Exit(pass?0:1);
    }
}
