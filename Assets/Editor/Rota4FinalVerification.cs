using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch entry point runs only when explicitly requested, never on normal refresh.
public static class Rota4FinalVerification
{
    static double start;
    public static void Export()
    {
        try
        {
            Rota4FinalSetup.Apply();
            var scene=EditorSceneManager.OpenScene(Rota4FinalSetup.ScenePath);
            foreach(var root in scene.GetRootGameObjects())
                foreach(var t in root.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            Rota4ExperienceBuilder.Preview();
            File.WriteAllLines("Rota4Checks/Week4Final/dependencies.txt",AssetDatabase.GetDependencies(Rota4FinalSetup.ScenePath,true));
            AssetDatabase.Refresh();AssetDatabase.SaveAssets();
            File.WriteAllText("Rota4Checks/Week4Final/export.txt","PASS: Unity-saved scene, no missing script components, dependency list and preview generated.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText("Rota4Checks/Week4Final/export-error.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    public static void Run()
    {
        Directory.CreateDirectory("Rota4Checks/Week4Final");
        try
        {
            Rota4FinalSetup.Apply();Rota4FinalSetup.Apply();
            EditorSceneManager.OpenScene(Rota4FinalSetup.ScenePath);
            SessionState.SetBool("Rota4FinalVerification",true);
            start=EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }
        catch(Exception ex){File.WriteAllText("Rota4Checks/Week4Final/fatal.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod] static void Listen()
    {
        EditorApplication.playModeStateChanged-=State;
        EditorApplication.playModeStateChanged+=State;
    }
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("Rota4FinalVerification",false))return;
        if(state==PlayModeStateChange.EnteredPlayMode)
        {
            start=EditorApplication.timeSinceStartup;
            new GameObject("Week4 Automated Verification").AddComponent<Rota4PlayVerification>();
            EditorApplication.update+=Watch;
        }
    }
    static void Watch()
    {
        if(!File.Exists("Rota4Checks/Week4Final/play-done.txt") && EditorApplication.timeSinceStartup-start<600)return;
        EditorApplication.update-=Watch;
        SessionState.SetBool("Rota4FinalVerification",false);
        bool done=File.Exists("Rota4Checks/Week4Final/play-done.txt");
        if(!done)File.WriteAllText("Rota4Checks/Week4Final/fatal.txt","Play verification exceeded 600 real seconds.");
        EditorApplication.Exit(done?0:2);
    }
}
