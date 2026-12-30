using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch doğrulama: Bölüm 6 sahnesini kurar, Play'e girer ve Bolum6Dogrulama senaryosunu çalıştırır.
// Komut satırı: Unity -batchmode -projectPath <proje> -executeMethod Bolum6Test.Batch -logFile <log>
public static class Bolum6Test
{
    const string Key = "Bolum6Test";

    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Bolum6Dogrulama.Klasor);
            File.Delete(Bolum6Dogrulama.Klasor + "/done.txt");
            Bolum5Kurucu.Kur(6);
            Bolum5Kurucu.Kur(6); // iki kez: aynı sonucu üretmeli
            EditorSceneManager.OpenScene(Bolum6Menu.ScenePath);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }
        catch (System.Exception e)
        {
            File.WriteAllText(Bolum6Dogrulama.Klasor + "/error.txt", e.ToString());
            EditorApplication.Exit(2);
        }
    }

    [MenuItem("Hangar 01/Bolum6/Otomatik Play Kontrolu")]
    public static void Menu() { SessionState.SetBool(Key, true); EditorSceneManager.OpenScene(Bolum6Menu.ScenePath); EditorApplication.EnterPlaymode(); }

    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
            SessionState.SetBool(Key, false);
            new GameObject("Bolum6 Dogrulama").AddComponent<Bolum6Dogrulama>();
        };
    }
}
