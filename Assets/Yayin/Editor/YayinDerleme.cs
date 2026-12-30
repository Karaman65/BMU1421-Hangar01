using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Hafta 14 · Sorti Tamam: Windows yayın derlemesi.
// Menü: Hangar 01 > Yayin > Windows Derlemesi Al
// Komut satırı: Unity -batchmode -quit -projectPath <proje> -executeMethod YayinDerleme.Batch -cikti <klasör> [-test]
//   -test: SORTI_TESTI tanımıyla duman testi içeren TEST derlemesi (oyuncuya gitmez).
public static class YayinDerleme
{
    public const string ExeAdi = "NUD36.exe";

    public static readonly string[] Sahneler =
    {
        HangarAnaMenu.MenuScene,                 // kapak
        HangarAnaMenu.Level1, HangarAnaMenu.Level2, Rota7Menu.ScenePath,
        Bolum4Menu.ScenePath, Bolum5Menu.ScenePath, Bolum6Menu.ScenePath, Bolum7Menu.ScenePath,
    };

    static string VarsayilanKlasor => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Derleme/NUD36_" + YayinKatmani.Surum + "_Windows"));

    [MenuItem("Hangar 01/Yayin/Windows Derlemesi Al")]
    public static void Menu()
    {
        var rapor = Derle(VarsayilanKlasor, false);
        EditorUtility.DisplayDialog("Windows derlemesi", rapor, "Tamam");
        if (File.Exists(Path.Combine(VarsayilanKlasor, ExeAdi))) EditorUtility.RevealInFinder(Path.Combine(VarsayilanKlasor, ExeAdi));
    }

    public static void Batch()
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-cikti");
        string klasor = i >= 0 && i + 1 < args.Length ? args[i + 1] : VarsayilanKlasor;
        bool test = args.Contains("-test");
        string rapor = Derle(klasor, test);
        Debug.Log(rapor);
        EditorApplication.Exit(rapor.StartsWith("BAŞARILI") ? 0 : 1);
    }

    /// <summary>Derleme listesini yayına göre düzenler: kapak + 7 bölüm açık, Unity şablonundan kalan SampleScene kapalı.</summary>
    public static void SahneListesi()
    {
        var liste = EditorBuildSettings.scenes.ToList();
        foreach (var s in liste) s.enabled = Sahneler.Contains(s.path);
        foreach (var yol in Sahneler)
            if (!liste.Any(s => s.path == yol)) liste.Add(new EditorBuildSettingsScene(new GUID(AssetDatabase.AssetPathToGUID(yol)), true));
        // kapak her zaman ilk sahne
        var kapak = liste.First(s => s.path == HangarAnaMenu.MenuScene); liste.Remove(kapak); liste.Insert(0, kapak);
        EditorBuildSettings.scenes = liste.ToArray();
    }

    public static string Derle(string klasor, bool test)
    {
        PlayerSettings.bundleVersion = YayinKatmani.Surum;
        SahneListesi();
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory(klasor);
        var secenek = new BuildPlayerOptions
        {
            scenes = Sahneler,
            locationPathName = Path.Combine(klasor, ExeAdi),
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None,                         // yayın derlemesi: geliştirme/hata ayıklama kapalı
            extraScriptingDefines = test ? new[] { "SORTI_TESTI" } : null,
        };
        var r = BuildPipeline.BuildPlayer(secenek);
        var s = r.summary;
        string ozet = (s.result == BuildResult.Succeeded ? "BAŞARILI" : "BAŞARISIZ: " + s.result) +
                      $"\nsürüm {PlayerSettings.bundleVersion} · {(test ? "TEST derlemesi (SORTI_TESTI)" : "yayın derlemesi")} · Windows 64 bit\n" +
                      $"çıktı {s.outputPath}\nboyut {s.totalSize / (1024f * 1024f):0.0} MB · süre {s.totalTime.TotalSeconds:0} sn · hata {s.totalErrors} · uyarı {s.totalWarnings}\n" +
                      "sahneler: " + string.Join(", ", Sahneler.Select(Path.GetFileNameWithoutExtension));
        if (s.result != BuildResult.Succeeded)
            ozet += "\n" + string.Join("\n", r.steps.SelectMany(st => st.messages).Where(m => m.type == LogType.Error || m.type == LogType.Exception).Select(m => m.content).Take(20));
        else
        {
            // Derlemenin yanına: sürüm notu ve künye (oyuncu ve sunum için)
            Kopyala("Assets/Yayin/SURUM_NOTU.md", Path.Combine(klasor, "SURUM_NOTU.txt"));
            Kopyala("Assets/Yayin/Resources/Yayin/Kunye.txt", Path.Combine(klasor, "KUNYE.txt"));
            // Unity'nin "dağıtma" diye adlandırdığı hata ayıklama klasörü oyuncuya gitmez
            foreach (var d in Directory.GetDirectories(klasor, "*_DoNotShip")) Directory.Delete(d, true);
        }
        File.WriteAllText(Path.Combine(klasor, test ? "derleme_raporu_test.txt" : "derleme_raporu.txt"), ozet);
        return ozet;
    }

    static void Kopyala(string kaynak, string hedef) { if (File.Exists(kaynak)) File.Copy(kaynak, hedef, true); }
}
