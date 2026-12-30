using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bölüm 4 otomatik Play kontrolü (yalnız Editor batch testinde oluşturulur, sahnede yoktur).
// Sonuçları ve ekran görüntülerini proje kökündeki Bolum4Checks/ klasörüne yazar.
public sealed class Bolum4Dogrulama : MonoBehaviour
{
    public static string Klasor = "Bolum4Checks";
    readonly StringBuilder log = new StringBuilder();
    int hata;

    void Awake() { DontDestroyOnLoad(gameObject); Directory.CreateDirectory(Klasor); }
    void Start() { StartCoroutine(Calistir()); }

    void Yaz(bool ok, string s) { if (!ok) hata++; log.AppendLine((ok ? "PASS: " : "FAIL: ") + s); File.WriteAllText(Klasor + "/result.txt", log.ToString()); Debug.Log("[Bolum4Dogrulama] " + (ok ? "PASS " : "FAIL ") + s); }

    static Bolum4Gorev G => FindFirstObjectByType<Bolum4Gorev>();
    static Bolum4Dusman D(string ad) => FindObjectsByType<Bolum4Dusman>(FindObjectsSortMode.None).First(d => d.name == ad);

    IEnumerator Yukle()
    {
        SceneManager.LoadScene(Bolum4Menu.ScenePath); yield return null; yield return null;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = Camera.main; c.planeDistance = .5f; }
    }

    void Foto(string ad)
    {
        var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24); var onceki = cam.targetTexture;
        cam.targetTexture = rt; cam.Render(); cam.targetTexture = onceki;
        RenderTexture.active = rt; var t = new Texture2D(1600, 900, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); t.Apply(); RenderTexture.active = null;
        File.WriteAllBytes($"{Klasor}/{ad}.png", t.EncodeToPNG()); Destroy(t); rt.Release(); Destroy(rt);
    }

    static float Agl(Vector3 p) { var t = Terrain.activeTerrain; return p.y - t.SampleHeight(p) - t.transform.position.y; }

    void Takip(Bolum4Gorev g, float yukseklik, float geri)
    {
        var rb = g.ucak.govde; rb.isKinematic = true;
        Vector3 yon = g.tren.ray.Yon(g.tren.Ilerleme);
        Vector3 p = g.tren.Konum - yon * geri + Vector3.up * yukseklik;
        rb.transform.SetPositionAndRotation(p, Quaternion.LookRotation(yon));
    }

    IEnumerator Calistir()
    {
        Time.timeScale = 1;
        // ---------- A: başlangıç, bomba, makineli, cephane, tren durdu
        yield return Yukle();
        var g = G;
        Yaz(g != null && g.tren != null && g.dusmanlar.Length == 6 && new[] { Bolum4Dusman.Tur.Tank, Bolum4Dusman.Tur.Ucaksavar, Bolum4Dusman.Tur.Ucak }.All(t => g.dusmanlar.Count(d => d.tur == t) == 2), $"sahne: görev, tren ve 6 düşman, her türden 2 ({g.dusmanlar.Count(d => d.tur == Bolum4Dusman.Tur.Tank)} tank, {g.dusmanlar.Count(d => d.tur == Bolum4Dusman.Tur.Ucaksavar)} uçaksavar, {g.dusmanlar.Count(d => d.tur == Bolum4Dusman.Tur.Ucak)} uçak)");
        Yaz(PrefabOrnekSayisi() == 6, $"her düşman bir prefab örneği (sahne dosyasında Tank/Ucaksavar/DusmanUcak örneği: {PrefabOrnekSayisi()})");
        Yaz(Mathf.Abs(g.tren.HesaplananSure - 60) <= 3, $"hesaplanan varış süresi {g.tren.HesaplananSure:0.0} sn (hat {g.tren.ray.Uzunluk:0} m, {g.tren.Hiz * 3.6f:0} km/sa)");
        float trenUzaklik = Vector3.Distance(g.ucak.fizikKoku.position, g.tren.Konum);
        yield return new WaitForSeconds(3f);
        var u = g.ucak.fizikKoku.position;
        Yaz(!g.Bitti && Agl(u) > 40 && g.ucus.Hiz > 18 && !g.ucus.Yerde, $"uçak trenin üstünde havada başladı: başlangıçta trene {trenUzaklik:0} m, 3 sn sonra yerden {Agl(u):0} m, hız {g.ucus.Hiz * 3.6f:0} km/sa");
        Foto("01_baslangic");
        Yaz(g.cephane.KalanMermi == 1200 && g.cephane.KalanBomba == 10, $"cephane: {g.cephane.KalanMermi} mermi, {g.cephane.KalanBomba} bomba");

        // Düşmanlar yan yana değil: bir bomba yalnız bir hedefi susturur
        float enYakin = float.MaxValue; string cift = ""; const float yaricap = 25f;
        foreach (var x in g.dusmanlar) foreach (var y in g.dusmanlar)
            if (x != y && x.tur != Bolum4Dusman.Tur.Ucak && y.tur != Bolum4Dusman.Tur.Ucak) { float m = Vector3.Distance(x.transform.position, y.transform.position); if (m < enYakin) { enYakin = m; cift = x.name + "–" + y.name; } }
        Yaz(enYakin > 2 * yaricap + 20, $"yer düşmanları yan yana değil: en yakın ikisi {cift} {enYakin:0} m (bomba yarıçapı {yaricap:0} m)");

        // Yer düşmanları rayın hiçbir kolunun üstünde değil
        float rayaEnYakin = float.MaxValue; string rayAd = "";
        foreach (var x in g.dusmanlar) if (x.tur != Bolum4Dusman.Tur.Ucak) { g.tren.ray.EnYakin(x.transform.position, out float yu); if (yu < rayaEnYakin) { rayaEnYakin = yu; rayAd = x.name; } }
        Yaz(rayaEnYakin > 30, $"yer düşmanları raydan uzak: en yakını {rayAd} {rayaEnYakin:0} m");
        var kalanYazi = GameObject.Find("KalanDusman")?.GetComponent<UnityEngine.UI.Text>();
        Yaz(kalanYazi != null && kalanYazi.text.Contains("6/6"), $"HUD kalan düşman: '{(kalanYazi ? kalanYazi.text : "yok")}'");
        // Kilit + zincir: 1. bölgede tank ve uçaksavar; ilkine bomba, 2 sn sonra diğerine kilit, ona da bomba
        var t1 = D("Tank_1"); var aa1 = D("Ucaksavar_1");
        yield return KilitZincir(g, t1, aa1, g.bolgeAraliklari[0].x + 265, "1. bölge");
        Yaz(t1.duman != null && t1.duman.isPlaying, "susan tank tütüyor");
        Yaz(kalanYazi != null && kalanYazi.text.Contains("4/6") && kalanYazi.text.Contains("TANK 1") && kalanYazi.text.Contains("UÇAKSAVAR 1"), $"HUD susan düşmanları düşürdü: '{(kalanYazi ? kalanYazi.text : "yok")}'");
        Vector3 orta = t1.transform.position;
        var cam = Camera.main; var takip = cam.GetComponent<UcakTakipKamerasi>(); if (takip) takip.enabled = false;
        cam.transform.position = orta + new Vector3(30, 22, -30); cam.transform.LookAt(orta);
        yield return new WaitForSeconds(.5f); Foto("02_tank_bomba"); if (takip) takip.enabled = true;
        // Uzaktaki tank
        var k1 = D("Tank_2");
        yield return KilitTek(g, k1, g.bolgeAraliklari[2].x + 330, "3. bölge tankı (uzaktan)", 420, 260);
        // Hareket eden düşman uçağı: üstünden kilit, güdümlü bomba yakınlık tapasıyla
        var du = D("DusmanUcak_2");
        yield return KilitUcak(g, du, "düşman uçağı");
        Vector3 hedefOrta = k1.transform.position;
        int mermiSayisi = 0; float ft = Time.time;
        while (Time.time - ft < 4) { foreach (var m in FindObjectsByType<Mermi>(FindObjectsSortMode.None)) if (Vector3.Distance(m.transform.position, hedefOrta) < 15) mermiSayisi++; yield return null; }
        Yaz(mermiSayisi == 0, "susturulan tanklardan 4 sn boyunca mermi çıkmadı");
        g.ucak.govde.isKinematic = false;

        // Makineli: tankı makineli susturmaz, uçaksavarı susturur
        var aa = D("Ucaksavar_2"); aa.belirmeS = 0; yield return null; yield return null;
        var tankHasar = t1.GetComponent<Rota5TopHasari>();
        Yaz(tankHasar == null, "tankta makineli hasar alıcısı yok: tank yalnız bombayla susar");
        aa.makineliHasari.Vur(500); yield return null; yield return null;
        Yaz(aa.Susturuldu, "uçaksavar makineli hasarıyla sustu");
        int mermiOnce = FindObjectsByType<Mermi>(FindObjectsSortMode.None).Length;
        int canOnce = g.ucak.saglik.Can; Takip(g, 30, 0); yield return new WaitForSeconds(2f);
        Yaz(g.ucak.saglik.Can == canOnce, $"susturulan uçaksavar artık ateş etmiyor (uçak canı {canOnce} → {g.ucak.saglik.Can})");

        // Cephane sıfır: silah kapanır
        var alan = typeof(Rota5KanatSilahlari).GetField("<AtisSayisi>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        alan.SetValue(g.cephane.silah, g.cephane.silah.AtisSayisi + 1200);
        yield return new WaitForFixedUpdate(); yield return null;
        Yaz(g.cephane.KalanMermi == 0 && !g.cephane.silah.enabled, "mermi 0 olunca makineli kapandı (ateş etmez)");
        for (int i = 0; i < 20 && g.cephane.KalanBomba > 0; i++) g.yuk.Birak(out _); bool ucuncu = g.yuk.Birak(out _);
        Yaz(g.cephane.KalanBomba == 0 && !ucuncu, "bomba 0 olunca B ile bomba çıkmaz");

        // Tren durdu
        g.ucak.govde.isKinematic = false;
        g.tren.Saglik.Vur(9999); yield return null; yield return new WaitForSeconds(.3f);
        var hud = FindFirstObjectByType<Bolum4HUD>();
        Yaz(g.Bitti && !g.Kazandi && g.Neden == "TREN DURDU" && hud.sonuc.activeInHierarchy && hud.baslik.text == "TREN DURDU", $"başarısızlık 1: '{hud.baslik.text}' / {g.Neden}");
        Foto("03_tren_durdu");
        // Bölüm baştan başlar
        var eskiSahne = g.gameObject.scene.handle; float bekle = Time.realtimeSinceStartup;
        while (G != null && G.gameObject.scene.handle == eskiSahne && Time.realtimeSinceStartup - bekle < 10) yield return null;
        yield return null; yield return null;
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = Camera.main; c.planeDistance = .5f; }
        g = G;
        Yaz(g != null && !g.Bitti && g.tren.Saglik.Can == 200, $"bölüm {Time.realtimeSinceStartup - bekle:0.0} sn sonra baştan başladı");

        // ---------- B: vuruldun
        yield return new WaitForSeconds(1f);
        g.ucak.saglik.Vur(9999); yield return new WaitForSeconds(.3f);
        hud = FindFirstObjectByType<Bolum4HUD>();
        Yaz(g.Bitti && g.Neden == "VURULDUN" && hud.baslik.text == "VURULDUN", $"başarısızlık 2: '{hud.baslik.text}'");

        // ---------- C: gerçek çatışma (düşmanlar açık): düşman ateşi treni ve alçaktaki uçağı vurur
        yield return Yukle(); g = G;
        Time.timeScale = 4;
        float trenCan0 = g.tren.Saglik.Can; int ucakCan0 = g.ucak.saglik.Can; float sBolge2 = g.bolgeAraliklari[1].x;
        bool foto = false;
        while (!g.Bitti && g.tren.Ilerleme < g.bolgeAraliklari[0].y + 200)
        {
            Takip(g, 45, 60);
            if (!foto && g.AktifBolge == 0 && g.dusmanlar.Any(d => d.bolge == 0 && d.Belirdi))
            {
                yield return new WaitForSeconds(2f);
                if (!g.Bitti) { Time.timeScale = 1; Foto("04_ates_bolgesi_1"); Time.timeScale = 4; foto = true; }
            }
            yield return null;
        }
        Yaz(g.tren.Saglik.Can < trenCan0, $"tanklar treni vurdu: tren canı {trenCan0} → {g.tren.Saglik.Can}");
        Yaz(g.ucak.saglik.Can < ucakCan0, $"uçaksavar alçaktaki uçağı vurdu: uçak canı {ucakCan0} → {g.ucak.saglik.Can}");
        // Yüksekte güvende
        if (!g.Bitti)
        {
            var aa3 = g.dusmanlar.First(d => d.tur == Bolum4Dusman.Tur.Ucaksavar && d.bolge == 0);
            int c0 = g.ucak.saglik.Can; float t0 = Time.time;
            while (!g.Bitti && Time.time - t0 < 6) { var rb = g.ucak.govde; rb.isKinematic = true; rb.position = aa3.transform.position + new Vector3(80, 380, 0); rb.transform.position = rb.position; yield return null; }
            Yaz(g.ucak.saglik.Can == c0, $"uçaksavarın üstünde 380 m yüksekte 6 sn: uçak canı değişmedi ({c0} → {g.ucak.saglik.Can})");
        }
        // Düşman uçakları (1. dalga) ikisine de ateş eder
        while (!g.Bitti && g.tren.Ilerleme < sBolge2 + 30) { Takip(g, 60, 80); yield return null; }
        trenCan0 = g.tren.Saglik.Can; ucakCan0 = g.ucak.saglik.Can;
        float bt = Time.time; bool f2 = false;
        while (!g.Bitti && Time.time - bt < 40) { Takip(g, 60, 80); if (!f2 && Time.time - bt > 12) { Time.timeScale = 1; var ucaklar = g.dusmanlar.Where(d => d.tur == Bolum4Dusman.Tur.Ucak && d.Belirdi).ToArray(); if (ucaklar.Length > 0) { var takip2 = Camera.main.GetComponent<UcakTakipKamerasi>(); if (takip2) takip2.enabled = false; Camera.main.transform.position = ucaklar[0].transform.position - ucaklar[0].transform.forward * 30 + Vector3.up * 8; Camera.main.transform.LookAt(ucaklar[0].transform); yield return null; Foto("05_dusman_ucagi"); if (takip2) takip2.enabled = true; } Time.timeScale = 4; f2 = true; } yield return null; }
        var dalga1 = g.dusmanlar.Where(d => d.tur == Bolum4Dusman.Tur.Ucak && d.bolge == 1).ToArray();
        Yaz(dalga1.All(d => d.Belirdi), "1. dalga düşman uçakları viyadükte belirdi");
        Yaz(g.tren.Saglik.Can < trenCan0 || g.ucak.saglik.Can < ucakCan0, $"viyadük bölgesinde düşman ateşi: tren {trenCan0}→{g.tren.Saglik.Can}, uçak {ucakCan0}→{g.ucak.saglik.Can}");
        // Vurulan düşman uçağı dumanla geri çekilir, düşmez
        var hedefUcak = dalga1.FirstOrDefault(d => !d.Susturuldu);
        if (hedefUcak != null && !g.Bitti)
        {
            float y0 = hedefUcak.transform.position.y; hedefUcak.makineliHasari.Vur(500); yield return new WaitForSeconds(4f);
            Yaz(hedefUcak.Susturuldu && hedefUcak.duman.isPlaying && hedefUcak.transform.position.y >= y0 - 5, $"vurulan düşman uçağı dumanla geri çekiliyor: irtifa {y0:0} → {hedefUcak.transform.position.y:0} m");
        }
        Time.timeScale = 1;

        // ---------- D: düşmanlar kapalı: 5 dakikada varış, üsse dönüş, Görev tamam
        yield return Yukle(); g = G;
        foreach (var d in g.dusmanlar) d.gameObject.SetActive(false);
        Time.timeScale = 10; float baslangic = g.Sure; bool vfoto = false;
        while (!g.tren.Vardi && g.Sure < 400)
        {
            Takip(g, 70, 90);
            if (!vfoto && g.tren.Ilerleme > (g.bolgeAraliklari[1].x + g.bolgeAraliklari[1].y) / 2) { Time.timeScale = 1; yield return new WaitForSeconds(.6f); Foto("06_viyaduk"); Time.timeScale = 10; vfoto = true; }
            yield return null;
        }
        float varis = g.Sure - baslangic;
        Yaz(g.tren.Vardi && Mathf.Abs(varis - 60) <= 3, $"düşmanlar kapalıyken tren güvenli bölgeye {varis:0.0} sn'de vardı (60 ± 3)");
        Time.timeScale = 1; yield return null; yield return null;
        Yaz(g.Durum == Bolum4Gorev.Asama.UsseDon && g.GorevMetni.Contains("ÜSSE DÖN"), $"görev metni: {g.GorevMetni}");
        Takip(g, 40, 30); yield return new WaitForSeconds(.5f); Foto("07_guvenli_bolge");
        var rbu = g.ucak.govde; rbu.isKinematic = true; rbu.transform.position = g.us.position + new Vector3(0, 300, 600);
        yield return new WaitForSeconds(.5f);
        Yaz(!g.Bitti, "üssün uzağındayken görev bitmedi");
        rbu.transform.position = g.us.position + new Vector3(100, 60, 0); yield return null; yield return null; yield return new WaitForSeconds(.3f);
        hud = FindFirstObjectByType<Bolum4HUD>();
        Yaz(g.Bitti && g.Kazandi && hud.sonuc.activeInHierarchy && hud.baslik.text == "GÖREV TAMAM", $"üsse varınca: '{hud.baslik.text}' — {hud.istatistik.text.Replace("\n", " | ")}");
        Foto("08_gorev_tamam");

        Yaz(hata == 0, $"TOPLAM: {hata} hata");
        File.WriteAllText(Klasor + "/done.txt", hata == 0 ? "PASS" : "FAIL " + hata);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(hata == 0 ? 0 : 3);
#endif
    }

    Vector3 nokta, ileri;
    void Yerles(Bolum4Gorev g) { var rb = g.ucak.govde; rb.isKinematic = true; rb.transform.SetPositionAndRotation(nokta, Quaternion.LookRotation(ileri)); }

    float sonKilitSuresi;
    static string Dosya(string ad) => new string(ad.Where(char.IsLetterOrDigit).ToArray());

    IEnumerator Kilitlen(Bolum4Gorev g, string ad, System.Action her = null, float sure = 6)
    {
        float kt = Time.time; bool foto = false;
        while (g.Kilit.Kilitli == null && Time.time - kt < sure)
        {
            if (her != null) her(); else Yerles(g);
            if (!foto && g.Kilit.Aday != null && g.Kilit.Ilerleme > .3f) { foto = true; Foto("02b_kilitleniyor_" + Dosya(ad)); }
            yield return null;
        }
        sonKilitSuresi = Time.time - kt;
    }

    // Kilitliyken bomba bırakır; güdümü ve kilidin çözülmesini denetler.
    Bomba Birak(Bolum4Gorev g, string ad, out int izOnce, out Rota5BombaKamerasi kam)
    {
        kam = FindFirstObjectByType<Rota5BombaKamerasi>(); izOnce = kam != null ? kam.IzlemeSayisi : -1;
        var hedef = g.Kilit.Kilitli;
        bool birakti = g.yuk.Birak(out var gb);
        var gd = gb != null ? gb.GetComponent<Bolum4GuduluBomba>() : null;
        Yaz(birakti && gd != null && hedef != null && gd.hedef == hedef.transform, $"{ad}: kilitliyken bırakılan bomba {(hedef != null ? hedef.name : "?")} hedefine güdümlü");
        Yaz(g.Kilit.Kilitli == null && hedef != null && g.Kilit.BombaYolda(hedef), $"{ad}: bomba bırakılınca kilit çözüldü, hedef 'bomba yolda'");
        return gb;
    }

    IEnumerator KameraKontrol(string ad, Bomba gb, int izOnce, Rota5BombaKamerasi kam)
    {
        yield return null; yield return null; yield return new WaitForSeconds(.3f);
        Yaz(kam != null && kam.IzlemeSayisi == izOnce + 1 && (gb == null || kam.Izlenen == gb), $"{ad}: bomba kamerası açıldı ve bu bombayı izliyor (izleme {izOnce}→{(kam != null ? kam.IzlemeSayisi : -1)})");
        if (gb != null) Foto("02d_bomba_kamerasi_" + Dosya(ad));
    }

    void Konumla(Bolum4Gorev g, Vector3 hedef, float s, float geriM, float yukM)
    {
        ileri = Vector3.ProjectOnPlane(g.tren.ray.Yon(s), Vector3.up).normalized;
        nokta = hedef - ileri * geriM + Vector3.up * yukM;
        Yerles(g);
        var cam = Camera.main; cam.transform.position = nokta - ileri * 13 + Vector3.up * 4.5f; cam.transform.LookAt(nokta + ileri * 2.5f);
    }

    IEnumerator KilitTek(Bolum4Gorev g, Bolum4Dusman a, float s, string ad, float geriM = 320, float yukM = 140)
    {
        a.belirmeS = 0; yield return null; yield return null;
        Konumla(g, a.transform.position, s, geriM, yukM);
        yield return Kilitlen(g, ad);
        Yaz(g.Kilit.Kilitli == a, $"{ad}: ekranda kalınca kilitlendi ({sonKilitSuresi:0.0} sn, mesafe {Vector3.Distance(nokta, a.transform.position):0} m, kilitli {(g.Kilit.Kilitli ? g.Kilit.Kilitli.name : "yok")}, neden '{(g.Kilit.Kontrol(a, out var nd) ? "" : nd)}')");
        int bombaOnce = g.cephane.KalanBomba, susanOnce = g.Susturulan;
        var gb = Birak(g, ad, out int iz, out var kam);
        yield return KameraKontrol(ad, gb, iz, kam);
        float bt0 = Time.time; while (gb != null && Time.time - bt0 < 12) { Yerles(g); yield return null; }
        yield return new WaitForSeconds(.5f);
        Yaz(a.Susturuldu && g.Susturulan == susanOnce + 1 && g.cephane.KalanBomba == bombaOnce - 1, $"{ad}: tek bomba hedefi susturdu (bomba {bombaOnce}→{g.cephane.KalanBomba})");
        Yaz(g.Kilit.Kilitli == null, $"{ad}: susan hedeften kilit kalktı");
    }

    IEnumerator KilitZincir(Bolum4Gorev g, Bolum4Dusman a, Bolum4Dusman b, float s, string ad)
    {
        a.belirmeS = 0; b.belirmeS = 0; yield return null; yield return null;
        Konumla(g, (a.transform.position + b.transform.position) / 2, s, 420, 170);
        yield return Kilitlen(g, ad);
        var ilk = g.Kilit.Kilitli;
        Yaz(ilk == a || ilk == b, $"{ad}: ilk hedefe kilitlendi ({sonKilitSuresi:0.0} sn, {(ilk ? ilk.name : "yok")}, görünür {a.name}={g.Kilit.Gorunur(a)} {b.name}={g.Kilit.Gorunur(b)})");
        int bombaOnce = g.cephane.KalanBomba;
        var gb1 = Birak(g, ad + " 1. bomba", out int iz1, out var kam);
        yield return KameraKontrol(ad + " 1. bomba", gb1, iz1, kam);
        var digeri = ilk == a ? b : a; float zt = Time.time;
        while (g.Kilit.Kilitli == null && Time.time - zt < 3) { Yerles(g); yield return null; }
        Yaz(g.Kilit.Kilitli == digeri, $"{ad}: bırakıştan ~{Time.time - zt + .3f:0.0} sn sonra kilit diğer hedefe geçti ({(g.Kilit.Kilitli ? g.Kilit.Kilitli.name : "yok")})");
        if (g.Kilit.Kilitli != null) Foto("02e_zincir_kilit_" + Dosya(ad));
        Bomba gb2 = null;
        if (g.Kilit.Kilitli != null) { gb2 = Birak(g, ad + " 2. bomba", out int iz2, out kam); yield return KameraKontrol(ad + " 2. bomba", gb2, iz2, kam); }
        float bt0 = Time.time; while ((gb1 != null || gb2 != null) && Time.time - bt0 < 14) { Yerles(g); yield return null; }
        yield return new WaitForSeconds(.5f);
        Yaz(a.Susturuldu && b.Susturuldu && g.cephane.KalanBomba == bombaOnce - 2, $"{ad}: iki bomba, iki hedef sustu ({a.name}={a.Susturuldu}, {b.name}={b.Susturuldu}, bomba {bombaOnce}→{g.cephane.KalanBomba})");
    }

    IEnumerator KilitUcak(Bolum4Gorev g, Bolum4Dusman u, string ad)
    {
        u.belirmeS = 0; yield return null; yield return null;
        // Oyuncu düşman uçağının arkasında ve 100 m üstünde, aynı yöne uçar.
        System.Action takipEt = () =>
        {
            Vector3 f = Vector3.ProjectOnPlane(u.transform.forward, Vector3.up); if (f.sqrMagnitude < .01f) f = Vector3.forward; f.Normalize();
            ileri = f; nokta = u.transform.position - f * 300 + Vector3.up * 100; Yerles(g);
        };
        yield return Kilitlen(g, ad, takipEt, 8);
        string neden; bool gor = g.Kilit.Kontrol(u, out neden);
        Yaz(g.Kilit.Kilitli == u, $"{ad}: uçan düşman uçağına üstünden kilitlendi ({sonKilitSuresi:0.0} sn, {(g.Kilit.Kilitli ? g.Kilit.Kilitli.name : "yok")}, görünür={gor} '{neden}')");
        if (g.Kilit.Kilitli != u) yield break;
        int susanOnce = g.Susturulan;
        var gb = Birak(g, ad, out int iz, out var kam);
        yield return KameraKontrol(ad, gb, iz, kam);
        float bt0 = Time.time; float enYakin = float.MaxValue;
        while (gb != null && Time.time - bt0 < 14) { takipEt(); enYakin = Mathf.Min(enYakin, Vector3.Distance(gb.transform.position, u.transform.position)); yield return null; }
        yield return new WaitForSeconds(.5f);
        Yaz(u.Susturuldu && g.Susturulan == susanOnce + 1, $"{ad}: tek bomba uçağı vurdu, dumanla geri çekiliyor (bombanın en yakın geçişi {enYakin:0.0} m)");
    }

    // Play'de prefab bağı okunamaz; kaydedilmiş sahne dosyasındaki PrefabInstance kayıtları sayılır.
    static int PrefabOrnekSayisi()
    {
        string sahne = File.ReadAllText(Bolum4Menu.ScenePath); int n = 0;
        foreach (var ad in new[] { "Tank", "Ucaksavar", "DusmanUcak" })
        {
            var meta = File.ReadAllText($"Assets/Bolum4/Prefablar/{ad}.prefab.meta");
            var guid = System.Text.RegularExpressions.Regex.Match(meta, @"guid: (\w+)").Groups[1].Value;
            n += System.Text.RegularExpressions.Regex.Matches(sahne, @"m_SourcePrefab: \{fileID: 100100000, guid: " + guid).Count;
        }
        return n;
    }
}
