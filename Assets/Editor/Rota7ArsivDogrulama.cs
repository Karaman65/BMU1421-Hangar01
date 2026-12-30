using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Read-only verification of an extracted submission; never saves gameplay state.
public static class Rota7ArsivDogrulama
{
    static double end;
    public static void RepairAndVerify() { Rota7SanatKurucu.Apply(); Verify(); }
    public static void Verify()
    {
        EditorSceneManager.OpenScene(Rota7Menu.ScenePath);
        SessionState.SetBool("H7ArchivePlay", true);
        EditorApplication.EnterPlaymode();
    }
    [InitializeOnLoadMethod] static void Init()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("H7ArchivePlay", false)) return;
            SessionState.SetBool("H7ArchivePlay", false);
            end = EditorApplication.timeSinceStartup + 3;
            EditorApplication.update += Check;
        };
    }
    static void Check()
    {
        if (EditorApplication.timeSinceStartup < end) return;
        EditorApplication.update -= Check;
        try
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var m = UnityEngine.Object.FindFirstObjectByType<Rota7Gorev>();
            var ui = UnityEngine.Object.FindFirstObjectByType<Rota7HUD>();
            if (m == null || ui == null || ui.kamera == null || m.Bitti || m.ucak.saglik.Can != 3 || m.yuk.Kalan != 2) throw new Exception("Initial mission references/state invalid");
            if (scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).Any(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0)) throw new Exception("Missing script: "+string.Join(",",scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).Where(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0).Select(t => t.name)));
            if (m.isiklar.Length != 3 || m.toplar.Length != 2 || m.kopru.parcalar.Length != 3 || UnityEngine.Object.FindObjectsByType<Rota7Fener>(FindObjectsSortMode.None).Length != 1) throw new Exception("Scene content count invalid");
            if (ShaderUtil.ShaderHasError(Shader.Find("Hangar01/IsikHuzmesi"))) throw new Exception("Shader error");
            Directory.CreateDirectory("H7ArchiveCheck");
            typeof(Rota5BombaKameraKontrolu).GetMethod("Snapshot",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{ui.kamera,ui.GetComponent<Canvas>(),UnityEngine.Object.FindFirstObjectByType<Rota5BombaKamerasi>(),"H7ArchiveCheck/spawn.png"});
            File.WriteAllText("H7ArchiveCheck/result.txt", "PASS: fresh extracted full-manifest Unity project compiled, Rota7 opened, actual Play3s, references/counts/shader/initial state and render checked. CLI, not manual Hub or human flight.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex) { File.WriteAllText("H7ArchiveCheck-error.txt",ex.ToString());EditorApplication.Exit(1); }
    }
}
