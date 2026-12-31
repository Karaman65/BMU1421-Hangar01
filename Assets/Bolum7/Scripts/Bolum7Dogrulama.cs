using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölüm 7 · Denge otomatik Play kontrolü (yalnız Editor batch testinde oluşturulur, sahnede yoktur).
// Kara kutu ve kayıt dosyası testte Bolum7Checks/ altına yazılır: oyuncunun gerçek kayıtlarına karışmaz.
public sealed class Bolum7Dogrulama : MonoBehaviour
{
    public static string Klasor = "Bolum7Checks";
    readonly StringBuilder log = new StringBuilder();
    int hata; float muzik0, efekt0, sarsinti0; string gercekKayit;

    void Awake() { DontDestroyOnLoad(gameObject); Directory.CreateDirectory(Klasor); }
    void Start()
    {
        gercekKayit = GercekKayit();
        muzik0 = Bolum6Ayarlar.Muzik; efekt0 = Bolum6Ayarlar.Efekt; sarsinti0 = Bolum6Ayarlar.Sarsinti;
        foreach (var d in new[] { "KaraKutu", "Kayit" }) { var p = Path.Combine(Klasor, d); if (Directory.Exists(p)) Directory.Delete(p, true); }
        Bolum7KaraKutu.Klasor = Path.GetFullPath(Path.Combine(Klasor, "KaraKutu"));
        Bolum7KayitDosyasi.Klasor = Path.GetFullPath(Path.Combine(Klasor, "Kayit"));
        StartCoroutine(Calistir());
    }

    void Yaz(bool ok, string s) { if (!ok) hata++; log.AppendLine((ok ? "PASS: " : "FAIL: ") + s); File.WriteAllText(Klasor + "/result.txt", log.ToString()); Debug.Log("[Bolum7Dogrulama] " + (ok ? "PASS " : "FAIL ") + s); }

    static Bolum5Gorev G => FindFirstObjectByType<Bolum5Gorev>();

    IEnumerator Yukle(string yol)
    {
        SceneManager.LoadScene(yol); yield return null; yield return null;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = Camera.main; c.planeDistance = .5f; }
        yield return null;
    }

    void Foto(string ad)
    {
        var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24); var onceki = cam.targetTexture;
        cam.targetTexture = rt; cam.Render(); cam.targetTexture = onceki;
        RenderTexture.active = rt; var t = new Texture2D(1600, 900, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); t.Apply(); RenderTexture.active = null;
        File.WriteAllBytes($"{Klasor}/{ad}.png", t.EncodeToPNG()); Destroy(t); rt.Release(); Destroy(rt);
    }

    static void Yerles(Bolum5Gorev g, Vector3 p, Vector3 ileri)
    {
        var rb = g.ucak.govde; rb.isKinematic = true;
        ileri = Vector3.ProjectOnPlane(ileri, Vector3.up); if (ileri.sqrMagnitude < .01f) ileri = Vector3.forward;
        rb.transform.SetPositionAndRotation(p, Quaternion.LookRotation(ileri.normalized));
    }
    static void Atis(Bolum5Gorev g) => typeof(Rota5KanatSilahlari).GetMethod("Ates", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(g.cephane.silah, null);

    IEnumerator Calistir()
    {
        Time.timeScale = 1;
        // ---------- 3 · Önce ne kaydedildiği söylenir; oyuncu kaydı kapatabilir
        yield return Yukle(Bolum7Menu.ScenePath);
        var g = G; var hud = FindFirstObjectByType<Bolum5HUD>(); yield return null;
        var kk = g.GetComponent<Bolum7KaraKutu>();
        Yaz(g.denge && g.kokpit && kk != null && g.Havuz != null && g.GetComponent<Bolum7Performans>() != null && g.dengeVerisi != null, $"Bölüm 7 ayrı sahne ({SceneManager.GetActiveScene().path}): kara kutu, havuz, profil, denge verisi ({UnityEditorYolu(g.dengeVerisi)})");
        string menu = File.ReadAllText("Assets/Generated/MainMenu/MainMenu.unity");
        string guid7 = Regex.Match(File.ReadAllText("Assets/Bolum7/Scripts/Bolum7Menu.cs.meta"), @"guid: (\w+)").Groups[1].Value;
        Yaz(menu.Contains(guid7) && Application.CanStreamedLevelBeLoaded(Bolum7Menu.ScenePath) && Application.CanStreamedLevelBeLoaded(Bolum6Menu.ScenePath), "ana menüde \"07 DENGE\" girişi, sahne derleme listesinde");
        string guidDosyasi = Path.Combine(Klasor, "sahne_guid.txt");
        if (File.Exists(guidDosyasi))
        {
            var satir = File.ReadAllLines(guidDosyasi).Where(x => x.Length > 0).Select(x => x.Split(';')).ToArray();
            var yanlis = satir.Where(x => x[1] != x[3] || x[4] != x[3]).Select(x => $"{Path.GetFileNameWithoutExtension(x[0])} liste {x[1].Substring(0, Math.Min(6, x[1].Length))}/disk {x[4].Substring(0, Math.Min(6, x[4].Length))} ≠ meta {x[3].Substring(0, Math.Min(6, x[3].Length))}").ToArray();
            Yaz(satir.Length == 4 && yanlis.Length == 0, yanlis.Length == 0 ? "derleme listesindeki 4 sahnenin GUID'i .meta dosyalarıyla aynı (H-01, H-04)" : "derleme listesinde eski GUID: " + string.Join(" | ", yanlis));
        }
        var onamYazi = hud.Onam != null ? string.Join(" ", hud.GetComponentsInChildren<Text>(true).Where(t => t.transform.IsChildOf(hud.transform) && t.GetComponentInParent<Bolum7Onam>() != null && t.gameObject.activeInHierarchy).Select(t => t.text)) : "";
        Yaz(hud.Onam != null && hud.Onam.Acik && Time.timeScale == 0 && !kk.Kaydediyor && !Directory.Exists(Bolum7KaraKutu.Klasor) && onamYazi.Contains("kaydedilir"),
            "kayıt başlamadan oyuncuya ne kaydedildiği söyleniyor; karar verilene kadar oyun duruyor ve hiçbir şey yazılmıyor");
        string onamMd = File.ReadAllText("Assets/Bolum7/Denge/OyunTesti/ONAM.md"); bool onamSigiyor = OnamSigiyor(hud.Onam, out string onamRapor);
        bool soz = new[] { "Kara kutu dosyasına ad, e-posta ya da cihaz adı yazılmaz; dosya yalnız bu bilgisayarda durur.", "Unity motoru kendi teknik istatistiğini ayrıca toplar, onda bilgisayar adı geçebilir." }.All(c => onamYazi.Contains(c) && onamMd.Contains(c));
        Yaz(soz && !Regex.IsMatch(onamYazi + onamMd, "cihaz adı kaydedilmez|cihaz adın") && onamSigiyor, "onam ekranı ve ONAM.md yalnız kara kutu dosyası için söz veriyor, Unity'nin ayrı istatistiğini söylüyor; " + onamRapor);
        Foto("01_onam");
        hud.Onam.Ret.onClick.Invoke(); yield return null;
        float t0 = Time.time; while (Time.time - t0 < 3) { Atis(g); yield return null; }
        Yaz(!kk.Kaydediyor && (!Directory.Exists(Bolum7KaraKutu.Klasor) || Directory.GetFiles(Bolum7KaraKutu.Klasor, "*.csv").Length == 0) && Time.timeScale == 1 && !Bolum7KayitDosyasi.Yukle().olayKaydi,
            "oyuncu \"KAYDETME\" deyince kayıt kapalı: 3 sn uçuşta hiçbir dosya yazılmadı, tercih kayıt dosyasında");
        string kimlik1 = kk.OturumKimligi;

        // ---------- 1-2 · İzin verilince her olay zaman ve konumla yazılır; kimlik rastgele, kişisel bilgi yok
        yield return Yukle(Bolum7Menu.ScenePath); g = G; hud = FindFirstObjectByType<Bolum5HUD>(); yield return null; kk = g.GetComponent<Bolum7KaraKutu>();
        hud.Onam.Izin.onClick.Invoke(); yield return null;
        Yaz(kk.Kaydediyor && File.Exists(kk.Dosya) && Regex.IsMatch(kk.OturumKimligi, "^[0-9a-f]{6}$") && kk.OturumKimligi != kimlik1, $"\"KAYDA İZİN VER\" ile kayıt başladı: {Path.GetFileName(kk.Dosya)} (önceki uçuşun kimliği {kimlik1}, bu uçuşun {kk.OturumKimligi})");
        foreach (var u in g.Ucaklar) if (u != null) u.hasar = 0;
        // Koya geç; avcılar oyuncuyu vursun
        Vector3 bekle = g.FiloMerkezi + new Vector3(250, 150, 0);
        // (denge değerleriyle avcı bilerek çok az vurur; burada kaydı sınamak için isabetli ateş ettirilir, sonra denge değerlerine dönülür)
        foreach (var u in g.Ucaklar) if (u != null) { u.hasar = 2; u.atisAraligi = .3f; u.sacilma = 1; }
        t0 = Time.time; while (Time.time - t0 < 45 && g.ucak.saglik.Can > 92) { Yerles(g, bekle, Vector3.forward); yield return null; }
        foreach (var u in g.Ucaklar) if (u != null) { u.hasar = 0; u.atisAraligi = g.dengeVerisi.avciAtisAraligi; u.sacilma = g.dengeVerisi.avciSacilma; }
        // Kilitle ve bombala: bomba + hedef olayı
        Bolum5Gemi gemi = null; Time.timeScale = 6; t0 = Time.time;
        while (gemi == null && Time.time - t0 < 120) { Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); foreach (var u in g.Ucaklar) if (u != null) u.hasar = 0; gemi = g.Gemiler.Where(x => x != null && x.Hal == Bolum5Gemi.Durum.Yaklasiyor && x.KiyiyaKalan > 350).OrderBy(x => x.KiyiyaKalan).FirstOrDefault(); yield return null; }
        Time.timeScale = 1;
        if (gemi != null)
        {
            Vector3 f = gemi.transform.forward; Vector3 nokta() => gemi.transform.position - f * 330 + Vector3.up * 140;
            float kt = Time.time; while (g.Kilit.Kilitli != gemi && Time.time - kt < 6) { Yerles(g, nokta(), f); yield return null; }
            g.yuk.Birak(out var bomba); float bt = Time.time; while ((bomba != null || Time.time - bt < 1) && Time.time - bt < 14) { Yerles(g, nokta(), f); yield return null; }
            yield return new WaitForSeconds(1f);
        }
        // ---------- 8-9-10 · En kalabalık an: profil, havuz, kare bütçesi
        var hv = g.Havuz; var perf = g.GetComponent<Bolum7Performans>();
        Time.timeScale = 6; t0 = Time.time;
        while (g.AktifGemi < 4 && Time.time - t0 < 60) { Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); yield return null; }
        t0 = Time.time; while (g.KarayaCikan < 3 && Time.time - t0 < 160) { Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); yield return null; }
        Time.timeScale = 1;
        int dY0 = hv.DusmanYaratilan, dA0 = hv.DusmanAlinan, oY0 = hv.OyuncuYaratilan, oA0 = hv.OyuncuAlinan;
        var kalabalik = g.FiloMerkezi + new Vector3(0, 120, -120);
        foreach (var u in g.Ucaklar) if (u != null) { u.hasar = 0; u.transform.position = kalabalik + new Vector3(UnityEngine.Random.Range(-200, 200), 30, 300); }
        perf.Gorunur = true;
        string raw = Path.GetFullPath(Path.Combine(Klasor, "profil_kartal_koyu"));
        Profiler.logFile = raw; Profiler.enableBinaryLog = true; Profiler.enabled = true;
        var kareler = new System.Collections.Generic.List<float>(); var isler = new System.Collections.Generic.Dictionary<string, float>();
        t0 = Time.time; int kare = 0; float tetik = 0, aralik = 1f / Mathf.Max(1, g.cephane.silah.saniyedeMermi);
        while (Time.time - t0 < 6)
        {
            Yerles(g, kalabalik, Vector3.forward); for (tetik += Time.deltaTime; tetik >= aralik; tetik -= aralik) Atis(g); kare++;
            if (kare > 20) { kareler.Add(perf.KareMs); foreach (var i in perf.IsSureleri()) isler[i.ad] = (isler.TryGetValue(i.ad, out var v) ? v : 0) + i.ms; }
            if (kare == 120) Foto("03_profil_kalabalik_an");
            yield return null;
        }
        Profiler.enabled = false; Profiler.enableBinaryLog = false; Profiler.logFile = "";
        kareler.Sort(); float ort = kareler.Average(), p95 = kareler[(int)(kareler.Count * .95f)], enKotu = kareler[kareler.Count - 1];
        var siralama = isler.OrderByDescending(x => x.Value).Select(x => (x.Key, ms: x.Value / Mathf.Max(1, kareler.Count))).ToList();
        string profil = $"Bölüm 7 · Kartal Koyu en kalabalık an (koyda {g.AktifGemi} gemi, karada {g.KarayaCikan} tank, {g.Ucaklar.Count(x => x != null && x.Canli)} avcı, oyuncu sürekli ateşte ({g.cephane.silah.saniyedeMermi:0} mermi/sn), {kareler.Count} kare)\n" +
                        $"kare süresi: ortalama {ort:0.00} ms · %95 {p95:0.00} ms · en kötü {enKotu:0.00} ms · bütçe 16,6 / 33,3 ms\n" +
                        "işler (kare başına ortalama): " + string.Join(" · ", siralama.Select(x => $"{x.Key} {x.ms:0.00} ms")) + "\n" +
                        $"çizim çağrısı {perf.CizimCagrisi}, toplu çizim {perf.TopluCizim}, GC {perf.GcBayt / 1024f:0.0} KB/kare\nprofil dosyası: {Path.GetFileName(raw)}.raw (Unity Profiler → Load)\nölçüm: otomatik test, Unity Editor batch modu, bu bilgisayar";
        File.WriteAllText(Path.Combine(Klasor, "profil.txt"), profil);
        Yaz(File.Exists(raw + ".raw") && siralama.Count > 0 && kareler.Count > 50, $"profil kaydı alındı ({Path.GetFileName(raw)}.raw); en pahalı iş: {siralama.First().Key} {siralama.First().ms:0.00} ms; kare ortalama {ort:0.00} ms");
        Yaz(p95 <= Bolum7Performans.Butce30, $"en kalabalık anda kare süresi hedefin altında: %95'lik kare {p95:0.00} ms (60 kare bütçesi 16,6 ms: {(p95 <= Bolum7Performans.Butce60 ? "altında" : "üstünde")}; 30 kare bütçesi 33,3 ms: altında), en kötü kare {enKotu:0.00} ms");
        int dYeni = hv.DusmanYaratilan - dY0, dKul = hv.DusmanAlinan - dA0, oYeni = hv.OyuncuYaratilan - oY0, oKul = hv.OyuncuAlinan - oA0;
        int sahnedeMermi = FindObjectsByType<Rota5OyuncuMermisi>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        Yaz(oKul >= 60 && oYeni <= 5 && sahnedeMermi <= hv.OyuncuYaratilan && hv.PatlamaAlinan >= 1 && hv.PatlamaYaratilan <= hv.patlamaOnden + 2,
            $"mermiler havuzdan: oyuncu {oKul} atış, yeni yaratılan {oYeni} (havuzda toplam {hv.OyuncuYaratilan}, sahnedeki mermi nesnesi {sahnedeMermi}); düşman {dKul} atış, yeni {dYeni}; patlama {hv.PatlamaAlinan} kez alındı, {hv.PatlamaYaratilan} nesne");
        bool kagitYerinde = Bolum6Dogrulama.DalisKagidiYerinde(hud, Camera.main, out string kagitRapor);
        Yaz(kagitYerinde && GameObject.Find("Bolum7Performans") != null, "F3 grafiği açıkken " + kagitRapor);
        perf.Gorunur = false;

        // ---------- Bölüm sonu: kalan gemileri durdur, kazan
        g.toplamGemi = g.GelenGemi; Time.timeScale = 4; t0 = Time.time;
        while (!g.Bitti && Time.time - t0 < 60) { Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); foreach (var gm in g.Gemiler.ToArray()) if (gm != null && gm.Canli) gm.BombaIsabeti(); yield return null; }
        Time.timeScale = 1; yield return null; yield return new WaitForSeconds(.3f);
        var satirlar = File.ReadAllLines(kk.Dosya);
        var veri = satirlar.Where(s => !s.StartsWith("#") && !s.StartsWith("t;") && s.Length > 0).ToArray();
        var turler = veri.Select(s => s.Split(';')[1]).Distinct().ToArray();
        bool bicim = veri.All(s => { var p = s.Split(';'); return p.Length >= 5 && float.TryParse(p[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _) && float.TryParse(p[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _) && float.TryParse(p[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _); });
        Yaz(g.Kazandi && new[] { "kalkis", "vuruldu", "bomba", "hedef", "bolum_sonu" }.All(turler.Contains) && bicim,
            $"olay kaydı: {veri.Length} satır, türler {string.Join(", ", turler)}; her satırda zaman ve konum (x, z). Örnek: {string.Join(" | ", veri.Take(3))} … {veri.Last()}");
        string tum = File.ReadAllText(kk.Dosya);
        string[] kisisel = { Environment.UserName, Environment.MachineName, SystemInfo.deviceName, Environment.UserDomainName };
        Yaz(kisisel.Where(x => !string.IsNullOrEmpty(x) && x.Length >= 3).All(x => tum.IndexOf(x, StringComparison.OrdinalIgnoreCase) < 0) && !tum.Contains("@"),
            $"kayıtta ad, e-posta ya da cihaz adı yok (kullanıcı adı, bilgisayar adı ve cihaz adı aranıp bulunamadı); oturum kimliği rastgele: {kk.OturumKimligi}");
        File.Copy(kk.Dosya, Path.Combine(Klasor, "ornek_oturum.csv"), true);
        Foto("04_gorev_tamam_itibar");

        // ---------- 6-7 · Denge verisi: itibar eşiği ve avcı saldırganlığı veriden okunuyor
        var d = g.dengeVerisi;
        Yaz(d != null && g.Ucaklar.Where(u => u != null).All(u => Mathf.Approximately(u.atisAraligi, d.avciAtisAraligi) && Mathf.Approximately(u.sacilma, d.avciSacilma)) && hud.istatistik.text.Contains($"Kartal Nişanı ({d.nisanEsigi})") && g.ItibarPuani > 0,
            $"denge verisi oyuna uygulanıyor: avcı ateş aralığı {d.avciAtisAraligi} sn, saçılma {d.avciSacilma}°, aynı anda {d.ayniAndaAvci}; nişan eşiği {d.nisanEsigi}; bu uçuşun itibarı {g.ItibarPuani}");

        // ---------- 12 · Kayıt dosyası: sürüm numaralı, kapatılıp açılınca geri gelir
        string kayit = File.ReadAllText(Bolum7KayitDosyasi.Yol);
        int itibar = Bolum7KayitDosyasi.Yukle().itibar;
        Bolum7KayitDosyasi.BellegiBosalt();
        var yeniden = Bolum7KayitDosyasi.Yukle(true);
        Yaz(kayit.Contains("\"surum\": 2") && yeniden.itibar == itibar && itibar > 0 && yeniden.tamamlananBolumler.Contains(7) && File.Exists(Bolum7KayitDosyasi.Yol + ".bak"),
            $"ilerleme kayit.json'da (sürüm 2, itibar {itibar}, tamamlanan {string.Join(",", yeniden.tamamlananBolumler)}); bellek boşaltılıp diskten okununca aynı; önceki kayıt .bak olarak duruyor");
        yield return Yukle(HangarAnaMenu.MenuScene); yield return null; yield return null;
        var menuYazi = FindObjectsByType<Text>(FindObjectsSortMode.None).Select(x => x.text).FirstOrDefault(x => x.Contains("İTİBAR:"));
        Yaz(menuYazi != null && menuYazi.Contains($"İTİBAR: {itibar}") && FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(b => b.name == "Level7"), $"ana menü (yeni açılış) ilerlemeyi kayıttan okuyor: '{menuYazi}'");
        Foto("05_ana_menu");
        // Eski sürüm, bozuk ve kayıp dosya
        File.WriteAllText(Bolum7KayitDosyasi.Yol, "{\"surum\": 1, \"itibar\": 300}"); Bolum7KayitDosyasi.BellegiBosalt();
        var v1 = Bolum7KayitDosyasi.Yukle(true); string d1 = Bolum7KayitDosyasi.SonDurum;
        Bolum7KayitDosyasi.Kaydet(v1);                                   // yükseltilmiş hâli kaydet (itibar 300)
        v1.itibar = 450; Bolum7KayitDosyasi.Kaydet(v1); v1.itibar = 300;  // sonraki kayıt: ana 450, yedek 300
        File.WriteAllText(Bolum7KayitDosyasi.Yol, "{\"surum\": 2, \"itib"); Bolum7KayitDosyasi.BellegiBosalt();
        var bozuk = Bolum7KayitDosyasi.Yukle(true); string d2 = Bolum7KayitDosyasi.SonDurum;
        File.Delete(Bolum7KayitDosyasi.Yol); File.Delete(Bolum7KayitDosyasi.Yol + ".bak"); Bolum7KayitDosyasi.BellegiBosalt();
        var yok = Bolum7KayitDosyasi.Yukle(true); string d3 = Bolum7KayitDosyasi.SonDurum;
        Yaz(v1.itibar == 300 && v1.surum == 2 && v1.acilanBolumler.Count > 0 && d1.Contains("yükseltildi") && d2.Contains("yedekten") && bozuk.itibar == 300 && yok.itibar == 0 && yok.acilanBolumler.Contains(1) && d3 == "yeni kayıt",
            $"sürüm 1 dosyası açıldı ({d1}, itibar {v1.itibar}); yarım yazılmış dosya ({d2}: son sağlam kayıt, itibar {bozuk.itibar}); dosya silinince oyun baştan açılıyor ({d3}, bölüm 1 açık)");

        // ---------- 5 · Vurulma yerleri haritada: noktalar ve ısı haritası
        File.Copy(Path.Combine(Klasor, "ornek_oturum.csv"), Path.Combine(Bolum7KaraKutu.Klasor, "oturum_" + kk.OturumKimligi + ".csv"), true);
        yield return Yukle(Bolum7Menu.ScenePath); g = G; hud = FindFirstObjectByType<Bolum5HUD>(); yield return null;
        hud.Onam.Ret.onClick.Invoke(); yield return null;
        var dur = hud.Duraklatma; dur.Esc(); yield return null;
        dur.KaraKutu_.onClick.Invoke(); yield return null;
        var isi = hud.KaraKutuPaneli; var oz = isi.SonOzet; int vurulmaSatiri = veri.Count(s => s.Split(';')[1] == "vuruldu");
        int kirmizi = isi.SonHarita.GetPixels().Count(c => c.r > .85f && c.g < .3f);
        Foto("06_kara_kutu_noktalar");
        isi.IsiDugmesi.onClick.Invoke(); yield return null; var isiHarita = isi.SonHarita.GetPixels(); int sicak = isiHarita.Count(c => c.r > .6f && c.b < .3f && c.g < .7f);
        string png = isi.PngKaydet();
        Foto("07_kara_kutu_isi");
        Yaz(isi.Acik && oz.Vurulma == vurulmaSatiri && vurulmaSatiri > 0 && kirmizi > 0 && sicak > 0 && File.Exists(png), $"KARA KUTU paneli: {oz.Oturum} oturum, {oz.Vurulma} vurulma noktası haritada (kırmızı {kirmizi} piksel), ısı haritası açıldı ({sicak} sıcak piksel), PNG: {Path.GetFileName(png)}");
        if (File.Exists(png)) File.Copy(png, Path.Combine(Klasor, Path.GetFileName(png)), true);
        File.WriteAllText(Path.Combine(Klasor, "kara_kutu_ozet.txt"), Bolum7Analiz.Rapor(oz, g.dengeVerisi));
        isi.Geri_.onClick.Invoke(); yield return null; dur.Esc(); yield return null;
        Yaz(!isi.Acik && Time.timeScale == 1, "kara kutu panelinden geri dönülüp oyuna devam edildi");
        // Ayarlar'da olay kaydı aç/kapa
        dur.Esc(); yield return null; dur.Ayarlar_.onClick.Invoke(); yield return null;
        bool once = Bolum7KayitDosyasi.Yukle().olayKaydi; dur.OlayKaydi_.onClick.Invoke(); bool sonra = Bolum7KayitDosyasi.Yukle().olayKaydi;
        string etiket = dur.OlayKaydi_.GetComponentInChildren<Text>().text;
        dur.Esc(); yield return null; dur.Esc(); yield return null;
        Yaz(once != sonra && etiket.Contains(sonra ? "AÇIK" : "KAPALI"), $"Ayarlar'da olay kaydı değiştirilebiliyor: {(once ? "AÇIK" : "KAPALI")} → '{etiket}'");

        yield return KilitliKayit();
        yield return Sifirlama();

        // ---------- 4, 11 · Oyun testi belgeleri ve hata raporu
        var belge = "Assets/Bolum7/Denge";
        var formlar = Directory.Exists(belge + "/OyunTesti") ? Directory.GetFiles(belge + "/OyunTesti", "GozlemFormu_P0*.md") : new string[0];
        Yaz(formlar.Length >= 3 && formlar.All(f => File.ReadAllText(f).Contains("Araştırma sorusu")), $"oyun testi için {formlar.Length} gözlem formu hazır, araştırma sorusu en üstte (formları test oyuncularıyla öğrenci dolduracak)");
        string hr = File.Exists(belge + "/HATA_RAPORLARI.md") ? File.ReadAllText(belge + "/HATA_RAPORLARI.md") : "";
        Yaz(hr.Contains("Adımlar") && hr.Contains("Beklenen") && hr.Contains("Gerçekleşen") && hr.Contains("Düzeltme"), "hata raporu: adımlar, beklenen, gerçekleşen ve düzeltme yazılı");

        Bolum6Ayarlar.Muzik = muzik0; Bolum6Ayarlar.Efekt = efekt0; Bolum6Ayarlar.Sarsinti = sarsinti0;
        Yaz(GercekKayit() == gercekKayit, "oyuncunun gerçek kayit.json dosyasına test boyunca dokunulmadı");
        Yaz(hata == 0, $"TOPLAM: {hata} hata");
        File.WriteAllText(Klasor + "/done.txt", hata == 0 ? "PASS" : "FAIL " + hata);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(hata == 0 ? 0 : 3);
#endif
    }

    // ---------- 1.0.1 · Kayıt dosyalarını o an başka bir program tutuyorken oyun durmaz
    static FileStream Kilitle(string yol, FileShare paylasim = FileShare.None)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(yol));
        return new FileStream(yol, FileMode.OpenOrCreate, FileAccess.ReadWrite, paylasim);
    }

    // Fırlayan hatayı yakalar ki test yarıda kalmasın; "" = hata yok
    static string Firlayan(Action a) { try { a(); return ""; } catch (Exception e) { return e.GetType().Name + ": " + e.Message; } }

    IEnumerator KilitliKayit()
    {
        var hatalar = new List<string>();
        Application.LogCallback dinle = (m, iz, tur) => { if (tur == LogType.Exception || tur == LogType.Error || tur == LogType.Assert) hatalar.Add(m.Split('\n')[0]); };
        Application.logMessageReceived += dinle;
        void Bas(Action a) { string h = Firlayan(a); if (h != "") hatalar.Add(h); }
        string Hatalar() => hatalar.Count == 0 ? "fırlayan hata 0" : "FIRLAYAN: " + string.Join(" | ", hatalar.Distinct().Take(3));
        string yol = Bolum7KayitDosyasi.Yol; bool Diskte(int itibar) => File.ReadAllText(yol).Contains($"\"itibar\": {itibar},");

        // a) kayit.json: kısa süreli kilit, silinmeye izin vermeyen kilit, tam kilit
        var k = Bolum7KayitDosyasi.Yukle(); k.itibar = 100; Bas(() => Bolum7KayitDosyasi.Kaydet(k));
        bool kisa = false;
        for (int i = 0; i < 3 && !kisa; i++)
        {
            var kilit = Kilitle(yol); new Thread(() => { Thread.Sleep(35); kilit.Dispose(); }).Start();
            k.itibar = 110 + i; Bas(() => Bolum7KayitDosyasi.Kaydet(k)); yield return new WaitForSecondsRealtime(.2f); kisa = Diskte(110 + i);
        }
        k.itibar = 120; using (Kilitle(yol, FileShare.ReadWrite)) Bas(() => Bolum7KayitDosyasi.Kaydet(k));
        bool ustune = Diskte(120);
        k.itibar = 130; using (Kilitle(yol)) Bas(() => Bolum7KayitDosyasi.Kaydet(k));
        bool bellekte = Bolum7KayitDosyasi.Yukle().itibar == 130 && Diskte(120);
        Bas(() => Bolum7KayitDosyasi.Kaydet(k)); Bolum7KayitDosyasi.BellegiBosalt(); bool sonra = Bolum7KayitDosyasi.Yukle(true).itibar == 130;
        Yaz(kisa && ustune && bellekte && sonra && hatalar.Count == 0, $"kayit.json kilitliyken: kısa kilitte yeniden deneyip yazdı ({kisa}), adı değiştirilemeyince üstüne kopyaladı ({ustune}), tam kilitte bellekteki değerle sürdü ({bellekte}), kilit kalkınca yazdı ({sonra}); {Hatalar()}");

        // b) onam anı: iki dosya da kilitliyken "KAYDA İZİN VER"
        hatalar.Clear();
        yield return Yukle(Bolum7Menu.ScenePath); var g = G; var hud = FindFirstObjectByType<Bolum5HUD>(); yield return null; var kk = g.GetComponent<Bolum7KaraKutu>();
        foreach (var u in g.Ucaklar) if (u != null) u.hasar = 0;
        var duyurular = new List<string>(); g.Bildirim += duyurular.Add;
        string csv = Path.Combine(Bolum7KaraKutu.Klasor, $"oturum_{kk.OturumKimligi}.csv");
        var kilitJson = Kilitle(yol); var kilitCsv = Kilitle(csv);
        Bas(() => hud.Onam.Izin.onClick.Invoke()); yield return null;
        bool ucus = !hud.Onam.Acik && Time.timeScale == 1 && kk.Kaydediyor && duyurular.Contains("KARA KUTU KAYITTA");
        Bas(() => g.yuk.Birak(out _)); yield return new WaitForSeconds(1);
        bool bekliyor = kk.Bekleyen.Contains(";kalkis;") && kk.Bekleyen.Contains(";bomba;");
        kilitCsv.Dispose(); kilitJson.Dispose();
        Bas(() => g.yuk.Birak(out _)); yield return null;
        var satir = File.ReadAllLines(csv); var turler = satir.Where(s => !s.StartsWith("#") && !s.StartsWith("t;")).Select(s => s.Split(';')[1]).ToArray();
        bool tamam = kk.Bekleyen == "" && satir.Length > 0 && satir[0].StartsWith("# NU.D.36 kara kutu") && satir.Count(s => s == Bolum7KaraKutu.Baslik) == 1 && turler.SequenceEqual(new[] { "kalkis", "bomba", "bomba" });
        Yaz(ucus && bekliyor && tamam && hatalar.Count == 0, $"onamda kayit.json ve CSV kilitliyken uçuş başladı, kayıt açık ({ucus}); satırlar bellekte bekledi ({bekliyor}), sonraki olayda sırayla yazıldı ({string.Join(", ", turler)}); {Hatalar()}");

        // c) görev sonu: iki dosya da kilitliyken sonuç ekranı; bekleyen satır sahne kapanırken yazılır
        hatalar.Clear(); int once = Bolum7KayitDosyasi.Yukle().itibar;
        kilitJson = Kilitle(yol); kilitCsv = Kilitle(csv);
        Bas(() => g.Bitir(true, "GÖREV TAMAM — KIYI TUTULDU")); yield return null; yield return null;
        bool ekran = hud.sonuc.activeInHierarchy && hud.baslik.text == "GÖREV TAMAM" && hud.aciklama.text == "BÖLÜM 7 / DENGE" && g.ItibarPuani > 0 && hud.istatistik.text.Contains($"toplam {once + g.ItibarPuani} ");
        bool sonBekliyor = kk.Bekleyen.Contains(";bolum_sonu;") && Bolum7KayitDosyasi.Yukle().itibar == once + g.ItibarPuani;
        int beklenen = once + g.ItibarPuani; Foto("08_kilitliyken_gorev_sonu");
        kilitCsv.Dispose();
        yield return Yukle(HangarAnaMenu.MenuScene); yield return null;
        bool sonSatir = (File.ReadAllLines(csv).LastOrDefault() ?? "").Contains(";bolum_sonu;"); kilitJson.Dispose();
        Bas(() => Bolum7KayitDosyasi.Kaydet(Bolum7KayitDosyasi.Yukle())); bool itibarYazildi = Diskte(beklenen);
        Yaz(ekran && sonBekliyor && sonSatir && itibarYazildi && hatalar.Count == 0, $"görev sonunda kayit.json ve CSV kilitliyken sonuç ekranı açıldı ({ekran}); bolum_sonu satırı bekledi, sahne kapanırken yazıldı ({sonSatir}); itibar {beklenen} bellekte kaldı, sonraki kayıtta yazıldı ({itibarYazildi}); {Hatalar()}");
        Application.logMessageReceived -= dinle;
    }

    // ---------- 1.0.1 · İLERLEMEYİ SIFIRLA Bölüm 7'yi de sıfırlar, olay kaydı tercihi kalır
    IEnumerator Sifirlama()
    {
#if UNITY_EDITOR
        string onEk = Rota4Career.TestPrefix; Rota4Career.TestPrefix = "BMU1421.Bolum7Test."; // düğme kariyer puanını da siler: oyuncununkine dokunma
#endif
        var k = Bolum7KayitDosyasi.Yukle(); k.itibar = 325; k.enIyiItibar = 175; k.oturumSayisi = 3; k.tamamlananBolumler = new List<int> { 7 }; k.olayKaydi = false; Bolum7KayitDosyasi.Kaydet(k);
        yield return Yukle(HangarAnaMenu.MenuScene); yield return null; yield return null;
        var menu = FindFirstObjectByType<HangarAnaMenu>();
        menu.sifirla.onClick.Invoke(); yield return null; Canvas.ForceUpdateCanvases();
        var uyari = menu.sifirlaOnay.GetComponentsInChildren<Text>().First(t => t.name == "Warning"); bool sigiyor = uyari.preferredHeight <= uyari.rectTransform.rect.height;
        Foto("09_sifirlama_onayi");
        menu.iptal.onClick.Invoke(); yield return null; Bolum7KayitDosyasi.BellegiBosalt(); bool vazgecti = Bolum7KayitDosyasi.Yukle(true).itibar == 325;
        menu.sifirla.onClick.Invoke(); yield return null; menu.onay.onClick.Invoke(); yield return null; yield return null;
        Bolum7KayitDosyasi.BellegiBosalt(); var s = Bolum7KayitDosyasi.Yukle(true); string satir = menu.ilerleme.text;
        Yaz(vazgecti && s.itibar == 0 && s.enIyiItibar == 0 && s.oturumSayisi == 0 && s.tamamlananBolumler.Count == 0 && !s.olayKaydi && s.acilanBolumler.Count == 7 && satir.Contains("İTİBAR: 0 ") && uyari.text.Contains("Bölüm 7") && sigiyor,
            $"İLERLEMEYİ SIFIRLA: VAZGEÇ hiçbir şeyi değiştirmedi ({vazgecti}); onaylanınca diskte itibar {s.itibar}, en iyi {s.enIyiItibar}, oturum {s.oturumSayisi}, tamamlanan {s.tamamlananBolumler.Count}, olay kaydı tercihi {(s.olayKaydi ? "DEĞİŞTİ" : "kaldı (KAPALI)")}; menü '{satir}'; onay metni sığıyor ({sigiyor})");
#if UNITY_EDITOR
        Rota4Career.TestPrefix = onEk;
#endif
    }

    // Onam kutusu: her yazı kendi alanına sığar; parçalar kutunun içindedir ve birbirine binmez
    static bool OnamSigiyor(Bolum7Onam o, out string rapor)
    {
        var kutu = (RectTransform)o.transform.Find("Bolum7Onam/Kutu"); var sorun = new List<string>(); var yerler = new List<Rect>(); var ic = new Rect(-kutu.sizeDelta / 2, kutu.sizeDelta);
        foreach (RectTransform c in kutu)
        {
            var r = new Rect(c.anchoredPosition - c.sizeDelta / 2, c.sizeDelta);
            if (r.xMin < ic.xMin || r.xMax > ic.xMax || r.yMin < ic.yMin || r.yMax > ic.yMax) sorun.Add(c.name + " kutudan taşıyor");
            if (yerler.Any(r.Overlaps)) sorun.Add(c.name + " başka parçaya biniyor");
            yerler.Add(r);
        }
        float enDolu = 0;
        foreach (var t in kutu.GetComponentsInChildren<Text>()) { float d = t.preferredHeight / t.rectTransform.rect.height; enDolu = Mathf.Max(enDolu, d); if (d > 1) sorun.Add($"yazı sığmıyor: '{t.text.Substring(0, Mathf.Min(20, t.text.Length))}'"); }
        rapor = sorun.Count == 0 ? $"{yerler.Count} parça kutunun içinde, en dolu yazı alanı %{enDolu * 100:0}" : string.Join(" | ", sorun);
        return sorun.Count == 0;
    }

    // Oyuncunun gerçek kaydı (testin değil): içeriği ve son yazılma zamanı
    static string GercekKayit() => string.Join("\n", new[] { "kayit.json", "kayit.json.bak" }.Select(a => { var f = new FileInfo(Path.Combine(Application.persistentDataPath, "NUD36", a)); return f.Exists ? $"{a} {f.LastWriteTimeUtc.Ticks} {File.ReadAllText(f.FullName)}" : a + " yok"; }));

    static string UnityEditorYolu(UnityEngine.Object o)
    {
#if UNITY_EDITOR
        return o != null ? UnityEditor.AssetDatabase.GetAssetPath(o) : "yok";
#else
        return o != null ? o.name : "yok";
#endif
    }
}
