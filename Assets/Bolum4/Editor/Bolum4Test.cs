using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch doğrulama: sahneyi kurar, Play'e girer ve Bolum4Dogrulama senaryosunu çalıştırır.
// Komut satırı: Unity -batchmode -projectPath <proje> -executeMethod Bolum4Test.Batch -logFile <log>
public static class Bolum4Test
{
    const string Key = "Bolum4Test";

    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Bolum4Dogrulama.Klasor);
            File.Delete(Bolum4Dogrulama.Klasor + "/done.txt");
            Bolum4Kurucu.Olustur();
            Bolum4Kurucu.Olustur(); // iki kez: aynı sonucu üretmeli
            EditorSceneManager.OpenScene(Bolum4Kurucu.ScenePath);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }
        catch (System.Exception e)
        {
            File.WriteAllText(Bolum4Dogrulama.Klasor + "/error.txt", e.ToString());
            EditorApplication.Exit(2);
        }
    }

    [MenuItem("Hangar 01/Bolum4/Otomatik Play Kontrolu")]
    public static void Menu() { SessionState.SetBool(Key, true); EditorSceneManager.OpenScene(Bolum4Kurucu.ScenePath); EditorApplication.EnterPlaymode(); }

    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
            SessionState.SetBool(Key, false);
            new GameObject("Bolum4 Dogrulama").AddComponent<Bolum4Dogrulama>();
        };
    }
}
