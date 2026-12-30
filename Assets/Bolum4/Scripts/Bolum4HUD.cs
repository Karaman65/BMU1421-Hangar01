using UnityEngine;
using UnityEngine.UI;

// Ekranda hep beş bilgi: uçağın canı, trenin canı, mermi ve bomba, güvenli bölgeye kalan süre, o anki görev.
// Bölüm 3'ün kokpit göstergeleri (hız, irtifa, gaz, pusula, radar) aynen sürer.
[DisallowMultipleComponent]
public sealed class Bolum4HUD : MonoBehaviour
{
    public Bolum4Gorev gorev;
    public SortieHUD kokpit;
    public Camera kamera;
    public DalisGostergesi dalis;
    public GameObject sonuc; public Text baslik, aciklama, istatistik; public Button tekrar, menu;
    public RectTransform hedef; public Text hedefYazi;

    Text ucakYazi, trenYazi, cephaneYazi, sureYazi, gorevYazi, bildirim, kalanYazi;
    int oncekiKalan = -1; float kalanParlama;
    RectTransform ucakBar, trenBar, kilitKok; Image[] kilitKoseler; Text kilitYazi;
    float bildirimSonu; bool sonucGosterildi;
    const float BarGenislik = 200;

    void Awake() { Kur(); }

    void OnEnable()
    {
        if (gorev != null) { gorev.Degisti += Guncel; gorev.Bildirim += Bildir; }
        if (tekrar != null) tekrar.onClick.AddListener(Tekrar);
        if (menu != null) menu.onClick.AddListener(Menu);
    }
    void OnDisable()
    {
        if (gorev != null) { gorev.Degisti -= Guncel; gorev.Bildirim -= Bildir; }
        if (tekrar != null) tekrar.onClick.RemoveListener(Tekrar);
        if (menu != null) menu.onClick.RemoveListener(Menu);
    }
    void Tekrar() => gorev.Yeniden();
    void Menu() { Time.timeScale = 1; HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene); }

    static Font Yazi() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    Text Etiket(Transform parent, string ad, Vector2 pos, Vector2 boyut, int punto, TextAnchor hiza, Color renk)
    {
        var go = new GameObject(ad, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1); r.anchoredPosition = pos; r.sizeDelta = boyut;
        var t = go.AddComponent<Text>(); t.font = Yazi(); t.fontSize = punto; t.alignment = hiza; t.color = renk; t.raycastTarget = false; t.supportRichText = true;
        go.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, .8f);
        return t;
    }

    RectTransform Bar(Transform parent, string ad, Vector2 pos, Color renk)
    {
        var arka = new GameObject(ad + "Arka", typeof(RectTransform), typeof(Image)); arka.transform.SetParent(parent, false);
        var ar = (RectTransform)arka.transform; ar.anchorMin = ar.anchorMax = new Vector2(0, 1); ar.pivot = new Vector2(0, 1); ar.anchoredPosition = pos; ar.sizeDelta = new Vector2(BarGenislik, 10);
        var ai = arka.GetComponent<Image>(); ai.color = new Color(0, 0, 0, .55f); ai.raycastTarget = false;
        var on = new GameObject(ad, typeof(RectTransform), typeof(Image)); on.transform.SetParent(arka.transform, false);
        var r = (RectTransform)on.transform; r.anchorMin = r.anchorMax = new Vector2(0, .5f); r.pivot = new Vector2(0, .5f); r.anchoredPosition = Vector2.zero; r.sizeDelta = new Vector2(BarGenislik, 10);
        var i = on.GetComponent<Image>(); i.color = renk; i.raycastTarget = false;
        return r;
    }

    void Kur()
    {
        if (ucakYazi != null) return;
        var panel = new GameObject("Bolum4Panel", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(transform, false);
        // Pusulanın hemen altında, üst ortada: kokpit saatleri, pano ve bomba kamerasıyla çakışmaz.
        var pr = (RectTransform)panel.transform; pr.anchorMin = pr.anchorMax = new Vector2(.5f, .5f); pr.pivot = new Vector2(.5f, 1); pr.anchoredPosition = new Vector2(0, 388); pr.sizeDelta = new Vector2(800, 128);
        var img = panel.GetComponent<Image>(); img.color = new Color(.07f, .08f, .06f, .58f); img.raycastTarget = false;
        var acik = new Color(.95f, .92f, .8f);
        ucakYazi = Etiket(panel.transform, "UcakCani", new Vector2(16, -4), new Vector2(200, 26), 19, TextAnchor.MiddleLeft, acik);
        ucakBar = Bar(panel.transform, "UcakBar", new Vector2(178, -12), new Color(.45f, .85f, .4f));
        trenYazi = Etiket(panel.transform, "TrenCani", new Vector2(412, -4), new Vector2(200, 26), 19, TextAnchor.MiddleLeft, acik);
        trenBar = Bar(panel.transform, "TrenBar", new Vector2(574, -12), new Color(.95f, .7f, .3f));
        cephaneYazi = Etiket(panel.transform, "Cephane", new Vector2(16, -34), new Vector2(390, 26), 19, TextAnchor.MiddleLeft, acik);
        sureYazi = Etiket(panel.transform, "KalanSure", new Vector2(412, -34), new Vector2(380, 26), 19, TextAnchor.MiddleLeft, acik);
        kalanYazi = Etiket(panel.transform, "KalanDusman", new Vector2(16, -64), new Vector2(770, 26), 19, TextAnchor.MiddleLeft, acik);
        gorevYazi = Etiket(panel.transform, "Gorev", new Vector2(16, -94), new Vector2(770, 30), 18, TextAnchor.MiddleLeft, new Color(1, .85f, .45f));
        bildirim = Etiket(transform, "Bolum4Bildirim", Vector2.zero, new Vector2(1000, 60), 34, TextAnchor.MiddleCenter, new Color(1, .9f, .55f));
        var br = bildirim.rectTransform; br.anchorMin = br.anchorMax = new Vector2(.5f, .5f); br.pivot = new Vector2(.5f, .5f); br.anchoredPosition = new Vector2(0, 150);
        bildirim.text = "";
        // Hedef kilidi çerçevesi: dört köşe + yazı
        var kk = new GameObject("Bolum4KilitCercevesi", typeof(RectTransform)); kk.transform.SetParent(transform, false);
        kilitKok = (RectTransform)kk.transform; kilitKok.anchorMin = kilitKok.anchorMax = new Vector2(.5f, .5f); kilitKok.sizeDelta = new Vector2(80, 80);
        kilitKoseler = new Image[8];
        for (int i = 0; i < 4; i++)
        {
            Vector2 kose = new Vector2(i % 2 == 0 ? 0 : 1, i < 2 ? 0 : 1);
            for (int j = 0; j < 2; j++)
            {
                var b = new GameObject("Kose", typeof(RectTransform), typeof(Image)); b.transform.SetParent(kilitKok, false);
                var r = (RectTransform)b.transform; r.anchorMin = r.anchorMax = r.pivot = kose; r.anchoredPosition = Vector2.zero;
                r.sizeDelta = j == 0 ? new Vector2(22, 4) : new Vector2(4, 22);
                var koseImg = b.GetComponent<Image>(); koseImg.raycastTarget = false; kilitKoseler[i * 2 + j] = koseImg;
            }
        }
        kilitYazi = Etiket(kilitKok, "KilitYazi", Vector2.zero, new Vector2(260, 26), 17, TextAnchor.UpperCenter, Color.white);
        var kr = kilitYazi.rectTransform; kr.anchorMin = kr.anchorMax = new Vector2(.5f, 0); kr.pivot = new Vector2(.5f, 1); kr.anchoredPosition = new Vector2(0, -6);
        kk.SetActive(false);
        // Bölüm 3'ün uyarı yazısı panelin altına iner.
        if (kokpit != null && kokpit.warning != null) kokpit.warning.rectTransform.anchoredPosition = new Vector2(0, 218);
    }

    void Bildir(string s) { if (bildirim == null) return; bildirim.text = s; bildirimSonu = Time.unscaledTime + 2.8f; }

    void Guncel() { if (gorev.Bitti && !sonucGosterildi) Sonuc(); }

    void Sonuc()
    {
        sonucGosterildi = true;
        if (sonuc == null) return;
        sonuc.SetActive(true); sonuc.transform.SetAsLastSibling();
        if (baslik != null) baslik.text = gorev.Kazandi ? "GÖREV TAMAM" : gorev.Neden.StartsWith("TREN") ? "TREN DURDU" : "VURULDUN";
        if (aciklama != null) aciklama.text = "BÖLÜM 4 / KURŞUN DAĞLARI";
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        if (tekrar != null) tekrar.Select();
        SonucMetni();
    }

    void SonucMetni()
    {
        if (istatistik == null) return;
        var c = gorev.cephane; var t = gorev.tren.Saglik;
        string satir = $"{gorev.Neden}\n\nTrenin kalan canı: {t.Can}/{TrenEnCok}\nSusturulan ateş kaynağı: {gorev.Susturulan}/{gorev.ToplamDusman}\nKalan cephane: {c.KalanMermi} mermi, {c.KalanBomba} bomba\nGörev süresi: {gorev.Sure:0} sn";
        if (!gorev.Kazandi) satir += $"\n\nBölüm {Mathf.CeilToInt(Mathf.Max(0, gorev.YenidenBaslamaKalan))} sn içinde baştan başlıyor…";
        istatistik.text = satir;
    }

    int trenEnCok = -1;
    int TrenEnCok { get { if (trenEnCok < 0) trenEnCok = Mathf.Max(1, gorev.tren.Saglik.Can); return trenEnCok; } }

    void Start() { _ = TrenEnCok; }

    void LateUpdate()
    {
        if (gorev == null) return;
        if (dalis != null) { dalis.enabled = !gorev.Bitti; if (dalis.panel != null) dalis.panel.gameObject.SetActive(!gorev.Bitti); if (gorev.Bitti && dalis.impact != null) dalis.impact.gameObject.SetActive(false); }
        var f = gorev.ucus; var u = gorev.ucak; var c = gorev.cephane; var tren = gorev.tren;

        // 1-5: zorunlu bilgiler
        int can = u.saglik.Can; float uo = can / (float)Mathf.Max(1, gorev.ucakEnCokCan);
        ucakYazi.text = $"UÇAK CANI   <b>{can}</b>"; ucakBar.sizeDelta = new Vector2(BarGenislik * Mathf.Clamp01(uo), 10);
        ucakBar.GetComponent<Image>().color = Color.Lerp(new Color(.95f, .25f, .2f), new Color(.45f, .85f, .4f), uo);
        int tc = tren.Saglik.Can; float to = tc / (float)TrenEnCok;
        trenYazi.text = $"TREN CANI   <b>{tc}</b>"; trenBar.sizeDelta = new Vector2(BarGenislik * Mathf.Clamp01(to), 10);
        trenBar.GetComponent<Image>().color = Color.Lerp(new Color(.95f, .25f, .2f), new Color(.95f, .7f, .3f), to);
        int mermi = c.KalanMermi;
        cephaneYazi.text = $"MERMİ <b>{(mermi > 0 ? mermi.ToString() : "<color=#ff5544>0</color>")}</b>/{c.mermiSiniri}    BOMBA <b>{c.KalanBomba}</b>/{c.bombaSiniri}";
        int s = Mathf.CeilToInt(tren.KalanSure);
        sureYazi.text = tren.Vardi ? "GÜVENLİ BÖLGE   <b>TREN VARDI</b>" : $"GÜVENLİ BÖLGEYE   <b>{s / 60}:{s % 60:00}</b>";
        // Kalan düşman: biri susunca satır kısa süre yeşil yanar.
        int kT = 0, kA = 0, kU = 0;
        foreach (var d in gorev.dusmanlar) if (d != null && !d.Susturuldu) { if (d.tur == Bolum4Dusman.Tur.Tank) kT++; else if (d.tur == Bolum4Dusman.Tur.Ucaksavar) kA++; else kU++; }
        int kalanDusman = kT + kA + kU;
        if (oncekiKalan >= 0 && kalanDusman < oncekiKalan) kalanParlama = 2.5f;
        oncekiKalan = kalanDusman; kalanParlama = Mathf.Max(0, kalanParlama - Time.unscaledDeltaTime);
        kalanYazi.text = $"KALAN DÜŞMAN   <b>{kalanDusman}/{gorev.ToplamDusman}</b>     TANK {kT}  ·  UÇAKSAVAR {kA}  ·  UÇAK {kU}";
        kalanYazi.color = kalanParlama > 0 && Mathf.Repeat(kalanParlama, .5f) > .2f ? new Color(.45f, 1f, .45f) : new Color(.95f, .92f, .8f);
        gorevYazi.text = "GÖREV: " + gorev.GorevMetni + (gorev.Durum == Bolum4Gorev.Asama.UsseDon ? $"\nÜS: {gorev.UsMesafesi:0} m — üs üstünde {gorev.usYuksekligi:0} m altına in" : "");
        if (bildirim != null) { float kalan = bildirimSonu - Time.unscaledTime; var col = bildirim.color; col.a = Mathf.Clamp01(kalan / .6f); bildirim.color = col; }
        if (gorev.Bitti && !gorev.Kazandi && sonucGosterildi) SonucMetni();
        KilitGuncelle();

        // Bölüm 3 kokpit göstergeleri
        if (kokpit == null || f == null) return;
        float speed = f.Hiz * 3.6f;
        kokpit.speedText.text = $"{speed:000}\n<size=13>km/h</size>";
        kokpit.altitudeText.text = $"{Mathf.Max(0, f.transform.position.y):0000}\n<size=13>METRE</size>";
        kokpit.throttleText.text = $"GAZ {f.Gaz * 100:0}%";
        kokpit.speedNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(speed / 180) * 270);
        kokpit.altitudeNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(f.transform.position.y / 1000) * 270);
        kokpit.throttleKnob.anchoredPosition = new Vector2(0, Mathf.Lerp(-60, 60, f.Gaz));
        float yaw = f.transform.eulerAngles.y; kokpit.headingText.text = $"{yaw:000}°"; kokpit.compassTape.anchoredPosition = new Vector2(-yaw * 2, 0);
        kokpit.timerText.text = tren.Vardi ? "--:--" : $"{s / 60:00}:{s % 60:00}";
        kokpit.timerText.color = !tren.Vardi && s <= 20 ? Color.red : new Color(.2f, .18f, .12f);
        kokpit.missionText.fontSize = 17;
        kokpit.missionText.text = $"SUSTURULAN {gorev.Susturulan}/{gorev.ToplamDusman}\nMERMİ {mermi}  BOMBA {c.KalanBomba}";
        kokpit.scoreText.text = can.ToString();
        kokpit.prompt.text = gorev.GorevMetni;
        bool alcak = AlcakAtesAltinda();
        kokpit.warning.gameObject.SetActive(!gorev.Bitti && alcak);
        kokpit.warning.text = "UÇAKSAVAR MENZİLİ — ALÇAKTASIN"; kokpit.warning.color = new Color(1, .5f, .25f, .8f + .2f * Mathf.Sin(Time.time * 5));
        if (hedef != null)
        {
            hedef.gameObject.SetActive(!gorev.Bitti);
            var h = HedefNoktasi(out string ad);
            Marker(hedef, h); if (hedefYazi != null) hedefYazi.text = ad;
        }
        if (kokpit.radarGun != null) Blip(kokpit.radarGun, tren.Konum);
        if (kokpit.radarBase != null && gorev.us != null) Blip(kokpit.radarBase, gorev.us.position);
    }

    void KilitGuncelle()
    {
        if (kilitKok == null) return;
        var k = gorev.Kilit; var d = k != null ? (k.Kilitli != null ? k.Kilitli : k.Aday) : null;
        bool engelli = false;
        if (d == null && k != null && k.Engelli != null) { d = k.Engelli; engelli = true; }
        var cam = kamera != null ? kamera : Camera.main;
        if (!gorev.Bitti && d == null && k != null && k.EkranDisi != null && cam != null) { YonOku(cam, k.EkranDisi); return; }
        if (gorev.Bitti || d == null || cam == null) { kilitKok.gameObject.SetActive(false); return; }
        Vector3 v = cam.WorldToViewportPoint(d.transform.position + Vector3.up * 2f);
        if (v.z <= 0) { kilitKok.gameObject.SetActive(false); return; }
        kilitKok.gameObject.SetActive(true);
        var size = ((RectTransform)transform).rect.size;
        kilitKok.anchoredPosition = new Vector2((v.x - .5f) * size.x, (v.y - .5f) * size.y);
        if (engelli)
        {
            kilitKok.sizeDelta = new Vector2(96, 96);
            var gri = new Color(.75f, .75f, .72f, .6f);
            foreach (var img in kilitKoseler) img.color = gri;
            kilitYazi.color = gri; kilitYazi.text = "KİLİT YOK · " + k.EngelNedeni;
            return;
        }
        bool kilitli = k.Kilitli != null; float p = k.Ilerleme;
        float boy = kilitli ? 62 + Mathf.Sin(Time.unscaledTime * 10) * 4 : Mathf.Lerp(120, 66, p);
        kilitKok.sizeDelta = new Vector2(boy, boy);
        var renk = kilitli ? new Color(1f, .25f, .2f) : new Color(1f, .85f, .3f, .55f + .45f * p);
        foreach (var img in kilitKoseler) img.color = renk;
        int bomba = gorev.cephane != null ? gorev.cephane.KalanBomba : 0;
        kilitYazi.color = renk;
        string ad = Bolum4BombaKilidi.Ad(d);
        kilitYazi.text = kilitli ? (bomba > 0 ? $"{ad} KİLİTLİ · B" : $"{ad} KİLİTLİ · BOMBA YOK") : $"{ad} · KİLİTLENİYOR %{p * 100:0}";
    }

    // Ekran dışındaki tank: çerçeve ekran kenarına, tankın yönüne yapışır.
    void YonOku(Camera cam, Bolum4Dusman d)
    {
        Vector3 v = cam.WorldToViewportPoint(d.transform.position + Vector3.up * 2f);
        Vector2 yon = new Vector2(v.x - .5f, v.y - .5f);
        if (v.z < 0) yon = -yon; // arkada: görüntü ters döner
        if (yon.sqrMagnitude < 1e-6f) yon = Vector2.down;
        float olcek = .42f / Mathf.Max(Mathf.Abs(yon.x), Mathf.Abs(yon.y));
        Vector2 kenar = yon * olcek; // ekranın %8 içinde
        var size = ((RectTransform)transform).rect.size;
        kilitKok.gameObject.SetActive(true);
        kilitKok.anchoredPosition = new Vector2(kenar.x * size.x, kenar.y * size.y);
        kilitKok.sizeDelta = new Vector2(54, 54);
        var renk = new Color(1f, .6f, .2f, .65f + .35f * Mathf.Sin(Time.unscaledTime * 6));
        foreach (var img in kilitKoseler) img.color = renk;
        float m = Vector3.Distance(gorev.ucak.fizikKoku.position, d.transform.position);
        string ok = Mathf.Abs(yon.x) > Mathf.Abs(yon.y) ? (yon.x > 0 ? "→" : "←") : (yon.y > 0 ? "↑" : "↓");
        kilitYazi.color = renk; kilitYazi.text = $"{Bolum4BombaKilidi.Ad(d)} {ok} {m:0} m · O YÖNE DÖN";
    }

    bool AlcakAtesAltinda()
    {
        foreach (var d in gorev.dusmanlar)
            if (d != null && d.tur == Bolum4Dusman.Tur.Ucaksavar && d.Belirdi && !d.Susturuldu && Vector3.Distance(d.transform.position, gorev.ucak.fizikKoku.position) < d.menzil)
            {
                var t = Terrain.activeTerrain; var p = gorev.ucak.fizikKoku.position;
                float agl = t != null ? p.y - t.SampleHeight(p) - t.transform.position.y : p.y;
                if (agl < d.alcakIrtifa) return true;
            }
        return false;
    }

    Vector3 HedefNoktasi(out string ad)
    {
        if (gorev.Durum == Bolum4Gorev.Asama.UsseDon) { ad = "ÜS / DÖNÜŞ"; return gorev.us.position + Vector3.up * 30; }
        Bolum4Dusman best = null; float bd = float.MaxValue; Vector3 p = gorev.ucak.fizikKoku.position;
        foreach (var d in gorev.dusmanlar)
        {
            if (d == null || !d.Belirdi || d.Susturuldu) continue;
            float dist = Vector3.Distance(d.transform.position, p); if (dist < bd) { bd = dist; best = d; }
        }
        if (best != null) { ad = (best.tur == Bolum4Dusman.Tur.Tank ? "TANK" : best.tur == Bolum4Dusman.Tur.Ucaksavar ? "UÇAKSAVAR" : "DÜŞMAN UÇAĞI") + $" {bd:0} m"; return best.transform.position + Vector3.up * 4; }
        ad = "TREN"; return gorev.tren.Konum + Vector3.up * 6;
    }

    void Blip(RectTransform r, Vector3 point)
    {
        Vector3 f = Vector3.ProjectOnPlane(gorev.ucus.transform.forward, Vector3.up); if (f.sqrMagnitude < .01f) f = Vector3.forward;
        var p = Quaternion.Inverse(Quaternion.LookRotation(f)) * (point - gorev.ucus.transform.position);
        r.anchoredPosition = Vector2.ClampMagnitude(new Vector2(p.x, p.z) / 1000 * 66, 66);
    }

    void Marker(RectTransform r, Vector3 p)
    {
        if (kamera == null) return;
        var v = kamera.WorldToViewportPoint(p); if (v.z < 0) { v.x = 1 - v.x; v.y = .5f; }
        var size = ((RectTransform)transform).rect.size;
        r.anchoredPosition = new Vector2((Mathf.Clamp(v.x, .2f, .8f) - .5f) * size.x, (Mathf.Clamp(v.y, .25f, .78f) - .5f) * size.y);
    }
}
