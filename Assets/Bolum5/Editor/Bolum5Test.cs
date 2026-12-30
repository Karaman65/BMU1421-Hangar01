using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch doğrulama: sahneyi kurar, Play'e girer ve Bolum5Dogrulama senaryosunu çalıştırır.
// Komut satırı: Unity -batchmode -projectPath <proje> -executeMethod Bolum5Test.Batch -logFile <log>
public static class Bolum5Test
{
    const string Key = "Bolum5Test";

    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Bolum5Dogrulama.Klasor);
            File.Delete(Bolum5Dogrulama.Klasor + "/done.txt");
            Bolum5Kurucu.Olustur();
            Bolum5Kurucu.Olustur(); // iki kez: aynı sonucu üretmeli
            EditorSceneManager.OpenScene(Bolum5Kurucu.ScenePath);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }
        catch (System.Exception e)
        {
            File.WriteAllText(Bolum5Dogrulama.Klasor + "/error.txt", e.ToString());
            EditorApplication.Exit(2);
        }
    }

    [MenuItem("Hangar 01/Bolum5/Otomatik Play Kontrolu")]
    public static void Menu() { SessionState.SetBool(Key, true); EditorSceneManager.OpenScene(Bolum5Kurucu.ScenePath); EditorApplication.EnterPlaymode(); }

    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
            SessionState.SetBool(Key, false);
            new GameObject("Bolum5 Dogrulama").AddComponent<Bolum5Dogrulama>();
        };
    }
}
