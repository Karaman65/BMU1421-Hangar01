using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Batch doğrulama: Bölüm 7 sahnesini kurar, Play'e girer ve Bolum7Dogrulama senaryosunu çalıştırır.
// Komut satırı: Unity -batchmode -projectPath <proje> -executeMethod Bolum7Test.Batch -logFile <log>
public static class Bolum7Test
{
    const string Key = "Bolum7Test";

    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Bolum7Dogrulama.Klasor);
            File.Delete(Bolum7Dogrulama.Klasor + "/done.txt");
            Bolum5Kurucu.Kur(7);
            Bolum5Kurucu.Kur(7); // iki kez: aynı sonucu üretmeli
            AssetDatabase.SaveAssets();
            File.WriteAllText(Bolum7Dogrulama.Klasor + "/sahne_guid.txt", SahneGuidleri());
            EditorSceneManager.OpenScene(Bolum7Menu.ScenePath);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }
        catch (System.Exception e)
        {
            File.WriteAllText(Bolum7Dogrulama.Klasor + "/error.txt", e.ToString());
            EditorApplication.Exit(2);
        }
    }

    // Derleme listesindeki GUID, sahnenin .meta dosyasındakiyle aynı mı? (H-01'in gerileme denetimi)
    // Satır: yol;liste;veritabani;meta;diskteki liste
    public static string SahneGuidleri()
    {
        string disk = File.Exists("ProjectSettings/EditorBuildSettings.asset") ? File.ReadAllText("ProjectSettings/EditorBuildSettings.asset") : "";
        var sb = new System.Text.StringBuilder();
        foreach (var yol in new[] { Bolum4Menu.ScenePath, Bolum5Menu.ScenePath, Bolum6Menu.ScenePath, Bolum7Menu.ScenePath })
        {
            string liste = "-";
            foreach (var s in EditorBuildSettings.scenes) if (s.path == yol) liste = s.guid.ToString();
            string db = AssetDatabase.AssetPathToGUID(yol), meta = "-";
            if (File.Exists(yol + ".meta")) foreach (var l in File.ReadAllLines(yol + ".meta")) if (l.StartsWith("guid: ")) meta = l.Substring(6).Trim();
            int i = disk.IndexOf("path: " + yol); string diskGuid = "-";
            if (i >= 0) { int g = disk.IndexOf("guid: ", i); if (g >= 0) diskGuid = disk.Substring(g + 6, 32); }
            sb.AppendLine($"{yol};{liste};{db};{meta};{diskGuid}");
        }
        return sb.ToString();
    }

    // Sahneyi yeniden kurmadan, projedeki hâliyle dener (teslim edilen sahnenin denetimi).
    public static void BatchMevcut()
    {
        try
        {
            Directory.CreateDirectory(Bolum7Dogrulama.Klasor);
            File.Delete(Bolum7Dogrulama.Klasor + "/done.txt");
            File.WriteAllText(Bolum7Dogrulama.Klasor + "/sahne_guid.txt", SahneGuidleri());
            EditorSceneManager.OpenScene(Bolum7Menu.ScenePath);
            SessionState.SetBool(Key, true);
            EditorApplication.EnterPlaymode();
        }
        catch (System.Exception e)
        {
            File.WriteAllText(Bolum7Dogrulama.Klasor + "/error.txt", e.ToString());
            EditorApplication.Exit(2);
        }
    }

    [MenuItem("Hangar 01/Bolum7/Otomatik Play Kontrolu")]
    public static void Menu() { SessionState.SetBool(Key, true); EditorSceneManager.OpenScene(Bolum7Menu.ScenePath); EditorApplication.EnterPlaymode(); }

    [InitializeOnLoadMethod]
    static void Init()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Key, false)) return;
            SessionState.SetBool(Key, false);
            new GameObject("Bolum7 Dogrulama").AddComponent<Bolum7Dogrulama>();
        };
    }
}
