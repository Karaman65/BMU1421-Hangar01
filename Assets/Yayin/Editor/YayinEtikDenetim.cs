using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Hafta 14 · Etik sınır denetimi (GDD §9.3, §17): derlemeye giren 8 sahne ve projedeki bütün prefab'lar taranır.
// Her nesnenin adı, mesh'i, malzemesi, dokusu, sprite'ı ve ekrandaki yazısı kelimelere ayrılır;
// insan figürü, gerçek bayrak/arma/siyasi sembol ve sivil hedef çağrıştıran kelimeler aranır.
// Eşleşme "kesin ihlal" demek değildir: her eşleşme rapora yazılır ve elle incelenir.
// Menü: Hangar 01 > Yayin > Etik Sinir Denetimi · Komut satırı: -executeMethod YayinEtikDenetim.Batch -cikti <klasör>
public static class YayinEtikDenetim
{
    static readonly Dictionary<string, string[]> Kurallar = new Dictionary<string, string[]>
    {
        ["insan figürü"] = new[] { "insan", "human", "person", "people", "kisi", "pilot", "asker", "soldier", "crew", "murettebat", "figur", "karakter", "character", "adam", "kadin", "woman", "man", "men", "cocuk", "child", "yolcu", "passenger", "mankin", "mannequin", "ragdoll", "humanoid", "head", "kafa" },
        ["bayrak / arma / sembol"] = new[] { "bayrak", "flag", "arma", "emblem", "insignia", "roundel", "kokart", "cockade", "sembol", "symbol", "swastika", "gamali", "hilal", "crescent", "yildiz", "star", "logo", "nisan" },
        ["sivil hedef"] = new[] { "sivil", "civil", "civilian", "hastane", "hospital", "okul", "school", "cami", "mosque", "kilise", "church", "konut", "house", "ev", "mahalle", "village", "koylu", "pazar", "market" },
    };

    [MenuItem("Hangar 01/Yayin/Etik Sinir Denetimi")]
    public static void Menu()
    {
        string klasor = Path.GetFullPath("YayinChecks");
        var r = Denetle(klasor);
        EditorUtility.DisplayDialog("Etik sınır denetimi", r.Split('\n')[0] + "\n\nAyrıntı: " + Path.Combine(klasor, "etik_denetim.txt"), "Tamam");
    }

    public static void Batch()
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-cikti");
        string klasor = i >= 0 && i + 1 < args.Length ? args[i + 1] : Path.GetFullPath("YayinChecks");
        Debug.Log(Denetle(klasor));
        EditorApplication.Exit(0);
    }

    static IEnumerable<string> Kelimeler(string s)
    {
        if (string.IsNullOrEmpty(s)) yield break;
        s = Regex.Replace(s, "<[^>]+>", " ");                                  // zengin metin etiketleri
        s = Regex.Replace(s, "([a-zçğıöşü])([A-ZÇĞİÖŞÜ])", "$1 $2");             // CamelCase
        foreach (var p in Regex.Split(s, "[^A-Za-zÇĞİÖŞÜçğıöşü]+"))
        {
            if (p.Length < 2) continue;
            var k = p.Replace('İ', 'i').Replace('I', 'ı').ToLowerInvariant();
            yield return k.Replace('ı', 'i').Replace('ç', 'c').Replace('ğ', 'g').Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
        }
    }

    static IEnumerable<(string kural, string kelime)> Eslesmeler(string metin)
    {
        foreach (var k in Kelimeler(metin))
            foreach (var kural in Kurallar)
                foreach (var a in kural.Value)
                    if (k == a || (a.Length >= 5 && k.StartsWith(a))) yield return (kural.Key, k);
    }

    public static string Denetle(string klasor)
    {
        Directory.CreateDirectory(klasor);
        var bulgular = new List<string>(); int nesne = 0, sahne = 0, prefab = 0;
        var acik = EditorSceneManager.GetActiveScene().path;

        void Tara(GameObject kok, string kaynak)
        {
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                nesne++;
                var go = t.gameObject; string yol = YolAdi(t);
                var parcalar = new List<(string ne, string deger)> { ("ad", go.name) };
                var mf = go.GetComponent<MeshFilter>(); if (mf != null && mf.sharedMesh != null) parcalar.Add(("mesh", mf.sharedMesh.name));
                var smr = go.GetComponent<SkinnedMeshRenderer>(); if (smr != null) parcalar.Add(("iskeletli mesh", smr.sharedMesh != null ? smr.sharedMesh.name : "?"));
                var rend = go.GetComponent<Renderer>();
                if (rend != null) foreach (var m in rend.sharedMaterials.Where(m => m != null))
                {
                    parcalar.Add(("malzeme", m.name));
                    if (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null) parcalar.Add(("doku", m.GetTexture("_BaseMap").name));
                    else if (m.HasProperty("_MainTex") && m.mainTexture != null) parcalar.Add(("doku", m.mainTexture.name));
                }
                var img = go.GetComponent<Image>(); if (img != null && img.sprite != null) parcalar.Add(("sprite", img.sprite.name));
                var raw = go.GetComponent<RawImage>(); if (raw != null && raw.texture != null) parcalar.Add(("doku", raw.texture.name));
                var sr = go.GetComponent<SpriteRenderer>(); if (sr != null && sr.sprite != null) parcalar.Add(("sprite", sr.sprite.name));
                var txt = go.GetComponent<Text>(); if (txt != null) parcalar.Add(("yazı", txt.text));
                var an = go.GetComponent<Animator>(); if (an != null && an.avatar != null && an.avatar.isHuman) bulgular.Add($"insan figürü · {kaynak} · {yol} · insansı (humanoid) avatar");
                foreach (var (ne, deger) in parcalar)
                    foreach (var (kural, kelime) in Eslesmeler(deger).Distinct())
                        bulgular.Add($"{kural} · {kaynak} · {yol} · {ne}: '{Kisa(deger)}' → '{kelime}'");
            }
        }

        foreach (var yol in YayinDerleme.Sahneler)
        {
            var s = EditorSceneManager.OpenScene(yol, OpenSceneMode.Single); sahne++;
            foreach (var kok in s.GetRootGameObjects()) Tara(kok, Path.GetFileNameWithoutExtension(yol));
        }
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            var p = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(p); if (go == null) continue;
            prefab++; Tara(go, p);
        }
        if (!string.IsNullOrEmpty(acik) && File.Exists(acik)) EditorSceneManager.OpenScene(acik, OpenSceneMode.Single);

        var tekil = bulgular.Distinct().ToList();
        var sb = new StringBuilder();
        sb.AppendLine($"Etik sınır denetimi · {DateTime.Now:yyyy-MM-dd HH:mm} · {sahne} sahne, {prefab} prefab, {nesne} nesne tarandı · {tekil.Count} eşleşme (elle incelenecek)");
        foreach (var kural in Kurallar.Keys) sb.AppendLine($"  {kural}: {tekil.Count(b => b.StartsWith(kural))}");
        sb.AppendLine("Aranan kelimeler: " + string.Join(" | ", Kurallar.Select(k => k.Key + ": " + string.Join(", ", k.Value))));
        sb.AppendLine();
        foreach (var b in tekil.OrderBy(x => x)) sb.AppendLine(b);
        File.WriteAllText(Path.Combine(klasor, "etik_denetim.txt"), sb.ToString());
        return sb.ToString();
    }

    static string YolAdi(Transform t) { var p = new List<string>(); for (var x = t; x != null; x = x.parent) p.Insert(0, x.name); return string.Join("/", p); }
    static string Kisa(string s) { s = s.Replace("\n", " "); return s.Length > 70 ? s.Substring(0, 70) + "…" : s; }
}
