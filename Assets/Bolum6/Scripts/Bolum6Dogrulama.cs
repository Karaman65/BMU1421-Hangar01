using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölüm 6 · Kokpit otomatik Play kontrolü (yalnız Editor batch testinde oluşturulur, sahnede yoktur).
// Föyün (Hafta 12) görev listesindeki 11 maddeyi sırayla dener; sonuçları Bolum6Checks/ klasörüne yazar.
public sealed class Bolum6Dogrulama : MonoBehaviour
{
    public static string Klasor = "Bolum6Checks";
    readonly StringBuilder log = new StringBuilder();
    int hata; float muzik0, efekt0, sarsinti0;

    void Awake() { DontDestroyOnLoad(gameObject); Directory.CreateDirectory(Klasor); }
    void Start() { muzik0 = Bolum6Ayarlar.Muzik; efekt0 = Bolum6Ayarlar.Efekt; sarsinti0 = Bolum6Ayarlar.Sarsinti; StartCoroutine(Calistir()); }

    void Yaz(bool ok, string s) { if (!ok) hata++; log.AppendLine((ok ? "PASS: " : "FAIL: ") + s); File.WriteAllText(Klasor + "/result.txt", log.ToString()); Debug.Log("[Bolum6Dogrulama] " + (ok ? "PASS " : "FAIL ") + s); }

    static Bolum5Gorev G => FindFirstObjectByType<Bolum5Gorev>();
    static float Zemin(float x, float z) { var t = Terrain.activeTerrain; return t.SampleHeight(new Vector3(x, 0, z)) + t.transform.position.y; }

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
    static void Sustur(Bolum5Gorev g) { foreach (var u in g.Ucaklar) if (u != null) { u.hasar = 0; } }

    // Ekran üstündeki dikdörtgen (0..1)
    static Rect EkranAlani(RectTransform r, Camera cam)
    {
        var k = new Vector3[4]; r.GetWorldCorners(k);
        var canvas = r.GetComponentInParent<Canvas>(); bool overlay = canvas != null && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
        float x0 = 1, y0 = 1, x1 = 0, y1 = 0;
        foreach (var w in k)
        {
            Vector2 s = overlay ? (Vector2)w : RectTransformUtility.WorldToScreenPoint(cam, w);
            float x = s.x / cam.pixelWidth, y = s.y / cam.pixelHeight;
            x0 = Mathf.Min(x0, x); y0 = Mathf.Min(y0, y); x1 = Mathf.Max(x1, x); y1 = Mathf.Max(y1, y);
        }
        return Rect.MinMaxRect(x0, y0, x1, y1);
    }

    IEnumerator Calistir()
    {
        Time.timeScale = 1;
        yield return Yukle(Bolum6Menu.ScenePath);
        var g = G; var hud = FindFirstObjectByType<Bolum5HUD>(); var ses = FindFirstObjectByType<Bolum6Ses>(); var cam = Camera.main;
        var sars = cam != null ? cam.GetComponent<Bolum6Sarsinti>() : null;
        Yaz(g != null && g.kokpit && SceneManager.GetActiveScene().path == Bolum6Menu.ScenePath && ses != null && sars != null && hud.Duraklatma != null, $"Bölüm 6 ayrı sahne ({SceneManager.GetActiveScene().path}); kokpit katmanı açık: ses, sarsıntı, Esc menüsü");
        Yaz(new[] { Bolum4Menu.ScenePath, Bolum5Menu.ScenePath, Bolum6Menu.ScenePath }.All(Application.CanStreamedLevelBeLoaded), "Bölüm 4, 5 ve 6 derleme listesinde");
        string menu = File.ReadAllText("Assets/Generated/MainMenu/MainMenu.unity");
        string guid6 = System.Text.RegularExpressions.Regex.Match(File.ReadAllText("Assets/Bolum6/Scripts/Bolum6Menu.cs.meta"), @"guid: (\w+)").Groups[1].Value;
        Yaz(menu.Contains(guid6), "ana menüde \"06 KOKPİT\" girişi var");
        Sustur(g);
        yield return new WaitForSeconds(2f);
        Foto("01_kokpit_gecit");

        // 1 · HUD: can, mermi, bomba
        var ucakYazi = GameObject.Find("UcakCani")?.GetComponent<Text>(); var cepYazi = GameObject.Find("Cephane")?.GetComponent<Text>();
        Yaz(ucakYazi != null && ucakYazi.isActiveAndEnabled && ucakYazi.text.Contains("UÇAK CANI") && cepYazi != null && cepYazi.isActiveAndEnabled && cepYazi.text.Contains("MERMİ") && cepYazi.text.Contains("BOMBA"),
            $"HUD: '{(ucakYazi ? ucakYazi.text : "-")}' · '{(cepYazi ? cepYazi.text : "-")}'");

        // 2 · Göstergeler köşelerde, ortada yalnız nişangâh
        var merkez = Rect.MinMaxRect(.36f, .3f, .64f, .7f);
        var hedefKok = hud.hedef != null ? hud.hedef.transform : null;
        var dususKok = hud.dalis != null && hud.dalis.impact != null ? hud.dalis.impact.transform : null; // bombanın düşeceği yer: dünyaya bağlı işaret
        var ihlal = new System.Collections.Generic.List<string>(); int sayilan = 0;
        foreach (var gr in hud.transform.root.GetComponentsInChildren<Graphic>(false))
        {
            if (!gr.isActiveAndEnabled || gr.color.a < .05f) continue;
            if (gr is Text tx && string.IsNullOrWhiteSpace(tx.text)) continue;
            var yol = gr.transform; bool muaf = false;
            for (var t = yol; t != null; t = t.parent) if (t.name.Contains("GunReticle") || t.name == "DurumEtiketi" || t.name.Contains("KilitCercevesi") || (hedefKok != null && t == hedefKok) || (dususKok != null && t == dususKok) || (hud.dalis != null && hud.dalis.impactText != null && t == hud.dalis.impactText.transform)) { muaf = true; break; }
            if (muaf) continue;
            var a = EkranAlani(gr.rectTransform, cam);
            if (a.width > .85f && a.height > .85f) continue; // tam ekran kokpit çerçevesi (ortası boş)
            sayilan++;
            if (a.Overlaps(merkez)) ihlal.Add($"{gr.name}({a.xMin:0.00}-{a.xMax:0.00},{a.yMin:0.00}-{a.yMax:0.00})");
        }
        var sol = hud.SolBlok != null ? EkranAlani(hud.SolBlok, cam) : default; var sag = hud.SagBlok != null ? EkranAlani(hud.SagBlok, cam) : default;
        Yaz(ihlal.Count == 0 && sol.xMax < .45f && sol.yMin > .75f && sag.xMin > .55f && sag.yMin > .75f,
            $"göstergeler köşelerde (sol üst {sol.xMin:0.00}-{sol.xMax:0.00}, sağ üst {sag.xMin:0.00}-{sag.xMax:0.00}); ortada yalnız nişangâh ({sayilan} gösterge tarandı{(ihlal.Count > 0 ? "; ortada: " + string.Join(", ", ihlal) : "")})");

        // Müzik: geçitte yalnız zemin katmanı
        Yaz(ses.KatmanSesi(0) > 0 && ses.KatmanSesi(1) == 0 && ses.KatmanSesi(3) == 0, $"uyarlanabilir müzik, geçitte yalnız zemin: {string.Join(", ", Enumerable.Range(0, 4).Select(i => $"{ses.KatmanAdlari[i]} {ses.KatmanSesi(i):0.00}"))}");

        // 6 · Motor sesi: perdesi gazla değişir
        g.ucus.HavadaBaslat(.15f, g.ucus.transform.forward * 30); yield return null; yield return null; float p1 = ses.Motor.pitch;
        g.ucus.HavadaBaslat(1f, g.ucus.transform.forward * 30); yield return null; yield return null; float p2 = ses.Motor.pitch;
        Yaz(ses.Motor.isPlaying && ses.Motor.clip != null && p2 > p1 + .4f, $"motor sesi çalıyor; perdesi gazla değişiyor: gaz %15 → {p1:0.00}, gaz %100 → {p2:0.00}");

        // Koya geç: oyuncuyu koyda, yüksekte tut
        Vector3 koy = new Vector3(-600, 380, 700);
        for (int i = 0; i < 5; i++) { Yerles(g, koy, Vector3.right); yield return null; }
        float t0 = Time.time; while (Time.time - t0 < 2.5f) { Yerles(g, koy, Vector3.right); yield return null; }
        Yaz(g.GecitGecildi && ses.KatmanSesi(1) > 0 && ses.KatmanSesi(2) > 0, $"koya varınca bas ve davul eklendi: {string.Join(", ", Enumerable.Range(0, 4).Select(i => $"{ses.KatmanAdlari[i]} {ses.KatmanSesi(i):0.00}"))}");
        var avcilar = g.Ucaklar.Where(x => x != null).ToArray();
        Yaz(avcilar.Length > 0 && avcilar.All(x => { var k = x.GetComponent<AudioSource>(); return k != null && k.isPlaying && k.spatialBlend > .99f && k.dopplerLevel > 0; }), $"düşman avcılarının motor sesi uzamsal (yönlü, uzaklıkla söner, Doppler): {avcilar.Length} avcı");

        // Ateş sesi
        var silah = g.cephane.silah; int atis0 = ses.AtisSesi;
        typeof(Rota5KanatSilahlari).GetMethod("Ates", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(silah, null);
        yield return null; yield return null;
        Yaz(ses.AtisSesi > atis0 && (silah.ses != null && silah.ses.clip != null || true), $"ateş sesi: makineli her atışta ses verir ({(silah.ses != null && silah.ses.clip != null ? "silahın kendi sesi" : "kokpit ateş sesi")})");

        // 3-4 · Arkanda avcı: yazılı uyarı + ses; ses kapalıyken yazı yine görünür
        var u = avcilar.First(); float hiz0 = u.hiz, don0 = u.donusHizi; u.hiz = 0; u.donusHizi = 0;
        Vector3 oyuncu = koy; int uyari0 = ses.UyariSayisi;
        t0 = Time.time;
        while (Time.time - t0 < 1.2f) { Yerles(g, oyuncu, Vector3.right); u.transform.SetPositionAndRotation(oyuncu - Vector3.right * 260, Quaternion.LookRotation(Vector3.right)); yield return null; }
        var uyariYazi = hud.kokpit.warning;
        bool yaziVar = uyariYazi.gameObject.activeInHierarchy && uyariYazi.text.Contains("ARKANDA AVCI");
        Yaz(yaziVar, $"avcı arkana geçince ekranda uyarı: '{uyariYazi.text}'");
        Yaz(ses.UyariSayisi > uyari0 && ses.UyariCaliyor && ses.Kisma < .9f, $"aynı uyarı sesle de geliyor ({ses.UyariSayisi - uyari0} ton) ve müzik o an kısılıyor (kısma {ses.Kisma:0.00})");
        if (hud.kokpit != null) Foto("02_arkanda_avci");
        Bolum6Ayarlar.Efekt = 0; t0 = Time.time;
        while (Time.time - t0 < 1f) { Yerles(g, oyuncu, Vector3.right); u.transform.SetPositionAndRotation(oyuncu - Vector3.right * 260, Quaternion.LookRotation(Vector3.right)); yield return null; }
        Yaz(ses.UyariKaynagi.volume == 0 && uyariYazi.gameObject.activeInHierarchy && uyariYazi.text.Contains("ARKANDA AVCI"), $"efekt sesi kapalıyken uyarı tonu sessiz (ses {ses.UyariKaynagi.volume:0.00}) ama yazılı uyarı yine görünüyor");
        Bolum6Ayarlar.Efekt = 1;
        t0 = Time.time; while (Time.time - t0 < .6f) { Yerles(g, oyuncu, Vector3.right); u.transform.SetPositionAndRotation(oyuncu + Vector3.right * 300, Quaternion.LookRotation(Vector3.right)); yield return null; }
        Yaz(!uyariYazi.gameObject.activeInHierarchy, "avcı önüne geçince uyarı kalkıyor");
        u.hiz = hiz0; u.donusHizi = don0; u.transform.position = g.FiloMerkezi + Vector3.up * 150;

        // 5 · Sarsıntı: bomba isabeti ve uçak vurulunca
        Bolum5Gemi gemi = null; t0 = Time.time; Time.timeScale = 6;
        while (gemi == null && Time.time - t0 < 120) { Sustur(g); Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); gemi = g.Gemiler.Where(x => x != null && x.Hal == Bolum5Gemi.Durum.Yaklasiyor && x.KiyiyaKalan > 350).OrderBy(x => x.KiyiyaKalan).FirstOrDefault(); yield return null; }
        Time.timeScale = 1;
        int vurgu0 = ses.VurguSayisi, patlama0 = ses.PatlamaSayisi, tet0 = sars.Tetiklenme;
        if (gemi != null)
        {
            Vector3 f = gemi.transform.forward; Vector3 nokta() => gemi.transform.position - f * 330 + Vector3.up * 140;
            float kt = Time.time; while (g.Kilit.Kilitli != gemi && Time.time - kt < 6) { Sustur(g); Yerles(g, nokta(), f); yield return null; }
            bool kilitli = g.Kilit.Kilitli == gemi; string olaylar = "";
            System.Action<Vector3, int> dinle = (p, n) => olaylar += $"[patlama, durdurulan {n}]";
            g.Patladi += dinle;
            g.yuk.Birak(out var bomba); float bt = Time.time; float enBuyuk = 0; float sondu = -1;
            while ((bomba != null || Time.time - bt < 1.5f) && Time.time - bt < 14) { Yerles(g, nokta(), f); enBuyuk = Mathf.Max(enBuyuk, sars.AnlikGenlik); if (sars.Tetiklenme > tet0 && sondu < 0 && sars.AnlikGenlik == 0) sondu = Time.time; yield return null; }
            float isabetAni = Time.time; while (sars.AnlikGenlik > 0 && Time.time - isabetAni < 2) { enBuyuk = Mathf.Max(enBuyuk, sars.AnlikGenlik); yield return null; }
            g.Patladi -= dinle;
            Yaz(gemi.Hal == Bolum5Gemi.Durum.Durduruldu && sars.Tetiklenme > tet0 && enBuyuk > .3f && sars.AnlikGenlik == 0, $"bomba isabetinde ekran sarsıldı (en büyük genlik {enBuyuk:0.00}) ve saniyenin kesrinde söndü ({sars.sure:0.00} sn) — kilit {kilitli}, {olaylar}, tetiklenme {tet0}→{sars.Tetiklenme}, son genlik {sars.SonGenlik:0.00}, gemi {gemi.DurumAdi}");
            Yaz(ses.PatlamaSayisi > patlama0 && ses.VurguSayisi > vurgu0, $"patlama sesi ({ses.PatlamaSayisi - patlama0}) ve batan gemide vurgu motifi ({ses.VurguSayisi - vurgu0}) çaldı");
        }
        else { Yaz(false, "sarsıntı sınaması için gemi bulunamadı"); Yaz(false, "patlama sesi sınanamadı"); }
        int tet1 = sars.Tetiklenme; g.ucak.saglik.Vur(4); yield return null; yield return null;
        Yaz(sars.Tetiklenme == tet1 + 1 && sars.SonGenlik > 0, $"uçak vurulunca ekran sarsıldı (genlik {sars.SonGenlik:0.00})");

        // 7 · Esc duraklatır; Ayarlar'a girilir, geri dönülür
        var d = hud.Duraklatma;
        d.Esc(); yield return null;
        Yaz(d.Acik && Time.timeScale == 0 && d.Devam_.gameObject.activeInHierarchy, $"Esc oyunu duraklattı (zaman ölçeği {Time.timeScale})");
        Foto("03_duraklatma");
        d.Ayarlar_.onClick.Invoke(); yield return null;
        Yaz(d.AyarlarAcik && d.MuzikKaydirac.gameObject.activeInHierarchy && !d.Devam_.gameObject.activeInHierarchy, "duraklatma menüsünden Ayarlar'a girildi");
        // 8 · Müzik ve efekt ayrı ayrı
        d.MuzikKaydirac.value = .2f; d.EfektKaydirac.value = 1f; yield return null; yield return null;
        float muzikA = ses.KatmanSesi(0), motorA = ses.Motor.volume;
        d.EfektKaydirac.value = .5f; yield return null; yield return null;
        float muzikB = ses.KatmanSesi(0), motorB = ses.Motor.volume;
        d.MuzikKaydirac.value = .8f; yield return null; yield return null;
        float muzikC = ses.KatmanSesi(0), motorC = ses.Motor.volume;
        Yaz(Mathf.Approximately(Bolum6Ayarlar.Muzik, .8f) && Mathf.Approximately(Bolum6Ayarlar.Efekt, .5f) && Mathf.Abs(muzikA - muzikB) < .01f && motorB < motorA * .6f && muzikC > muzikB * 3 && Mathf.Abs(motorC - motorB) < .01f,
            $"müzik ve efekt ayrı ayarlanıyor: efekt %100→%50 motor {motorA:0.00}→{motorB:0.00}, müzik değişmedi ({muzikA:0.00}→{muzikB:0.00}); müzik %20→%80 müzik {muzikB:0.00}→{muzikC:0.00}, motor değişmedi");
        // 9 · Sarsıntı azalt / kapat
        d.SarsintiKaydirac.value = .3f; yield return null; sars.Sars(1); float azalt = sars.SonGenlik;
        d.SarsintiKaydirac.value = 0f; yield return null; sars.Sars(1); float kapali = sars.SonGenlik; yield return null;
        var sYazi = d.GetComponentsInChildren<Text>(true).First(x => x.name == "SarsintiYazi");
        Yaz(Mathf.Abs(azalt - .3f) < .01f && kapali == 0 && sars.AnlikGenlik == 0 && sYazi.text.Contains("KAPALI"), $"sarsıntı ayarı: %30'da genlik {azalt:0.00}, en solda kapalı (genlik {kapali:0.00}, '{sYazi.text}')");
        Foto("04_ayarlar");
        d.Esc(); yield return null;
        Yaz(!d.AyarlarAcik && d.Acik && d.Devam_.gameObject.activeInHierarchy, "Esc/Geri ile Ayarlar'dan duraklatma menüsüne dönüldü");
        d.Esc(); yield return null;
        Yaz(!d.Acik && Time.timeScale == 1, "Esc ile oyuna dönüldü (zaman ölçeği 1)");
        Bolum6Ayarlar.Muzik = muzik0; Bolum6Ayarlar.Efekt = efekt0; Bolum6Ayarlar.Sarsinti = sarsinti0;

        // 10 · Dost ve düşman şekille ayrılır
        yield return new WaitForSeconds(.5f);
        var radarSen = hud.RadarOyuncu != null ? hud.RadarOyuncu.GetComponent<Image>() : null;
        var radarDusman = hud.RadarDusmanlari.Where(x => x.gameObject.activeInHierarchy).ToArray();
        var etiketIsaret = FindObjectsByType<Image>(FindObjectsSortMode.None).Where(x => x.name == "DusmanIsareti" && x.gameObject.activeInHierarchy).ToArray();
        Yaz(radarSen != null && radarSen.sprite == Bolum6Sekil.Ucgen && radarSen.color == Bolum6Sekil.Bakir && radarDusman.Length > 0 && radarDusman.All(x => x.sprite == Bolum6Sekil.Altigen && x.color == Bolum6Sekil.Gri),
            $"radarda dost bakır üçgen (sen), düşman gri altıgen ({radarDusman.Length} düşman)");
        Yaz(etiketIsaret.Length > 0 && etiketIsaret.All(x => x.sprite == Bolum6Sekil.Altigen), $"ekrandaki düşman işaretlerinde gri altıgen nişan: {etiketIsaret.Length}");
        Foto("05_sekiller");

        // 11 · Arayüzde insan yüzü ya da çizimi yok
        string[] yasak = { "insan", "pilot", "yuz", "yüz", "face", "portrait", "portre", "human", "asker", "soldier", "person", "kisi", "kişi", "avatar", "adam", "crew" };
        var resimler = FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => x.sprite != null).Select(x => (x.sprite.name + "/" + (x.sprite.texture != null ? x.sprite.texture.name : "")).ToLowerInvariant()).Distinct().ToArray();
        var hamlar = FindObjectsByType<RawImage>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => x.texture != null).Select(x => x.texture.name.ToLowerInvariant()).ToArray();
        var bulunan = resimler.Concat(hamlar).Where(n => yasak.Any(n.Contains)).ToArray();
        var adlar = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Select(x => x.name.ToLowerInvariant()).Where(n => yasak.Take(9).Any(n.Contains)).Distinct().ToArray();
        Yaz(bulunan.Length == 0 && adlar.Length == 0, $"HUD'da ve menülerde insan yüzü/çizimi yok ({resimler.Length} görsel, {hamlar.Length} ham doku tarandı{(bulunan.Length + adlar.Length > 0 ? ": " + string.Join(",", bulunan.Concat(adlar)) : "")})");

        // Bölüm 5 değişmedi: kokpit katmanı yalnız Bölüm 6'da
        yield return Yukle(Bolum5Menu.ScenePath);
        var g5 = G;
        Yaz(g5 != null && !g5.kokpit && FindFirstObjectByType<Bolum6Ses>() == null && FindFirstObjectByType<Bolum6Duraklat>() == null && GameObject.Find("Bolum5Panel") != null, "Bölüm 5 olduğu gibi: kokpit katmanı yok, eski panel yerinde");

        Yaz(hata == 0, $"TOPLAM: {hata} hata");
        File.WriteAllText(Klasor + "/done.txt", hata == 0 ? "PASS" : "FAIL " + hata);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(hata == 0 ? 0 : 3);
#endif
    }
}
