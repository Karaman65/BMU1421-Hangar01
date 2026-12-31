using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bölüm 5 otomatik Play kontrolü (yalnız Editor batch testinde oluşturulur, sahnede yoktur).
// Föyün görev listesindeki 11 maddeyi sırayla dener; sonuçları Bolum5Checks/ klasörüne yazar.
public sealed class Bolum5Dogrulama : MonoBehaviour
{
    public static string Klasor = "Bolum5Checks";
    readonly StringBuilder log = new StringBuilder();
    int hata;

    void Awake() { DontDestroyOnLoad(gameObject); Directory.CreateDirectory(Klasor); }
    void Start() { StartCoroutine(Calistir()); }

    void Yaz(bool ok, string s) { if (!ok) hata++; log.AppendLine((ok ? "PASS: " : "FAIL: ") + s); File.WriteAllText(Klasor + "/result.txt", log.ToString()); Debug.Log("[Bolum5Dogrulama] " + (ok ? "PASS " : "FAIL ") + s); }

    static Bolum5Gorev G => FindFirstObjectByType<Bolum5Gorev>();
    static Terrain T => Terrain.activeTerrain;
    static float Zemin(float x, float z) => T.SampleHeight(new Vector3(x, 0, z)) + T.transform.position.y;

    IEnumerator Yukle()
    {
        SceneManager.LoadScene(Bolum5Menu.ScenePath); yield return null; yield return null;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = Camera.main; c.planeDistance = .5f; }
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
    static void Kamera(Vector3 p, Vector3 ileri)
    {
        var cam = Camera.main; ileri = Vector3.ProjectOnPlane(ileri, Vector3.up).normalized;
        cam.transform.position = p - ileri * 13 + Vector3.up * 4.5f; cam.transform.LookAt(p + ileri * 2.5f);
    }
    static void UcakHasari(int h) { foreach (var u in FindObjectsByType<Bolum5DusmanUcak>(FindObjectsSortMode.None)) u.hasar = h; }
    // Oyuncuyu koyun yüksekte, düşman uçaklarının kovalamayacağı bir yerinde tut.
    static void Guvende(Bolum5Gorev g) { UcakHasari(0); Yerles(g, new Vector3(-1500, 900, -200), Vector3.forward); }

    IEnumerator Calistir()
    {
        Time.timeScale = 1;
        yield return Yukle();
        var g = G;
        string yol = SceneManager.GetActiveScene().path;

        // 1 · Ayrı sahne
        Yaz(g != null && yol == Bolum5Menu.ScenePath && yol != Bolum4Menu.ScenePath, $"Bölüm 5 ayrı, yeni bir sahne: {yol}");
        Yaz(Application.CanStreamedLevelBeLoaded(Bolum5Menu.ScenePath) && Application.CanStreamedLevelBeLoaded(Bolum4Menu.ScenePath), "Bölüm 4 ve Bölüm 5 ikisi de derleme listesinde");
        string menu = File.ReadAllText("Assets/Generated/MainMenu/MainMenu.unity");
        string guid5 = System.Text.RegularExpressions.Regex.Match(File.ReadAllText("Assets/Bolum5/Scripts/Bolum5Menu.cs.meta"), @"guid: (\w+)").Groups[1].Value;
        string guid4 = System.Text.RegularExpressions.Regex.Match(File.ReadAllText("Assets/Bolum4/Scripts/Bolum4Menu.cs.meta"), @"guid: (\w+)").Groups[1].Value;
        Yaz(menu.Contains(guid5) && menu.Contains(guid4), "ana menüde Bölüm 4 ve Bölüm 5 girişleri var");

        // Başlangıç: geçidin son bölümünde, havada, burnu koyun girişine dönük
        Vector3 b0 = g.ucak.fizikKoku.position; float z0 = b0.z, sapma = Vector3.Angle(Duz(g.ucak.fizikKoku.forward), Duz(g.koyGirisi.position - b0));
        Foto("01_baslangic_kartal_kayasi");
        yield return new WaitForSeconds(3f);
        var u = g.ucak.fizikKoku.position; float agl = u.y - Zemin(u.x, u.z);
        Yaz(!g.Bitti && !g.ucus.Yerde && agl > 40 && g.Durum == Bolum5Gorev.Asama.Gecit && z0 > Bolum5Harita.GecitAgziZ && Mathf.Abs(z0 - Bolum5Harita.BaslangicZ) < 40 && sapma < 5, $"uçak geçidin içinde, havada, koya dönük başladı: z {z0:0} (koy girişi {Bolum5Harita.KoyGirisiZ:0}), burnu koy girişinden {sapma:0.0}° sapıyor, 3 sn sonra yerden {agl:0} m, hız {g.ucus.Hiz * 3.6f:0} km/sa");
        Yaz(g.cephane.KalanMermi == 1200 && g.cephane.KalanBomba == 16, $"cephane: {g.cephane.KalanMermi} mermi, {g.cephane.KalanBomba} bomba");

        // 2 · Geçit: taban alçak, iki yanı yüksek duvar; orta çizgi boyunca uçuş arazisiz
        int ornek = 0, dar = 0; float enAlcakDuvar = float.MaxValue, enYuksekTaban = float.MinValue;
        for (float z = Bolum5Harita.GecitAgziZ + 150; z < Bolum5Harita.KoyGirisiZ - 200; z += 50)
        {
            float x = Bolum5Harita.GecitX(z), taban = Zemin(x, z), duvar = Mathf.Min(Zemin(x - 320, z), Zemin(x + 320, z));
            ornek++; if (duvar - taban > 120) dar++;
            enAlcakDuvar = Mathf.Min(enAlcakDuvar, duvar - taban); enYuksekTaban = Mathf.Max(enYuksekTaban, taban);
        }
        Yaz(ornek > 20 && dar >= ornek * .9f && enYuksekTaban < 45, $"geçit dar ve dik: {dar}/{ornek} örnekte iki yan duvar tabandan 120 m'den yüksek (en alçak fark {enAlcakDuvar:0} m), taban en çok {enYuksekTaban:0} m");
        // Uçak son bölümde başlasa da geçidin tamamı, güney ağzının önünden koya kadar uçulur
        int arazi = 1 << LayerMask.NameToLayer("Arazi"); int carpma = 0; bool erkenGecti = g.GecitGecildi;
        float guneyZ = Bolum5Harita.GecitAgziZ - 320, guneyX = Bolum5Harita.GecitX(guneyZ); Vector3 onceki = new Vector3(guneyX, Zemin(guneyX, guneyZ) + 110, guneyZ);
        var takip = Camera.main.GetComponent<UcakTakipKamerasi>(); Kamera(onceki, Vector3.forward);
        for (float z = guneyZ + 60; z < Bolum5Harita.KoyGirisiZ + 140; z += 30)
        {
            float x = Bolum5Harita.GecitX(z); Vector3 p = new Vector3(x, Zemin(x, z) + 60, z);
            if (Physics.Linecast(onceki, p, arazi, QueryTriggerInteraction.Ignore)) carpma++;
            Yerles(g, p, p - onceki); onceki = p;
            if (Mathf.Abs(z - (-700)) < 15) { yield return null; Foto("02_gecit_ici"); }
            yield return null;
        }
        yield return null; yield return null;
        Yaz(carpma == 0 && !erkenGecti && g.GecitGecildi && g.Durum == Bolum5Gorev.Asama.Savunma, $"uçak koya geçidin içinden, yerden 60 m'de uçarak vardı (arazi çarpması {carpma}); görev: {g.GorevMetni}");

        // 3-6 · Gemiler (sınama boyunca kıyı düşmesin)
        g.kayipSiniri = 999; Time.timeScale = 6; Guvende(g);
        float t = Time.time;
        while (g.AktifGemi < 4 && Time.time - t < 60) { Guvende(g); yield return null; }
        var aktif = g.Gemiler.Where(x => x != null && x.Canli).ToArray();
        float enYakin = float.MaxValue;
        foreach (var a in aktif) foreach (var b in aktif) if (a != b) enYakin = Mathf.Min(enYakin, Vector3.Distance(Vector3.ProjectOnPlane(a.transform.position, Vector3.up), Vector3.ProjectOnPlane(b.transform.position, Vector3.up)));
        Yaz(aktif.Length == 4 && aktif.Select(x => x.Serit).Distinct().Count() == 4 && enYakin >= 100, $"koyda aynı anda {aktif.Length} çıkarma gemisi, {aktif.Select(x => x.Serit).Distinct().Count()} ayrı şeritte; en yakın ikisi arası {enYakin:0} m");
        Time.timeScale = 1;
        { var gm = aktif.OrderBy(x => x.KiyiyaKalan).First(); var f = gm.transform.forward; Kamera(gm.transform.position + Vector3.up * 40 - f * 120, f); if (takip) takip.enabled = false; yield return null; Foto("03_filo"); if (takip) takip.enabled = true; }
        Time.timeScale = 6;

        // 4 · Yanaşan gemi 3 tank indirir; boşalan şeride yeni gemi
        Bolum5Gemi ilk = null; t = Time.time;
        while (ilk == null && Time.time - t < 120) { Guvende(g); ilk = g.Gemiler.FirstOrDefault(x => x != null && x.Hal == Bolum5Gemi.Durum.Indiriyor); yield return null; }
        int tank0 = g.KarayaCikan, ilkSerit = ilk != null ? ilk.Serit : -1, ilkSira = ilk != null ? ilk.Sira : -1, ilkIndi = ilk != null ? ilk.Indirilen : 0;
        bool foto2 = false;
        while (ilk != null && ilk.Hal == Bolum5Gemi.Durum.Indiriyor && Time.time - t < 160)
        {
            Guvende(g);
            if (!foto2 && ilk.Indirilen >= 2) { foto2 = true; Time.timeScale = 1; var f = ilk.transform.forward; if (takip) takip.enabled = false; Kamera(ilk.transform.position + f * 70 + Vector3.up * 25 + Vector3.Cross(Vector3.up, f) * 40, -f); yield return null; Foto("04_tank_iniyor"); if (takip) takip.enabled = true; Time.timeScale = 6; }
            yield return null;
        }
        int indi = ilk != null ? ilk.Indirilen : -1;
        Yaz(ilk != null && indi == 3 && ilk.Hal == Bolum5Gemi.Durum.Donuyor, $"kıyıya yanaşan gemi ({(ilk ? ilk.name : "yok")}) karaya {indi - ilkIndi + ilkIndi} tank indirdi ve boş döndü");
        yield return new WaitForSeconds(4f);
        var inenler = FindObjectsByType<Bolum5KaraTank>(FindObjectsSortMode.None).Where(x => x.name.StartsWith($"KaraTank_{ilkSira:00}_")).ToArray();
        Yaz(inenler.Length == 3 && inenler.All(x => x.Karada), $"inen 3 tank kumsalda, karada: {string.Join(", ", inenler.Select(x => $"{x.name} y={x.transform.position.y:0.0}"))}");
        var yeniSerit = g.Gemiler.FirstOrDefault(x => x != null && x.Serit == ilkSerit && x.Sira > ilkSira);
        Yaz(yeniSerit != null && Mathf.Abs(yeniSerit.KiyiyaKalan - 1100) < 50, $"boşalan şeride ({ilkSerit + 1}) yeni gemi 1100 m açıktan geldi: {(yeniSerit ? yeniSerit.name : "yok")}, kıyıya {(yeniSerit ? yeniSerit.KiyiyaKalan : -1):0} m");

        // 5 · Yaklaşırken vurulan gemi durur, hiç tank indiremez; 6 · yerine yenisi gelir ve o da indirir
        var vur = g.Gemiler.Where(x => x != null && x.Hal == Bolum5Gemi.Durum.Yaklasiyor).OrderBy(x => x.KiyiyaKalan).FirstOrDefault();
        int vurSerit = vur != null ? vur.Serit : -1, vurSira = vur != null ? vur.Sira : -1, durdu0 = g.DurdurulanGemi;
        if (vur != null) vur.makineliHasari.Vur(9999);
        yield return null; yield return null;
        Yaz(vur != null && vur.Hal == Bolum5Gemi.Durum.Durduruldu && g.DurdurulanGemi == durdu0 + 1 && vur.duman.isPlaying, $"makineliyle vurulan gemi ({(vur ? vur.name : "yok")}) durdu ve tütüyor");
        Vector3 vurKonum = vur != null ? vur.transform.position : Vector3.zero;
        yield return new WaitForSeconds(6f);
        Yaz(vur != null && vur.Indirilen == 0 && Vector3.Distance(Vector3.ProjectOnPlane(vur.transform.position - vurKonum, Vector3.up), Vector3.zero) < 1 && vur.transform.position.y < vurKonum.y - 1, $"durdurulan gemi yerinde kalıp batıyor, tank indiremedi (indirilen {(vur ? vur.Indirilen : -1)}, y {vurKonum.y:0.0} → {(vur ? vur.transform.position.y : 0):0.0})");
        Bolum5Gemi yerine = null; t = Time.time;
        while (yerine == null && Time.time - t < 20) { Guvende(g); yerine = g.Gemiler.FirstOrDefault(x => x != null && x.Serit == vurSerit && x.Sira > vurSira); yield return null; }
        Yaz(yerine != null, $"durdurulan geminin yerine aynı şeride yenisi geldi: {(yerine ? yerine.name : "yok")} ({Time.time - t:0} sn sonra)");
        t = Time.time;
        while (yerine != null && yerine.Indirilen == 0 && Time.time - t < 150) { Guvende(g); yield return null; }
        Yaz(yerine != null && yerine.Indirilen > 0, $"yeni gelen gemi de kıyıya yanaşıp tank indirdi ({(yerine ? yerine.Indirilen : 0)})");

        // İndirirken vurulan gemi kalan tanklarını indiremez
        Bolum5Gemi yarim = null; t = Time.time;
        while (yarim == null && Time.time - t < 150) { Guvende(g); yarim = g.Gemiler.FirstOrDefault(x => x != null && x.Hal == Bolum5Gemi.Durum.Indiriyor && x.Indirilen == 1); yield return null; }
        if (yarim != null) yarim.BombaIsabeti();
        int toplamOnce = g.KarayaCikan;
        yield return new WaitForSeconds(12f);
        Yaz(yarim != null && yarim.Hal == Bolum5Gemi.Durum.Durduruldu && yarim.Indirilen == 1, $"tank indirirken vurulan gemi durdu: 1 tank indi, kalan 2 tank gemide ({(yarim ? yarim.name : "yok")}, indirilen {(yarim ? yarim.Indirilen : -1)})");

        // 7 · Düşman uçakları gemileri korur ve oyuncuya saldırır
        Time.timeScale = 1;
        var ucaklar = g.Ucaklar.Where(x => x != null && x.Canli).ToArray();
        Yaz(ucaklar.Length == 2 && ucaklar.All(x => Vector3.Distance(Vector3.ProjectOnPlane(x.transform.position - g.FiloMerkezi, Vector3.up), Vector3.zero) < 900), $"koyda filoyu koruyan {ucaklar.Length} düşman uçağı tur atıyor");
        UcakHasari(2);
        int can0 = g.ucak.saglik.Can; t = Time.time; bool kovaladi = false;
        Vector3 bekleme = g.FiloMerkezi + new Vector3(250, 150, 0);
        while (Time.time - t < 45 && g.ucak.saglik.Can == can0) { Yerles(g, bekleme, Vector3.forward); kovaladi |= g.Ucaklar.Any(x => x != null && x.Kovaliyor); yield return null; }
        Yaz(kovaladi && g.ucak.saglik.Can < can0, $"düşman uçağı oyuncuyu kovaladı ve vurdu: uçak canı {can0} → {g.ucak.saglik.Can} ({Time.time - t:0.0} sn)");
        UcakHasari(0);
        var hedefUcak = g.Ucaklar.First(x => x != null && x.Canli); float y0 = hedefUcak.transform.position.y; int dus0 = g.DusurulenUcak, gelen0 = g.GelenUcak;
        hedefUcak.makineliHasari.Vur(500); yield return new WaitForSeconds(4f);
        Yaz(hedefUcak.Susturuldu && hedefUcak.duman.isPlaying && hedefUcak.transform.position.y >= y0 - 5 && g.DusurulenUcak == dus0 + 1, $"makineliyle vurulan düşman uçağı dumanla geri çekiliyor, düşmüyor: irtifa {y0:0} → {hedefUcak.transform.position.y:0} m");
        Time.timeScale = 6; t = Time.time;
        while (g.GelenUcak == gelen0 && Time.time - t < 40) { Guvende(g); yield return null; }
        Yaz(g.GelenUcak == gelen0 + 1, $"vurulan uçağın yerine yeni düşman uçağı geldi ({g.GelenUcak}/{g.toplamUcak})");
        Time.timeScale = 1;

        // Kilit + güdümlü bomba: tek bomba gemiyi durdurur, bomba kamerası açılır
        Bolum5Gemi bh = null; t = Time.time;
        while (bh == null && Time.time - t < 60) { Guvende(g); bh = g.Gemiler.Where(x => x != null && x.Hal == Bolum5Gemi.Durum.Yaklasiyor && x.KiyiyaKalan > 350).OrderBy(x => x.KiyiyaKalan).FirstOrDefault(); yield return null; }
        if (bh != null)
        {
            UcakHasari(0);
            Vector3 f = bh.transform.forward; Vector3 nokta() => bh.transform.position - f * 330 + Vector3.up * 140;
            Yerles(g, nokta(), f); Kamera(nokta(), f);
            float kt = Time.time;
            while (g.Kilit.Kilitli != bh && Time.time - kt < 6) { Yerles(g, nokta(), f); yield return null; }
            Yaz(g.Kilit.Kilitli == bh, $"gemi ekranda kalınca kilitlendi ({Time.time - kt:0.0} sn, {Vector3.Distance(nokta(), bh.transform.position):0} m, neden '{(g.Kilit.Kontrol(bh, out var nd) ? "" : nd)}')");
            Foto("05_gemi_kilitli");
            var kam = FindFirstObjectByType<Rota5BombaKamerasi>(); int iz0 = kam != null ? kam.IzlemeSayisi : -1, bomba0 = g.cephane.KalanBomba, durdu1 = g.DurdurulanGemi;
            bool birakti = g.yuk.Birak(out var bomba);
            Yaz(birakti && bomba != null && bomba.GetComponent<Bolum5GuduluBomba>() != null && bomba.GetComponent<Bolum5GuduluBomba>().hedef == bh, "kilitliyken bırakılan bomba gemiye güdümlü");
            yield return null; yield return null; yield return new WaitForSeconds(.3f);
            Yaz(kam != null && kam.IzlemeSayisi == iz0 + 1, $"bomba kamerası açıldı (izleme {iz0}→{(kam ? kam.IzlemeSayisi : -1)})");
            float bt = Time.time; while (bomba != null && Time.time - bt < 12) { Yerles(g, nokta(), f); yield return null; }
            yield return new WaitForSeconds(.4f);
            Yaz(bh.Hal == Bolum5Gemi.Durum.Durduruldu && g.DurdurulanGemi == durdu1 + 1 && g.cephane.KalanBomba == bomba0 - 1, $"tek bomba gemiyi durdurdu (bomba {bomba0}→{g.cephane.KalanBomba})");
            if (takip) takip.enabled = false; Kamera(bh.transform.position + Vector3.up * 30 - f * 90, f); yield return null; Foto("06_gemi_durdu"); if (takip) takip.enabled = true;
        }
        else Yaz(false, "kilit sınaması için açıkta gemi bulunamadı");

        // 8 · Karaya çıkan tank sayısı ekranda
        var tankYazi = GameObject.Find("KarayaCikanTank")?.GetComponent<Text>();
        Yaz(tankYazi != null && tankYazi.text.Contains($"{g.KarayaCikan}/{g.kayipSiniri}"), $"ekranda karaya çıkan tank: '{(tankYazi ? tankYazi.text : "yok")}' (sayaç {g.KarayaCikan})");
        Yaz(g.KarayaCikan == FindObjectsByType<Bolum5KaraTank>(FindObjectsSortMode.None).Length, $"sayaç sahnedeki karadaki tanklarla aynı: {g.KarayaCikan}");

        // 11 · İnsan yok: gemiden yalnız araç iner
        string[] yasak = { "insan", "asker", "pilot", "human", "soldier", "person", "crew", "murettebat" };
        var adlar = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(x => x.gameObject.scene == g.gameObject.scene).Select(x => x.name.ToLowerInvariant()).ToArray();
        var bulunan = adlar.Where(a => yasak.Any(a.Contains)).Distinct().ToArray();
        var inenTurler = FindObjectsByType<Bolum5KaraTank>(FindObjectsSortMode.None).Select(x => x.GetComponentsInChildren<Renderer>().Length).Distinct().ToArray();
        Yaz(bulunan.Length == 0, $"sahnede insan ya da mürettebat nesnesi yok ({adlar.Length} nesne tarandı{(bulunan.Length > 0 ? ": " + string.Join(",", bulunan) : "")}); gemiden yalnız Bolum5KaraTank iniyor");

        // 9 · 12 tank karaya çıkınca bölüm başarısız
        yield return Yukle(); g = G;
        Time.timeScale = 10; t = Time.time; bool erken = false;
        while (!g.Bitti && Time.time - t < 400) { Guvende(g); erken |= g.Bitti && g.KarayaCikan < 12; yield return null; }
        Time.timeScale = 1; yield return null; yield return new WaitForSeconds(.3f);
        var hud = FindFirstObjectByType<Bolum5HUD>();
        Yaz(g.Bitti && !g.Kazandi && g.KarayaCikan == 12 && g.Neden.StartsWith("KIYI DÜŞTÜ") && hud.baslik.text == "KIYI DÜŞTÜ" && hud.sonuc.activeInHierarchy, $"karaya 12 tank çıkınca başarısız: '{hud.baslik.text}' — {g.Neden}");
        var tankYazi2 = GameObject.Find("KarayaCikanTank")?.GetComponent<Text>();
        Yaz(tankYazi2 != null && tankYazi2.text.Contains("12/12"), $"başarısızlık anında ekranda: '{(tankYazi2 ? tankYazi2.text : "yok")}'");
        Foto("07_kiyi_dustu");
        var eski = g.gameObject.scene.handle; float bek = Time.realtimeSinceStartup;
        while (G != null && G.gameObject.scene.handle == eski && Time.realtimeSinceStartup - bek < 10) yield return null;
        yield return null; yield return null;
        Yaz(G != null && !G.Bitti && G.KarayaCikan == 0, $"bölüm {Time.realtimeSinceStartup - bek:0.0} sn sonra baştan başladı");

        // 10 · 12 geminin hepsi geldikten sonra kıyı düşmediyse bölüm tamamlanır
        yield return Yukle(); g = G;
        Time.timeScale = 10; t = Time.time; bool oncedenBitti = false;
        while (!g.Bitti && Time.time - t < 400)
        {
            Guvende(g);
            foreach (var gm in g.Gemiler.ToArray())
            {
                if (gm == null || !gm.Canli) continue;
                // İlk dört gemi birer tank indirdikten sonra, ötekiler kıyıya varmadan durdurulur.
                if (gm.Sira <= 4 ? gm.Indirilen >= 1 : gm.KiyiyaKalan < 300 && gm.Hal == Bolum5Gemi.Durum.Yaklasiyor) gm.BombaIsabeti();
            }
            yield return null;
            oncedenBitti |= g.Bitti && g.GelenGemi < 12;
        }
        Time.timeScale = 1; yield return null; yield return new WaitForSeconds(.3f);
        hud = FindFirstObjectByType<Bolum5HUD>();
        Yaz(g.Bitti && g.Kazandi && !oncedenBitti && g.GelenGemi == 12 && g.DurdurulanGemi == 12 && g.KarayaCikan == 4 && hud.baslik.text == "GÖREV TAMAM", $"12 gemi geldi, kıyı düşmedi: '{hud.baslik.text}' — gelen {g.GelenGemi}, durdurulan {g.DurdurulanGemi}, karaya çıkan {g.KarayaCikan}, süre {g.Sure:0} sn");
        Yaz(hud.istatistik.text.Contains("Karaya çıkan tank: 4/12") && hud.istatistik.text.Contains("Durdurulan gemi: 12/12"), "sonuç ekranında karaya çıkan tank ve durdurulan gemi yazıyor");
        Foto("08_gorev_tamam");

        // ---------- Hafta 11 · Düşman Hattı (kendi temiz sahnesinde)
        yield return Hafta11();
        yield return Tohumlar();
        yield return KisaBaslangic();

        Yaz(hata == 0, $"TOPLAM: {hata} hata");
        File.WriteAllText(Klasor + "/done.txt", hata == 0 ? "PASS" : "FAIL " + hata);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(hata == 0 ? 0 : 3);
#endif
    }
    // ================= Hafta 11 · Düşman Hattı
    static Vector3 Duz(Vector3 v) { v.y = 0; return v; }
    static bool Icinde(Vector3 p, Bolum5Yol ag) { foreach (var e in ag.Engeller) { if (e == null) continue; var b = e.Sinir; if (p.x > b.min.x && p.x < b.max.x && p.z > b.min.z && p.z < b.max.z) return true; } return false; }
    static float Uzunluk(System.Collections.Generic.List<Vector3> y) { float l = 0; for (int i = 1; i < y.Count; i++) l += Duz(y[i] - y[i - 1]).magnitude; return l; }
    static bool YolTemiz(System.Collections.Generic.List<Vector3> y, Bolum5Yol ag) { for (int i = 1; i < y.Count; i++) for (float k = 0; k <= 1; k += .02f) if (Icinde(Vector3.Lerp(y[i - 1], y[i], k), ag)) return false; return true; }

    IEnumerator Hafta11()
    {
        yield return Yukle(); var g = G;
        // Sınama boyunca kıyı düşmesin ve gemi akışı bitmesin (görev tamamlanırsa düşmanlar durur).
        g.kayipSiniri = 999; g.toplamGemi = 999; Guvende(g);
        var takip = Camera.main.GetComponent<UcakTakipKamerasi>();
        // --- Gemi durum makinesi: Açıkta → Yanaş → İndir → Çekil, koydan çıkar
        Time.timeScale = 6; float t = Time.time; Bolum5Gemi izlenen = null; string gecmis = ""; float uzak = 0; int cikan0 = g.CikanGemi; bool etiket = false;
        while (Time.time - t < 300)
        {
            Guvende(g);
            if (izlenen == null && gecmis == "") izlenen = g.Gemiler.FirstOrDefault(x => x != null && x.Hal == Bolum5Gemi.Durum.Acikta);
            if (izlenen != null) { gecmis = string.Join(" → ", izlenen.Gecmis); uzak = Duz(izlenen.transform.position - izlenen.Varis).magnitude; }
            else if (gecmis != "") break; // koydan çıktı, silindi
            etiket |= FindObjectsByType<Text>(FindObjectsSortMode.None).Any(x => x.name == "DurumEtiketi" && x.gameObject.activeInHierarchy && (x.text.Contains("· YANAŞ") || x.text.Contains("· AÇIKTA")));
            yield return null;
        }
        Yaz(gecmis.StartsWith("AÇIKTA → YANAŞ → İNDİR → ÇEKİL") && g.CikanGemi > cikan0, $"gemi durum makinesi: {gecmis}; koydan çıktı (kıyıdan {uzak:0} m, koydan çıkan {g.CikanGemi})");
        Yaz(etiket, "gemilerin üstünde durumları ekranda yazıyor (ör. 'GEMİ 3 · YANAŞ')");
        var batan = g.Gemiler.FirstOrDefault(x => x != null && x.Hal == Bolum5Gemi.Durum.Acikta) ?? g.Gemiler.FirstOrDefault(x => x != null && x.Canli);
        if (batan != null) batan.BombaIsabeti();
        Yaz(batan != null && batan.Gecmis.Last() == "BATTI", $"vurulan gemi her durumdan Battı'ya geçer: {(batan ? string.Join(" → ", batan.Gecmis) : "yok")}");
        Time.timeScale = 1;

        // --- Avcı: beş durum, görüş konisi, görüş hattı, ses, geri çekilme (avcı yerinde dondurularak sınanır)
        var u = g.Ucaklar.FirstOrDefault(x => x != null && x.Canli);
        if (u == null) { Yaz(false, "sınanacak avcı yok"); yield break; }
        foreach (var o in g.Ucaklar) if (o != null && o != u) { o.hasar = 0; o.gorusMenzili = 1; o.isitmeYaricapi = 1; } // ötekiler karışmasın
        float hiz0 = u.hiz, don0 = u.donusHizi; u.hiz = 0; u.donusHizi = 0; u.hasar = 0;
        Vector3 A0 = g.FiloMerkezi + new Vector3(0, 150, 0); u.transform.SetPositionAndRotation(A0, Quaternion.LookRotation(Vector3.right));
        yield return null;
        // Arkada: fark etmez
        t = Time.time; bool gordu = false;
        while (Time.time - t < 2.5f) { Yerles(g, u.transform.position - u.transform.forward * 250, -u.transform.forward); gordu |= u.Goruyor; yield return null; }
        Yaz(!gordu && u.Durum == Bolum5DusmanUcak.Hal.Devriye, $"avcı arkasındaki oyuncuyu görmüyor (250 m arkada, {(u.Gorur(g.ucak.fizikKoku.position, out var n1) ? "" : n1)}): durum {u.DurumAdi}");
        // Önünde: Devriye → Tespit → Takip → Ateş; ateşten önce nişan payı
        u.Gecmis.Clear(); u.Gecmis.Add("DEVRİYE");
        t = Time.time; float atesBasi = -1, ilkAtis = -1; int atis0 = u.AtisSayisi; u.hasar = 1;
        while (Time.time - t < 6)
        {
            Yerles(g, u.transform.position + u.transform.forward * 300, u.transform.forward);
            if (atesBasi < 0 && u.Durum == Bolum5DusmanUcak.Hal.Ates) atesBasi = Time.time;
            if (ilkAtis < 0 && u.AtisSayisi > atis0) { ilkAtis = Time.time; break; }
            yield return null;
        }
        string g1 = string.Join(" → ", u.Gecmis);
        Yaz(g1 == "DEVRİYE → TESPİT → TAKİP → ATEŞ", $"oyuncu burnunun önünde (300 m, konide): {g1}");
        if (takip) takip.enabled = false; Kamera(u.transform.position - u.transform.forward * 30 + Vector3.up * 6, u.transform.forward); yield return null; Foto("09_avci_ates"); if (takip) takip.enabled = true;
        Yaz(atesBasi > 0 && ilkAtis > 0 && ilkAtis - atesBasi >= u.nisanPayi - .02f, $"avcı ateşten önce {ilkAtis - atesBasi:0.00} sn burnunu oyuncuda tutuyor (niyetini belli ediyor), sonra ateş ediyor");
        u.hasar = 0;
        // Görüş hattı: geçidin içinde, oyuncu dağın arkasına geçince izini kaybeder
        int arazi = 1 << LayerMask.NameToLayer("Arazi");
        Vector3 A = Vector3.zero, B = Vector3.zero; bool bulundu = false;
        foreach (float z in new[] { -600f, -300f, -900f, 0f })
            foreach (float dx in new[] { 450f, -450f, 550f, -550f, 650f, -650f })
            {
                if (bulundu) break;
                float ax = Bolum5Harita.GecitX(z); Vector3 a = new Vector3(ax, Zemin(ax, z) + 150, z);
                Vector3 b = new Vector3(ax + dx, 0, z + 150); b.y = Zemin(b.x, b.z) + 40;
                if (Vector3.Distance(a, b) < u.gorusMenzili - 50 && Physics.Linecast(a, b, arazi)) { A = a; B = b; bulundu = true; }
            }
        if (bulundu)
        {
            Vector3 f = (B - A).normalized; u.transform.SetPositionAndRotation(A, Quaternion.LookRotation(f));
            Vector3 C = A + f * 90; u.Gecmis.Clear();
            t = Time.time; while (Time.time - t < 3 && u.Durum != Bolum5DusmanUcak.Hal.Takip) { Yerles(g, C, f); yield return null; }
            bool takipte = u.Durum == Bolum5DusmanUcak.Hal.Takip || u.Durum == Bolum5DusmanUcak.Hal.Ates;
            t = Time.time; bool hepGormedi = true;
            while (Time.time - t < u.izKayipSuresi + 1) { Yerles(g, B, f); if (Time.time - t > .2f) hepGormedi &= !u.Goruyor; yield return null; }
            Yaz(takipte && hepGormedi && u.Durum == Bolum5DusmanUcak.Hal.Devriye && Vector3.Angle(u.transform.forward, B - u.transform.position) < u.gorusAcisi, $"görüş hattı: konide ve {Vector3.Distance(A, B):0} m'deki oyuncu dağın arkasına geçince görülmedi, {u.izKayipSuresi:0} sn sonra iz kayboldu: {string.Join(" → ", u.Gecmis)}");
        }
        else Yaz(false, "görüş hattı sınaması için dağın kestiği iki nokta bulunamadı");
        // Ses: arkadaki oyuncu ateş edince avcı sesin geldiği yöne döner
        u.transform.SetPositionAndRotation(A0, Quaternion.LookRotation(Vector3.right)); u.donusHizi = don0; u.Gecmis.Clear(); u.Gecmis.Add("DEVRİYE");
        yield return null;
        Vector3 arka = A0 - Vector3.right * 320;
        for (int i = 0; i < 20; i++) { Yerles(g, arka, Vector3.left); u.transform.SetPositionAndRotation(A0, Quaternion.LookRotation(Vector3.right)); yield return null; }
        float aci0 = Vector3.Angle(u.transform.forward, arka - u.transform.position); bool once = u.Durum == Bolum5DusmanUcak.Hal.Devriye;
        var silah = g.cephane.silah; float ses0 = u.SonSesZamani;
        typeof(Rota5KanatSilahlari).GetMethod("Ates", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(silah, null);
        t = Time.time; while (Time.time - t < 2.5f) { Yerles(g, arka, Vector3.left); yield return null; }
        float aci1 = Vector3.Angle(u.transform.forward, arka - u.transform.position);
        Yaz(once && u.SonSesZamani > ses0 && u.Gecmis.Contains("TESPİT") && aci1 < aci0 - 60, $"oyuncu ateş edince arkadaki avcı sesi duydu ve döndü: açı {aci0:0}° → {aci1:0}° ({string.Join(" → ", u.Gecmis)})");
        // Can azalınca çatışmayı bırakıp gemilerin üstüne çekilir
        u.hiz = hiz0; u.Gecmis.Clear();
        t = Time.time; while (Time.time - t < 4 && !u.Kovaliyor) { Yerles(g, u.transform.position + u.transform.forward * 300, u.transform.forward); yield return null; }
        bool catismada = u.Kovaliyor;
        u.makineliHasari.Vur(Mathf.RoundToInt(u.makineliHasari.enCokCan * .65f)); yield return null;
        int atis1 = u.AtisSayisi; u.hasar = 1; float d0 = Duz(u.transform.position - g.FiloMerkezi).magnitude;
        t = Time.time; Time.timeScale = 3;
        while (Time.time - t < 20) { Yerles(g, u.transform.position + u.transform.forward * 300 + Vector3.up * 20, u.transform.forward); yield return null; }
        Time.timeScale = 1;
        float d1 = Duz(u.transform.position - g.FiloMerkezi).magnitude;
        Yaz(catismada && u.Durum == Bolum5DusmanUcak.Hal.GeriCekil && u.AtisSayisi == atis1 && !u.Susturuldu && d1 < 400, $"canı %{u.CanOrani * 100:0}'e inen avcı çatışmayı bıraktı, ateş etmedi ve gemilerin üstüne çekildi: filoya {d0:0} m → {d1:0} m ({string.Join(" → ", u.Gecmis)})");
        u.hasar = 0;

        // --- Tank yolu: A* ile toplanma noktasına; kaya ve enkazın etrafından dolaşır
        var ag = g.yol;
        int dolanan = 0, temiz = 0; string ayrinti = "";
        foreach (float x in Bolum5Harita.SeritX)
        {
            Vector3 bas = new Vector3(x, 0, Bolum5Harita.Kiyi(x) - 30), son = ag.ToplanmaYeri(0);
            var y = ag.Bul(bas, son, out int acilan);
            bool duzKapali = false; for (float k = 0; k <= 1; k += .01f) duzKapali |= Icinde(Vector3.Lerp(bas, son, k), ag);
            if (y != null && YolTemiz(y, ag)) temiz++;
            if (y != null && duzKapali && Uzunluk(y) > Duz(son - bas).magnitude + 2) dolanan++;
            ayrinti += $" şerit x{x:0}: düz {Duz(son - bas).magnitude:0} m{(duzKapali ? " (kayalık kesiyor)" : "")} → yol {(y != null ? Uzunluk(y) : 0):0} m, {acilan} kare açıldı;";
        }
        Yaz(temiz == 4 && dolanan >= 3, $"A*: dört şeritten toplanma noktasına yol bulundu, hiçbiri kaya/enkaz içinden geçmiyor; {dolanan} şeritte düz çizgiyi kayalık kesiyor, yol etrafından dolaşıyor.{ayrinti}");
        // Gerçek tank: rampadan inip yolu kendi bulur, toplanma noktasına varır
        Time.timeScale = 6; t = Time.time; Bolum5KaraTank tank = null;
        while (tank == null && Time.time - t < 200) { Guvende(g); tank = FindObjectsByType<Bolum5KaraTank>(FindObjectsSortMode.None).FirstOrDefault(x => x.Ag != null && x.Rota.Count > 1 && !x.Toplandi); yield return null; }
        bool icineGirdi = false; t = Time.time;
        // Yoluna kaya bırak: tank yeniden arar ve etrafından dolaşır
        GameObject yeniKaya = null; int plan0 = tank != null ? tank.YenidenPlan : 0; bool yeniYolTemiz = false;
        if (tank != null)
        {
            Time.timeScale = 1; yield return null;
            Vector3 onu = tank.transform.position; int idx = 0; float top = 0;
            for (int i = 1; i < tank.Rota.Count && top < 22; i++) { top += Duz(tank.Rota[i] - tank.Rota[i - 1]).magnitude; idx = i; }
            Vector3 kp = idx > 0 ? Vector3.Lerp(tank.Rota[idx - 1], tank.Rota[idx], .5f) : onu + tank.transform.forward * 20;
            if (Duz(kp - onu).magnitude < 12) kp = onu + tank.transform.forward * 18;
            yeniKaya = GameObject.CreatePrimitive(PrimitiveType.Sphere); yeniKaya.name = "TestKayasi"; yeniKaya.transform.position = new Vector3(kp.x, Zemin(kp.x, kp.z) + 2, kp.z); yeniKaya.transform.localScale = new Vector3(12, 6, 12);
            yeniKaya.AddComponent<Bolum5Engel>();
            yield return null; yield return null;
            yeniYolTemiz = tank.YenidenPlan > plan0 && tank.Rota.Count > 0 && YolTemiz(tank.Rota, ag);
            if (takip) takip.enabled = false; Kamera(tank.transform.position + Vector3.up * 45 - tank.transform.forward * 40, tank.transform.forward); yield return null; Foto("10_tank_yolu"); if (takip) takip.enabled = true;
            Time.timeScale = 6; t = Time.time;
            while (tank != null && !tank.Toplandi && Time.time - t < 160) { Guvende(g); icineGirdi |= Icinde(tank.transform.position, ag); yield return null; }
        }
        Yaz(tank != null && yeniKaya != null && yeniYolTemiz, $"tankın önüne kaya düşünce yolu yeniden aradı (plan {plan0}→{(tank ? tank.YenidenPlan : -1)}) ve yeni yol kayanın etrafından dolaşıyor");
        Yaz(tank != null && tank.Toplandi && !icineGirdi && Duz(tank.transform.position - tank.Hedef).magnitude < 3, $"tank toplanma noktasına kendi yolunu bularak vardı; hiçbir kayanın ya da enkazın içinden geçmedi ({(tank ? tank.name : "yok")})");
        if (yeniKaya != null) Destroy(yeniKaya);
        Time.timeScale = 1;
    }

    // ================= Kısa başlangıç (koya yaklaşık 10 sn) ve açıkta hazır bekleyen ilk dalga
    IEnumerator KisaBaslangic()
    {
        yield return Yukle(); var g = G;
        // İlk 4 gemi 600 m açıkta birlikte hazır; sıra tohumdan (IlkSira), sıra farkı açıkta bekleme süresinde
        var ilk = g.Gemiler.Where(x => x != null).OrderBy(x => x.Sira).ToArray(); bool plan = ilk.Length == 4 && g.GelenGemi == 4;
        for (int k = 0; plan && k < 4; k++)
        {
            float bekleme = g.PlanBekleme[k] - k * g.ilkGemiAraligi;
            plan = ilk[k].Serit == g.IlkSira[k] && bekleme > g.aciktaBekleme.x - .06f && bekleme < g.aciktaBekleme.y + .06f && Mathf.Abs(ilk[k].AciktaKalan + g.Sure - g.PlanBekleme[k]) < .5f;
        }
        Yaz(plan && ilk.All(x => x.Hal == Bolum5Gemi.Durum.Acikta && Mathf.Abs(x.KiyiyaKalan - 600) < 1), $"ilk dalga bölüm başlarken ({g.Sure:0.0}. sn) açıkta hazır: " + string.Join(", ", ilk.Select(x => $"gemi {x.Sira} şerit {x.Serit + 1} kıyıya {x.KiyiyaKalan:0} m, {x.AciktaKalan:0.0} sn bekler")));
        // Kartal Kayası geçidin koya açılan ucunda, sağda: uçuş çizgisini ve tankların yol ağını kapatmaz
        var kaya = GameObject.Find("KartalKayasi"); var kb = new Bounds(); float pay = -1;
        if (kaya != null)
        {
            var parcalar = kaya.GetComponentsInChildren<Renderer>(); kb = parcalar[0].bounds; foreach (var r in parcalar) kb.Encapsulate(r.bounds);
            pay = float.MaxValue; for (float z = kb.min.z; z <= kb.max.z; z += 5) pay = Mathf.Min(pay, kb.min.x - Bolum5Harita.GecitX(z));
        }
        Vector3 tepe = Camera.main.WorldToViewportPoint(new Vector3(kb.center.x, kb.max.y, kb.center.z)); bool ekranda = tepe.z > 0 && tepe.x > .5f && tepe.x < 1 && tepe.y > 0 && tepe.y < 1;
        Vector3 bas = g.ucak.fizikKoku.position, son = new Vector3(g.koyGirisi.position.x, bas.y, g.koyGirisi.position.z);
        bool engel = Physics.SphereCast(bas, 30, (son - bas).normalized, out var vurulan, Vector3.Distance(bas, son), 1 | 1 << LayerMask.NameToLayer("Arazi"), QueryTriggerInteraction.Ignore);
        Yaz(kaya != null && ekranda && kb.min.z > bas.z && kb.max.z < g.yol.zAraligi.x - g.yol.pay && pay >= Bolum5Harita.TabanYariGenislik && !engel, $"Kartal Kayası geçidin koya açılan ucunda, sağda; başlangıçta tepesi {(ekranda ? "ekranda" : "EKRAN DIŞINDA")} ({tepe.x:0.00}, {tepe.y:0.00}): z {kb.min.z:0}…{kb.max.z:0} (tankların yol ağı z {g.yol.zAraligi.x:0}'dan başlar), geçidin orta çizgisinden {pay:0} m uzakta, tepesi {kb.max.y:0} m; uçuş çizgisinin 30 m çevresi {(engel ? "KAPALI: " + vurulan.collider.name : "boş")}");
        // Tuşa basmadan: 8-12 sn'de koya çıkar, çarpmaz; çıkışta en az bir gemi kilit menzilinde
        float t = Time.time; while (!g.GecitGecildi && !g.Bitti && Time.time - t < 20) yield return null;
        float sure = g.Sure, menzil = Mathf.Min(900, g.Kilit.menzil); Vector3 p = g.ucak.fizikKoku.position;
        var uzaklik = g.Gemiler.Where(x => x != null && x.Canli).Select(x => Vector3.Distance(p, x.NisanNoktasi)).OrderBy(m => m).ToArray();
        int kilitlenir = g.Gemiler.Count(x => x != null && x.Canli && g.Kilit.Kontrol(x, out _));
        Foto("11_koya_cikis");
        Yaz(g.GecitGecildi && sure >= 8 && sure <= 12, $"tuşa basmadan koya çıkış {sure:0.0} sn (8-12 sn arası olmalı), hız {g.ucus.Hiz * 3.6f:0} km/sa");
        Yaz(g.GecitGecildi && !g.Bitti && !g.kaza.HasCrashed, $"koya kadar çarpma yok: yerden {p.y - Zemin(p.x, p.z):0} m, uçak canı {g.ucak.saglik.Can}{(g.Bitti ? " — " + g.Neden : "")}");
        Yaz(uzaklik.Length > 0 && uzaklik[0] <= menzil && kilitlenir > 0, $"koya çıkışta {uzaklik.Count(m => m <= menzil)} gemi {menzil:0} m kilit menzilinde (en yakını {(uzaklik.Length > 0 ? uzaklik[0] : -1):0} m), {kilitlenir} gemi kilitlenebilir");
    }

    IEnumerator Tohumlar()
    {
        // Tohum ekranda; aynı tohum aynı düzen; yeni başlatma yeni tohum
        yield return Yukle(); var g = G;
        var tohumYazi = GameObject.Find("Tohum")?.GetComponent<Text>();
        yield return null;
        Yaz(tohumYazi != null && tohumYazi.text.Contains(g.Tohum.ToString()), $"tohum ekranda: '{(tohumYazi ? tohumYazi.text : "yok")}'");
        int t1 = g.Tohum; string d1 = g.Duzen; string gercek1 = "";
        yield return IlkGemiler(g, s => gercek1 = s);
        Bolum5Gorev.SonrakiTohum = t1;
        yield return Yukle(); g = G;
        string d2 = g.Duzen; string gercek2 = ""; int t2 = g.Tohum;
        yield return IlkGemiler(g, s => gercek2 = s);
        Yaz(t2 == t1 && d2 == d1 && gercek1 == gercek2 && gercek1 != "", $"aynı tohum ({t1}) aynı düzeni kurdu: {gercek1}");
        yield return Yukle(); g = G;
        Yaz(g.Tohum != t1 && g.Duzen != d1, $"yeni başlatmada yeni tohum: {t1} → {g.Tohum}; düzen farklı");
        Debug.Log("[Bolum5Dogrulama] düzen 1: " + d1);
    }

    IEnumerator IlkGemiler(Bolum5Gorev g, System.Action<string> sonuc)
    {
        Time.timeScale = 8; float t = Time.time;
        while (g.GelenGemi < 4 && Time.time - t < 80) { Guvende(g); yield return null; }
        Time.timeScale = 1;
        sonuc(string.Join(" | ", g.Gemiler.Where(x => x != null && x.Sira <= 4).OrderBy(x => x.Sira).Select(x => $"gemi {x.Sira}: şerit {x.Serit + 1}, yanaşma x={x.Varis.x:0}, açıkta {g.PlanBekleme[x.Sira - 1]:0.0} sn")));
    }

}
