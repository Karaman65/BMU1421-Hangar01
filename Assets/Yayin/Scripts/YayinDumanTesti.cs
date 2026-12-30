#if SORTI_TESTI
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Derleme duman testi: yalnız SORTI_TESTI tanımıyla derlenen TEST derlemesinde vardır; oyuncuya giden yayın derlemesinde yoktur.
// Çalıştırma: NUD36.exe -sortiTesti <klasör>
// Kapaktan her bölümü düğmeyle açar, birkaç saniye oynatır, Esc ile kapağa döner; Bölüm 4'ü sonuna kadar çalıştırır;
// en sonda kapaktaki ÇIKIŞ düğmesine basar. Hata kaydı, kare süreleri ve ekran görüntüleri klasöre yazılır.
public sealed class YayinDumanTesti : MonoBehaviour
{
    string klasor; int hata; readonly List<string> satirlar = new List<string>(); readonly List<string> kayitHatalari = new List<string>();

    public static void Baslat(GameObject go)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-sortiTesti");
        if (i < 0) return;
        var t = go.AddComponent<YayinDumanTesti>();
        t.klasor = i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : Path.Combine(Application.persistentDataPath, "SortiTesti");
        Directory.CreateDirectory(t.klasor);
        Application.runInBackground = true;                                         // pencere odakta olmasa da test sürsün
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        AudioListener.volume = 0;                                                    // test sessiz çalışır
        Application.logMessageReceived += t.Kayit;
        t.StartCoroutine(t.Calistir());
    }

    void Kayit(string mesaj, string iz, LogType tur)
    {
        if (tur == LogType.Error || tur == LogType.Exception || tur == LogType.Assert)
            kayitHatalari.Add($"[{SceneManager.GetActiveScene().name}] {tur}: {mesaj.Split('\n')[0]}");
    }

    void Yaz(bool tamam, string metin) { if (!tamam) hata++; satirlar.Add((tamam ? "PASS: " : "FAIL: ") + metin); File.WriteAllLines(Path.Combine(klasor, "sonuc.txt"), satirlar); }

    IEnumerator Foto(string ad) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(klasor, ad + ".png")); yield return null; yield return null; }

    static IEnumerator EscBas()
    {
        var k = Keyboard.current; if (k == null) yield break;
        InputSystem.QueueStateEvent(k, new KeyboardState(Key.Escape)); yield return null;
        InputSystem.QueueStateEvent(k, new KeyboardState()); yield return null;
    }

    static string Aktif => SceneManager.GetActiveScene().path;

    IEnumerator Bekle(System.Func<bool> kosul, float sn) { float t0 = Time.realtimeSinceStartup; while (!kosul() && Time.realtimeSinceStartup - t0 < sn) yield return null; }

    IEnumerator Calistir()
    {
        yield return Bekle(() => FindFirstObjectByType<HangarAnaMenu>() != null && YayinKatmani.Ornek.SurumYazisi != null, 15);
        var menu = FindFirstObjectByType<HangarAnaMenu>();
        var y = YayinKatmani.Ornek;
        Yaz(menu != null && Aktif == HangarAnaMenu.MenuScene, $"derleme açılınca kapak geliyor ({Aktif}); derlemedeki sahne sayısı {SceneManager.sceneCountInBuildSettings} (kapak + 7 bölüm); ekran {Screen.width}×{Screen.height}");
        Yaz(Application.version == YayinKatmani.Surum && y.SurumYazisi.text.Contains(YayinKatmani.Surum), $"kapakta sürüm yazıyor: '{y.SurumYazisi.text}'");
        yield return Foto("00_kapak");

        y.KunyeDugmesi.onClick.Invoke(); yield return null; yield return null;
        bool kunyeAcik = y.KunyePaneli.activeSelf; string km = y.KunyeMetni.text;
        yield return Foto("01_kunye");
        yield return EscBas(); yield return null;
        Yaz(kunyeAcik && km.Contains("Lisans") && km.Contains("Yapımcı") && !y.KunyePaneli.activeSelf, $"KÜNYE ekranı açılıyor ({km.Split('\n').Length} satır), Esc ile kapanıyor");

        string[] yollar = { HangarAnaMenu.Level1, HangarAnaMenu.Level2, Rota7Menu.ScenePath, Bolum4Menu.ScenePath, Bolum5Menu.ScenePath, Bolum6Menu.ScenePath, Bolum7Menu.ScenePath };
        for (int b = 1; b <= 7; b++)
        {
            int hata0 = kayitHatalari.Count;
            yield return BolumAc(b, yollar[b - 1]);
            bool acildi = Aktif == yollar[b - 1];
            var kareler = new List<float>(); float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 8) { kareler.Add(Time.unscaledDeltaTime * 1000); yield return null; }
            yield return Foto($"1{b}_bolum{b}");
            bool kapak = false, duraklat = false;
            if (acildi)
            {
                yield return EscBas(); yield return null;
                var d = FindFirstObjectByType<Bolum6Duraklat>();
                if (d != null) { duraklat = d.Acik; yield return Foto($"1{b}_bolum{b}_esc"); d.AnaMenu_.onClick.Invoke(); }
                yield return Bekle(() => Aktif == HangarAnaMenu.MenuScene && FindFirstObjectByType<HangarAnaMenu>() != null, 15);
                kapak = Aktif == HangarAnaMenu.MenuScene;
            }
            var yeniHata = kayitHatalari.Skip(hata0).ToList();
            kareler.Sort(); float ort = kareler.Count > 0 ? kareler.Average() : 0, enKotu = kareler.Count > 0 ? kareler[kareler.Count - 1] : 0;
            Yaz(acildi && kapak && yeniHata.Count == 0 && (b < 6 || duraklat),
                $"Bölüm {b} kapaktan açıldı, 8 sn oynadı (kare ort {ort:0.0} ms, en kötü {enKotu:0} ms), hata kaydı {yeniHata.Count}; Esc → " + (b >= 6 ? $"duraklatma menüsü{(duraklat ? "" : " AÇILMADI")} → ANA MENÜ → " : "") + (kapak ? "kapak" : "KAPAĞA DÖNMEDİ") +
                (yeniHata.Count > 0 ? " | " + string.Join(" | ", yeniHata.Take(3)) : ""));
        }

        // Bir bölüm baştan sona: Bölüm 4 (60 sn yolculuk) görev sonu ekranına kadar
        {
            int hata0 = kayitHatalari.Count;
            yield return BolumAc(4, Bolum4Menu.ScenePath);
            var g = FindFirstObjectByType<Bolum4Gorev>();
            var kareler = new List<float>(); float t0 = Time.realtimeSinceStartup;
            while (g != null && !g.Bitti && Time.realtimeSinceStartup - t0 < 240) { kareler.Add(Time.unscaledDeltaTime * 1000); yield return null; }
            float sure = Time.realtimeSinceStartup - t0;
            yield return new WaitForSecondsRealtime(2);
            yield return Foto("20_bolum4_sonu");
            var yeniHata = kayitHatalari.Skip(hata0).ToList();
            kareler.Sort(); float p99 = kareler.Count > 0 ? kareler[(int)(kareler.Count * .99f)] : 0, enKotu = kareler.Count > 0 ? kareler[kareler.Count - 1] : 0;
            int donma = kareler.Count(k => k > 500);
            Yaz(g != null && g.Bitti && yeniHata.Count == 0 && donma == 0,
                $"Bölüm 4 baştan sona çalıştı: {sure:0} sn, görev sonu '{(g != null ? g.Neden : "-")}' (uçağa kimse dokunmadı); {kareler.Count} kare, %99 {p99:0.0} ms, en kötü {enKotu:0} ms, 0,5 sn'yi aşan donma {donma}; hata kaydı {yeniHata.Count}" +
                (yeniHata.Count > 0 ? " | " + string.Join(" | ", yeniHata.Take(3)) : ""));
            yield return EscBas();
            yield return Bekle(() => Aktif == HangarAnaMenu.MenuScene && FindFirstObjectByType<HangarAnaMenu>() != null, 15);
        }

        menu = FindFirstObjectByType<HangarAnaMenu>();
        Yaz(kayitHatalari.Count == 0, $"bütün test boyunca hata kaydı: {kayitHatalari.Count}" + (kayitHatalari.Count > 0 ? " | " + string.Join(" | ", kayitHatalari.Distinct().Take(5)) : ""));
        Yaz(hata == 0, $"TOPLAM: {hata} hata");
        File.WriteAllText(Path.Combine(klasor, "cikis_istendi.txt"), "kapaktaki ÇIKIŞ düğmesine basıldı");
        if (menu != null) menu.cikis.onClick.Invoke();
        else Application.Quit(3);
    }

    IEnumerator BolumAc(int b, string yol)
    {
        yield return Bekle(() => FindFirstObjectByType<HangarAnaMenu>() != null, 10);
        var menu = FindFirstObjectByType<HangarAnaMenu>(); if (menu == null) yield break;
        menu.bolumSec.onClick.Invoke(); yield return null;
        Button d = b == 1 ? menu.bolum1 : b == 2 ? menu.bolum2 : menu.bolum2.transform.parent.Find("Level" + b)?.GetComponent<Button>();
        if (d == null) yield break;
        d.onClick.Invoke();
        yield return Bekle(() => Aktif == yol, 30);
        yield return null; yield return null;
        if (b == 7) // Bölüm 7 uçuş başında kayıt onamı sorar: test "KAYDETME" der
        {
            yield return Bekle(() => FindFirstObjectByType<Bolum7Onam>() != null && FindFirstObjectByType<Bolum7Onam>().Ret != null, 10);
            var o = FindFirstObjectByType<Bolum7Onam>(); if (o != null && o.Ret != null) o.Ret.onClick.Invoke();
        }
    }
}
#endif
