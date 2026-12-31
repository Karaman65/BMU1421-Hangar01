using UnityEngine;
using UnityEngine.UI;

// Bölüm 5 ekranı: uçağın canı, KARAYA ÇIKAN TANK x/12, mermi ve bomba, gelen/durdurulan gemi, o anki görev.
// Hedef kilidi çerçevesi ve ekran dışındaki gemi için kenar oku Bölüm 4'teki gibidir. Bölüm 3'ün kokpit göstergeleri sürer.
// Bölüm 6 (gorev.kokpit): göstergeler köşelere dağılır (ortada yalnız nişangâh), "arkanda avcı" uyarısı, Esc menüsü,
// radarda ve işaretlerde dost bakır üçgen / düşman gri altıgen.
// Hafta 11: düzenin tohumu panelde; her geminin ve avcının üstünde o anki durumu yazar (AÇIKTA/YANAŞ/İNDİR/ÇEKİL, DEVRİYE/TESPİT/TAKİP/ATEŞ/GERİ ÇEKİL).
[DisallowMultipleComponent]
public sealed class Bolum5HUD : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public SortieHUD kokpit;
    public Camera kamera;
    public DalisGostergesi dalis;
    public GameObject sonuc; public Text baslik, aciklama, istatistik; public Button tekrar, menu;
    public RectTransform hedef; public Text hedefYazi;

    Text ucakYazi, tankYazi, cephaneYazi, gemiYazi, gorevYazi, bildirim, kilitYazi, tohumYazi;
    readonly System.Collections.Generic.List<Text> etiketler = new System.Collections.Generic.List<Text>(); RectTransform etiketKok;
    RectTransform ucakBar, tankBar, kilitKok; Image[] kilitKoseler;
    float bildirimSonu, tankParlama; bool sonucGosterildi; int oncekiTank = -1;
    const float BarGenislik = 200;

    public Text TankYazisi => tankYazi;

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
        var panel = new GameObject("Bolum5Panel", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(transform, false);
        var pr = (RectTransform)panel.transform; pr.anchorMin = pr.anchorMax = new Vector2(.5f, .5f); pr.pivot = new Vector2(.5f, 1); pr.anchoredPosition = new Vector2(0, 388); pr.sizeDelta = new Vector2(820, 98);
        var img = panel.GetComponent<Image>(); img.color = new Color(.07f, .08f, .06f, .58f); img.raycastTarget = false;
        var acik = new Color(.95f, .92f, .8f);
        ucakYazi = Etiket(panel.transform, "UcakCani", new Vector2(16, -4), new Vector2(200, 26), 19, TextAnchor.MiddleLeft, acik);
        ucakBar = Bar(panel.transform, "UcakBar", new Vector2(178, -12), new Color(.45f, .85f, .4f));
        tankYazi = Etiket(panel.transform, "KarayaCikanTank", new Vector2(412, -4), new Vector2(260, 26), 19, TextAnchor.MiddleLeft, acik);
        tankBar = Bar(panel.transform, "TankBar", new Vector2(612, -12), new Color(.95f, .3f, .25f));
        cephaneYazi = Etiket(panel.transform, "Cephane", new Vector2(16, -34), new Vector2(390, 26), 19, TextAnchor.MiddleLeft, acik);
        gemiYazi = Etiket(panel.transform, "Gemiler", new Vector2(412, -34), new Vector2(400, 26), 19, TextAnchor.MiddleLeft, acik);
        gorevYazi = Etiket(panel.transform, "Gorev", new Vector2(16, -64), new Vector2(660, 30), 18, TextAnchor.MiddleLeft, new Color(1, .85f, .45f));
        tohumYazi = Etiket(panel.transform, "Tohum", new Vector2(660, -64), new Vector2(150, 30), 17, TextAnchor.MiddleRight, new Color(.7f, .9f, 1f));
        var ek = new GameObject("Bolum5DurumEtiketleri", typeof(RectTransform)); ek.transform.SetParent(transform, false); etiketKok = (RectTransform)ek.transform;
        etiketKok.anchorMin = etiketKok.anchorMax = new Vector2(.5f, .5f); etiketKok.sizeDelta = Vector2.zero; etiketKok.SetAsFirstSibling();
        bildirim = Etiket(transform, "Bolum5Bildirim", Vector2.zero, new Vector2(1000, 60), 34, TextAnchor.MiddleCenter, new Color(1, .9f, .55f));
        var br = bildirim.rectTransform; br.anchorMin = br.anchorMax = new Vector2(.5f, .5f); br.pivot = new Vector2(.5f, .5f); br.anchoredPosition = new Vector2(0, 165);
        bildirim.text = "";
        var kk = new GameObject("Bolum5KilitCercevesi", typeof(RectTransform)); kk.transform.SetParent(transform, false);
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
        kilitYazi = Etiket(kilitKok, "KilitYazi", Vector2.zero, new Vector2(300, 26), 17, TextAnchor.UpperCenter, Color.white);
        var kr = kilitYazi.rectTransform; kr.anchorMin = kr.anchorMax = new Vector2(.5f, 0); kr.pivot = new Vector2(.5f, 1); kr.anchoredPosition = new Vector2(0, -6);
        kk.SetActive(false);
        if (gorev != null && gorev.kokpit) KokpitDuzeni(panel);
        if (kokpit != null && kokpit.warning != null) kokpit.warning.rectTransform.anchoredPosition = new Vector2(0, 235);
    }

    // ---------- Bölüm 6 · Kokpit düzeni
    bool Kokpit => gorev != null && gorev.kokpit;
    RectTransform sagBlok, radarOyuncu; readonly System.Collections.Generic.List<Image> radarDusman = new System.Collections.Generic.List<Image>();
    public RectTransform SolBlok { get; private set; }
    public RectTransform SagBlok => sagBlok;
    public Bolum6Duraklat Duraklatma { get; private set; }
    public Bolum7IsiHaritasi KaraKutuPaneli { get; private set; }
    public Bolum7Onam Onam { get; private set; }
    public RectTransform RadarOyuncu => radarOyuncu;
    public System.Collections.Generic.IReadOnlyList<Image> RadarDusmanlari => radarDusman;

    void KokpitDuzeni(GameObject panel)
    {
        // Sol üst köşe: can, mermi ve bomba. Sağ üst köşe: hedef (karaya çıkan tank), gemiler, tohum. Orta boş: yalnız nişangâh.
        SolBlok = (RectTransform)panel.transform; SolBlok.name = "Bolum6SolUst";
        SolBlok.anchorMin = SolBlok.anchorMax = new Vector2(0, 1); SolBlok.pivot = new Vector2(0, 1); SolBlok.anchoredPosition = new Vector2(372, -130); SolBlok.sizeDelta = new Vector2(430, 70);
        var sag = new GameObject("Bolum6SagUst", typeof(RectTransform), typeof(Image)); sag.transform.SetParent(transform, false);
        sagBlok = (RectTransform)sag.transform; sagBlok.anchorMin = sagBlok.anchorMax = new Vector2(1, 1); sagBlok.pivot = new Vector2(1, 1); sagBlok.anchoredPosition = new Vector2(-372, -130); sagBlok.sizeDelta = new Vector2(480, 70);
        var si = sag.GetComponent<Image>(); si.color = panel.GetComponent<Image>().color; si.raycastTarget = false;
        void Tasi(Graphic g, Vector2 pos, Vector2 boyut) { var r = g.rectTransform; r.SetParent(sagBlok, false); r.anchoredPosition = pos; r.sizeDelta = boyut; }
        Tasi(tankYazi, new Vector2(12, -4), new Vector2(262, 26));
        tankBar.parent.SetParent(sagBlok, false); ((RectTransform)tankBar.parent).anchoredPosition = new Vector2(270, -12);
        Tasi(gemiYazi, new Vector2(12, -34), new Vector2(340, 26));
        Tasi(tohumYazi, new Vector2(330, -34), new Vector2(140, 26)); tohumYazi.alignment = TextAnchor.MiddleRight; tohumYazi.fontSize = 16;
        gorevYazi.gameObject.SetActive(false); // görev metni altta, kokpitin istem satırında
        // Dalış kâğıdı (DALIŞ / AGL / BOMBA): sol kenarda, görev kâğıdının hemen altında. Bölüm 1-5'te sahnedeki yerinde kalır.
        if (KagitSolda) dalis.panel.rectTransform.anchoredPosition = new Vector2(176, 22);
        // Köşe bloklarının altında, ekranın ortasından uzakta: bildirim ve "arkanda avcı" uyarısı
        bildirim.rectTransform.anchoredPosition = new Vector2(0, 294); bildirim.rectTransform.sizeDelta = new Vector2(1000, 56); bildirim.fontSize = 30;
        if (kokpit != null && kokpit.warning != null) { var w = kokpit.warning.rectTransform; w.anchorMin = w.anchorMax = new Vector2(.5f, .5f); w.pivot = new Vector2(.5f, .5f); w.anchoredPosition = new Vector2(0, 240); w.sizeDelta = new Vector2(900, 40); }
        Duraklatma = gameObject.AddComponent<Bolum6Duraklat>(); Duraklatma.gorev = gorev;
        if (gorev.denge)
        {
            // Bölüm 7: kara kutu paneli (Esc → KARA KUTU) ve uçuş başında onam ekranı
            KaraKutuPaneli = gameObject.AddComponent<Bolum7IsiHaritasi>(); KaraKutuPaneli.gorev = gorev;
            Duraklatma.DengeEkle(KaraKutuPaneli);
            Onam = gameObject.AddComponent<Bolum7Onam>(); Onam.gorev = gorev;
            Duraklatma.Engel = () => Onam != null && Onam.Acik;
        }
        // Radar: sen bakır üçgen (ortada, burun yukarı), düşmanlar gri altıgen
        if (kokpit != null && kokpit.radarGun != null)
        {
            var radar = kokpit.radarGun.parent;
            kokpit.radarGun.gameObject.SetActive(false);
            radarOyuncu = Isaret(radar, "RadarSen", Bolum6Sekil.Ucgen, Bolum6Sekil.Bakir, 16);
            radarOyuncu.anchoredPosition = Vector2.zero;
            var lejant = kokpit.GetComponentsInChildren<Text>(true);
            foreach (var t in lejant) if (t.name == "Legend")
            {
                t.text = "";
                void Satir(string ad, Sprite sekil, Color renk, float x, string yazi)
                {
                    var i = Isaret(t.transform, ad, sekil, renk, 14); i.anchorMin = i.anchorMax = new Vector2(.5f, .5f); i.anchoredPosition = new Vector2(x, 0);
                    var y = new GameObject(ad + "Yazi", typeof(RectTransform)); y.transform.SetParent(t.transform, false);
                    var r = (RectTransform)y.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.pivot = new Vector2(0, .5f); r.anchoredPosition = new Vector2(x + 10, 0); r.sizeDelta = new Vector2(90, 20);
                    var tx = y.AddComponent<Text>(); tx.font = t.font; tx.fontSize = t.fontSize; tx.color = t.color; tx.alignment = TextAnchor.MiddleLeft; tx.text = yazi; tx.raycastTarget = false;
                }
                Satir("LejantDost", Bolum6Sekil.Ucgen, Bolum6Sekil.Bakir, -78, "SEN (DOST)");
                Satir("LejantDusman", Bolum6Sekil.Altigen, Bolum6Sekil.Gri, 14, "DÜŞMAN");
            }
        }
    }

    static RectTransform Isaret(Transform parent, string ad, Sprite sekil, Color renk, float boy)
    {
        var go = new GameObject(ad, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var r = (RectTransform)go.transform; r.sizeDelta = new Vector2(boy, boy);
        var i = go.GetComponent<Image>(); i.sprite = sekil; i.color = renk; i.raycastTarget = false; i.preserveAspect = true;
        return r;
    }

    void KokpitGuncelle()
    {
        // Arkanda avcı: yazılı uyarı (ses kapalı olsa da görünür) — sesi Bolum6Ses çalar
        if (kokpit != null && kokpit.warning != null)
        {
            var arka = gorev.ArkadakiAvci;
            kokpit.warning.gameObject.SetActive(!gorev.Bitti && arka != null && !(Duraklatma != null && Duraklatma.Acik));
            kokpit.warning.text = arka != null ? $"▲ ARKANDA AVCI ▲  {Vector3.Distance(arka.transform.position, gorev.ucak.fizikKoku.position):0} m" : "";
            kokpit.warning.fontSize = Mathf.Max(kokpit.warning.fontSize, 30);
            kokpit.warning.color = new Color(1, .28f, .2f, .75f + .25f * Mathf.Sin(Time.unscaledTime * 9));
        }
        // Radar düşmanları: yüzen gemiler ve uçan avcılar, gri altıgen
        if (radarOyuncu == null) return;
        int n = 0;
        void Ekle(Vector3 p)
        {
            if (n >= radarDusman.Count) radarDusman.Add(Isaret(radarOyuncu.parent, "RadarDusman", Bolum6Sekil.Altigen, Bolum6Sekil.Gri, 11).GetComponent<Image>());
            var i = radarDusman[n++]; i.gameObject.SetActive(true); Blip(i.rectTransform, p);
        }
        if (!gorev.Bitti)
        {
            foreach (var g in gorev.Gemiler) if (g != null && g.Canli) Ekle(g.transform.position);
            foreach (var a in gorev.Ucaklar) if (a != null && a.Canli) Ekle(a.transform.position);
        }
        for (int i = n; i < radarDusman.Count; i++) radarDusman[i].gameObject.SetActive(false);
        radarOyuncu.SetAsLastSibling();
    }

    void Bildir(string s) { if (bildirim == null) return; bildirim.text = s; bildirimSonu = Time.unscaledTime + 2.8f; }
    void Guncel() { if (gorev.Bitti && !sonucGosterildi) Sonuc(); }

    void Sonuc()
    {
        sonucGosterildi = true;
        if (sonuc == null) return;
        sonuc.SetActive(true); sonuc.transform.SetAsLastSibling();
        if (baslik != null) baslik.text = gorev.Kazandi ? "GÖREV TAMAM" : gorev.Neden.StartsWith("KIYI") ? "KIYI DÜŞTÜ" : "VURULDUN";
        if (aciklama != null) aciklama.text = gorev.denge ? "BÖLÜM 7 / DENGE" : gorev.kokpit ? "BÖLÜM 6 / KOKPİT" : "BÖLÜM 5 / KARTAL GEÇİDİ";
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        if (tekrar != null) tekrar.Select();
        SonucMetni();
    }

    void SonucMetni()
    {
        if (istatistik == null) return;
        var c = gorev.cephane;
        string s = $"{gorev.Neden}\n\nKaraya çıkan tank: {gorev.KarayaCikan}/{gorev.kayipSiniri}\nDurdurulan gemi: {gorev.DurdurulanGemi}/{gorev.toplamGemi}  (gelen {gorev.GelenGemi})\nVurulan düşman uçağı: {gorev.DusurulenUcak}\nKalan cephane: {(c != null ? c.KalanMermi : 0)} mermi, {(c != null ? c.KalanBomba : 0)} bomba\nGörev süresi: {gorev.Sure:0} sn";
        if (gorev.denge)
        {
            int esik = gorev.dengeVerisi != null ? gorev.dengeVerisi.nisanEsigi : 600;
            s += $"\nİtibar: +{gorev.ItibarPuani}  (toplam {gorev.ToplamItibar} · kayit.json v{Bolum7KayitDosyasi.Surum})\nKartal Nişanı ({esik}): " + (gorev.ToplamItibar >= esik ? "AÇILDI" : $"{esik - gorev.ToplamItibar} itibar kaldı");
        }
        if (!gorev.Kazandi) s += $"\n\nBölüm {Mathf.CeilToInt(Mathf.Max(0, gorev.YenidenBaslamaKalan))} sn içinde baştan başlıyor…";
        istatistik.text = s;
    }

    void LateUpdate()
    {
        if (gorev == null) return;
        if (dalis != null) { dalis.enabled = !gorev.Bitti; if (dalis.panel != null) dalis.panel.gameObject.SetActive(!gorev.Bitti); if (gorev.Bitti && dalis.impact != null) dalis.impact.gameObject.SetActive(false); }
        var f = gorev.ucus; var u = gorev.ucak; var c = gorev.cephane;

        int can = u.saglik.Can; float uo = can / (float)Mathf.Max(1, gorev.ucakEnCokCan);
        ucakYazi.text = $"UÇAK CANI   <b>{can}</b>"; ucakBar.sizeDelta = new Vector2(BarGenislik * Mathf.Clamp01(uo), 10);
        ucakBar.GetComponent<Image>().color = Color.Lerp(new Color(.95f, .25f, .2f), new Color(.45f, .85f, .4f), uo);
        int tank = gorev.KarayaCikan; float to = tank / (float)Mathf.Max(1, gorev.kayipSiniri);
        if (oncekiTank >= 0 && tank > oncekiTank) tankParlama = 2f;
        oncekiTank = tank; tankParlama = Mathf.Max(0, tankParlama - Time.unscaledDeltaTime);
        tankYazi.text = $"KARAYA ÇIKAN TANK  <b>{tank}/{gorev.kayipSiniri}</b>";
        tankYazi.color = tankParlama > 0 && Mathf.Repeat(tankParlama, .5f) > .2f ? new Color(1f, .35f, .3f) : new Color(.95f, .92f, .8f);
        tankBar.sizeDelta = new Vector2(BarGenislik * Mathf.Clamp01(to), 10);
        int mermi = c != null ? c.KalanMermi : 0, bomba = c != null ? c.KalanBomba : 0;
        cephaneYazi.text = $"MERMİ <b>{(mermi > 0 ? mermi.ToString() : "<color=#ff5544>0</color>")}</b>/{(c != null ? c.mermiSiniri : 0)}    BOMBA <b>{bomba}</b>/{(c != null ? c.bombaSiniri : 0)}";
        gemiYazi.text = Kokpit ? $"GEMİ <b>{gorev.GelenGemi}/{gorev.toplamGemi}</b> · durdu <b>{gorev.DurdurulanGemi}</b> · koyda <b>{gorev.AktifGemi}</b>"
                               : $"GEMİ  gelen <b>{gorev.GelenGemi}/{gorev.toplamGemi}</b>  ·  durdurulan <b>{gorev.DurdurulanGemi}</b>  ·  koyda <b>{gorev.AktifGemi}</b>";
        gorevYazi.text = "GÖREV: " + gorev.GorevMetni;
        tohumYazi.text = $"TOHUM <b>{gorev.Tohum}</b>";
        DurumEtiketleri();
        if (bildirim != null) { float kalan = bildirimSonu - Time.unscaledTime; var col = bildirim.color; col.a = Mathf.Clamp01(kalan / .6f); bildirim.color = col; }
        if (gorev.Bitti && !gorev.Kazandi && sonucGosterildi) SonucMetni();
        KilitGuncelle();

        if (kokpit == null || f == null) return;
        float speed = f.Hiz * 3.6f;
        kokpit.speedText.text = $"{speed:000}\n<size=13>km/h</size>";
        kokpit.altitudeText.text = $"{Mathf.Max(0, f.transform.position.y):0000}\n<size=13>METRE</size>";
        kokpit.throttleText.text = $"GAZ {f.Gaz * 100:0}%";
        kokpit.speedNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(speed / 180) * 270);
        kokpit.altitudeNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(f.transform.position.y / 1000) * 270);
        kokpit.throttleKnob.anchoredPosition = new Vector2(0, Mathf.Lerp(-60, 60, f.Gaz));
        float yaw = f.transform.eulerAngles.y; kokpit.headingText.text = $"{yaw:000}°"; kokpit.compassTape.anchoredPosition = new Vector2(-yaw * 2, 0);
        kokpit.timerText.text = $"{(int)gorev.Sure / 60:00}:{(int)gorev.Sure % 60:00}";
        kokpit.timerText.color = new Color(.2f, .18f, .12f);
        kokpit.missionText.fontSize = 17;
        kokpit.missionText.text = $"TANK {tank}/{gorev.kayipSiniri}\nGEMİ {gorev.DurdurulanGemi} DURDU";
        kokpit.scoreText.text = can.ToString();
        kokpit.prompt.text = gorev.GorevMetni;
        if (Kokpit) KokpitGuncelle();
        else
        {
            bool tehlike = UcakTehlikesi();
            kokpit.warning.gameObject.SetActive(!gorev.Bitti && tehlike);
            kokpit.warning.text = "DÜŞMAN UÇAĞI SENİ KOVALIYOR"; kokpit.warning.color = new Color(1, .5f, .25f, .8f + .2f * Mathf.Sin(Time.time * 5));
        }
        if (hedef != null)
        {
            hedef.gameObject.SetActive(!gorev.Bitti);
            var h = HedefNoktasi(out string ad);
            Marker(hedef, h); if (hedefYazi != null) hedefYazi.text = ad;
        }
        if (kokpit.radarGun != null && !Kokpit) Blip(kokpit.radarGun, gorev.FiloMerkezi);
        if (kokpit.radarBase != null && gorev.koyGirisi != null) Blip(kokpit.radarBase, gorev.koyGirisi.position);
    }

    // Her geminin ve avcının üstünde durum makinesinin o anki durumu.
    void DurumEtiketleri()
    {
        int n = 0;
        var cam = kamera != null ? kamera : Camera.main;
        if (cam != null && !gorev.Bitti)
        {
            var size = ((RectTransform)transform).rect.size;
            foreach (var g in gorev.Gemiler)
                if (g != null) Etiketle(ref n, cam, size, g.transform.position + Vector3.up * 14, $"GEMİ {g.Sira} · {g.DurumAdi}", GemiRengi(g.Hal));
            foreach (var u in gorev.Ucaklar)
                if (u != null && !u.Ayrildi) Etiketle(ref n, cam, size, u.transform.position + Vector3.up * 6, $"AVCI · {u.DurumAdi}{(u.Goruyor ? " · GÖRÜYOR" : "")}", UcakRengi(u));
        }
        for (int i = n; i < etiketler.Count; i++) etiketler[i].gameObject.SetActive(false);
    }

    void Etiketle(ref int n, Camera cam, Vector2 size, Vector3 p, string yazi, Color renk)
    {
        var v = cam.WorldToViewportPoint(p);
        if (v.z <= 0 || v.z > 3200 || v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1) return;
        if (v.y > .74f && Mathf.Abs(v.x - .5f) < .28f) return; // üst panelin altına düşen yazı okunmaz
        if (n >= etiketler.Count) { var t = Etiket(etiketKok, "DurumEtiketi", Vector2.zero, new Vector2(240, 22), 14, TextAnchor.LowerCenter, Color.white); var r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.pivot = new Vector2(.5f, 0); etiketler.Add(t); }
        var e = etiketler[n++]; e.gameObject.SetActive(true); e.text = yazi; e.color = renk;
        e.rectTransform.anchoredPosition = new Vector2((v.x - .5f) * size.x, (v.y - .5f) * size.y);
        if (Kokpit)
        {
            // Düşman nişanı: gri altıgen (renk körlüğünde de şekliyle ayrışır)
            var ik = e.transform.Find("DusmanIsareti") as RectTransform;
            if (ik == null) { ik = Isaret(e.transform, "DusmanIsareti", Bolum6Sekil.Altigen, Bolum6Sekil.Gri, 14); ik.anchorMin = ik.anchorMax = new Vector2(.5f, 0); }
            ik.anchoredPosition = new Vector2(-Mathf.Min(e.preferredWidth, 240) / 2 - 10, 9);
        }
    }

    static Color GemiRengi(Bolum5Gemi.Durum d) => d == Bolum5Gemi.Durum.Indiriyor ? new Color(1f, .35f, .3f) : d == Bolum5Gemi.Durum.Yaklasiyor ? new Color(1f, .8f, .35f) : d == Bolum5Gemi.Durum.Acikta ? new Color(.75f, .85f, .95f) : new Color(.7f, .7f, .7f);
    static Color UcakRengi(Bolum5DusmanUcak u) => u.Susturuldu ? new Color(.7f, .7f, .7f) : u.Durum == Bolum5DusmanUcak.Hal.Ates ? new Color(1f, .3f, .25f) : u.Durum == Bolum5DusmanUcak.Hal.Takip ? new Color(1f, .6f, .25f) : u.Durum == Bolum5DusmanUcak.Hal.Tespit ? new Color(1f, .9f, .4f) : u.Durum == Bolum5DusmanUcak.Hal.GeriCekil ? new Color(.6f, .85f, 1f) : new Color(.8f, .9f, .8f);

    void KilitGuncelle()
    {
        if (kilitKok == null) return;
        var k = gorev.Kilit; Bolum5Hedef d = k != null ? (k.Kilitli != null ? k.Kilitli : k.Aday) : null;
        bool engelli = false;
        if (d == null && k != null && k.Engelli != null) { d = k.Engelli; engelli = true; }
        var cam = kamera != null ? kamera : Camera.main;
        if (!gorev.Bitti && d == null && k != null && k.EkranDisi != null && cam != null) { YonOku(cam, k.EkranDisi); return; }
        if (gorev.Bitti || d == null || cam == null) { kilitKok.gameObject.SetActive(false); return; }
        Vector3 v = cam.WorldToViewportPoint(d.NisanNoktasi);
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
        kilitYazi.text = kilitli ? (bomba > 0 ? $"{d.Ad} KİLİTLİ · B" : $"{d.Ad} KİLİTLİ · BOMBA YOK") : $"{d.Ad} · KİLİTLENİYOR %{p * 100:0}";
    }

    void YonOku(Camera cam, Bolum5Hedef d)
    {
        Vector3 v = cam.WorldToViewportPoint(d.NisanNoktasi);
        Vector2 yon = new Vector2(v.x - .5f, v.y - .5f);
        if (v.z < 0) yon = -yon;
        if (yon.sqrMagnitude < 1e-6f) yon = Vector2.down;
        Vector2 kenar = yon * (.42f / Mathf.Max(Mathf.Abs(yon.x), Mathf.Abs(yon.y)));
        var size = ((RectTransform)transform).rect.size;
        kilitKok.gameObject.SetActive(true);
        Vector2 yer = new Vector2(kenar.x * size.x, kenar.y * size.y);
        if (KagitSolda)
        {
            // Çerçeve ve altındaki yazı (300×86) dalış kâğıdına denk gelirse kâğıtla hız göstergesinin arasına iner.
            var kagit = DalisKagidi(size);
            if (kagit.Overlaps(new Rect(yer.x - 150, yer.y - 59, 300, 86))) yer.y = kagit.yMin - 42;
        }
        kilitKok.anchoredPosition = yer;
        kilitKok.sizeDelta = new Vector2(54, 54);
        var renk = new Color(1f, .6f, .2f, .65f + .35f * Mathf.Sin(Time.unscaledTime * 6));
        foreach (var img in kilitKoseler) img.color = renk;
        float m = Vector3.Distance(gorev.ucak.fizikKoku.position, d.transform.position);
        string ok = Mathf.Abs(yon.x) > Mathf.Abs(yon.y) ? (yon.x > 0 ? "→" : "←") : (yon.y > 0 ? "↑" : "↓");
        kilitYazi.color = renk; kilitYazi.text = $"{d.Ad} {ok} {m:0} m · O YÖNE DÖN";
    }

    bool UcakTehlikesi()
    {
        foreach (var u in gorev.Ucaklar) if (u != null && u.Canli && u.Kovaliyor) return true;
        return false;
    }

    Vector3 HedefNoktasi(out string ad)
    {
        if (gorev.Durum == Bolum5Gorev.Asama.Gecit && gorev.koyGirisi != null) { ad = "KARTAL KOYU"; return gorev.koyGirisi.position + Vector3.up * 40; }
        Bolum5Gemi best = null; float bd = float.MaxValue; Vector3 p = gorev.ucak.fizikKoku.position;
        foreach (var g in gorev.Gemiler)
        {
            if (g == null || !g.Canli) continue;
            float k = g.Hal == Bolum5Gemi.Durum.Indiriyor ? -1 : g.KiyiyaKalan; // kıyıya en yakın gemi önce
            if (k < bd) { bd = k; best = g; }
        }
        if (best != null) { ad = $"GEMİ {Vector3.Distance(best.transform.position, p):0} m"; return best.NisanNoktasi; }
        ad = "KOY"; return gorev.FiloMerkezi + Vector3.up * 20;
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
        float x = (Mathf.Clamp(v.x, .2f, .8f) - .5f) * size.x;
        if (KagitSolda) x = Mathf.Max(x, DalisKagidi(size).xMax + 78); // sola dayanan işaret, altındaki adıyla birlikte kâğıdın sağında kalır
        r.anchoredPosition = new Vector2(x, (Mathf.Clamp(v.y, .25f, .78f) - .5f) * size.y);
    }

    // Bölüm 6-7: dalış kâğıdı sol kenarda durur; yeri ekranın ortasına göre.
    bool KagitSolda => Kokpit && dalis != null && dalis.panel != null;
    Rect DalisKagidi(Vector2 size) { var k = dalis.panel.rectTransform; return new Rect(k.anchoredPosition - k.sizeDelta / 2 - new Vector2(size.x / 2, 0), k.sizeDelta); }
}
