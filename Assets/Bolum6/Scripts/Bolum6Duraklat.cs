using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bölüm 6 · Kokpit: menü akışı. Esc uçuşu duraklatır; duraklatmadan Ayarlar'a girilir, Geri (ya da Esc) ile dönülür.
// Ayarlar: müzik sesi, efekt sesi, ekran sarsıntısı (0 = kapalı). Her ekranın bir çıkışı vardır.
// Duraklatma ekranında insan yüzü ya da çizimi yok: yalnız yazı ve düz paneller.
[DisallowMultipleComponent]
public sealed class Bolum6Duraklat : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public bool Acik { get; private set; }
    public bool AyarlarAcik { get; private set; }
    public Button Devam_, Ayarlar_, AnaMenu_, Geri_;
    public Slider MuzikKaydirac, EfektKaydirac, SarsintiKaydirac;
    // Bölüm 7: kara kutu paneli ve olay kaydı seçeneği
    public Button KaraKutu_, OlayKaydi_;
    public System.Func<bool> Engel; // açık bir onam ekranı varken Esc çalışmaz
    Bolum7IsiHaritasi isi;
    GameObject kok, anaPanel, ayarPanel; Text muzikYazi, efektYazi, sarsintiYazi;
    float oncekiOlcek = 1; CursorLockMode oncekiKilit; bool oncekiGorunur;
    static readonly Color Pirinc = new Color(.95f, .8f, .5f), Koyu = new Color(.08f, .07f, .05f, .94f);

    void Awake() { Kur(); }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Esc();
    }

    /// <summary>Esc: uçuş → duraklat; duraklat → devam; ayarlar → duraklatmaya geri.</summary>
    public void Esc()
    {
        if (gorev == null || gorev.Bitti) return;
        if (Engel != null && Engel()) return;
        if (isi != null && isi.Acik) { isi.Kapat(); return; }
        if (AyarlarAcik) AyarlardanDon();
        else if (Acik) Devam();
        else Duraklat();
    }

    public void Duraklat()
    {
        if (Acik || gorev.Bitti) return;
        Acik = true; AyarlarAcik = false;
        oncekiOlcek = Time.timeScale > 0 ? Time.timeScale : 1; Time.timeScale = 0; AudioListener.pause = true;
        oncekiKilit = Cursor.lockState; oncekiGorunur = Cursor.visible; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        if (gorev.yuk != null) gorev.yuk.enabled = false;
        kok.SetActive(true); kok.transform.SetAsLastSibling(); anaPanel.SetActive(true); ayarPanel.SetActive(false);
        Sec(Devam_);
    }

    public void Devam()
    {
        if (!Acik) return;
        Acik = false; AyarlarAcik = false; Bolum6Ayarlar.Kaydet();
        Time.timeScale = oncekiOlcek; AudioListener.pause = false;
        Cursor.lockState = oncekiKilit; Cursor.visible = oncekiGorunur;
        if (gorev.yuk != null && !gorev.Bitti) gorev.yuk.enabled = true;
        kok.SetActive(false);
    }

    public void AyarlariAc()
    {
        if (!Acik) return;
        AyarlarAcik = true; anaPanel.SetActive(false); ayarPanel.SetActive(true);
        MuzikKaydirac.SetValueWithoutNotify(Bolum6Ayarlar.Muzik); EfektKaydirac.SetValueWithoutNotify(Bolum6Ayarlar.Efekt); SarsintiKaydirac.SetValueWithoutNotify(Bolum6Ayarlar.Sarsinti);
        Yazilar(); OlayYazisi(); Sec(Geri_);
    }

    public void AyarlardanDon()
    {
        AyarlarAcik = false; Bolum6Ayarlar.Kaydet(); ayarPanel.SetActive(false); anaPanel.SetActive(true); Sec(Ayarlar_);
    }

    /// <summary>Bölüm 7: duraklatmaya KARA KUTU, Ayarlar'a OLAY KAYDI düğmesi eklenir.</summary>
    public void DengeEkle(Bolum7IsiHaritasi panel)
    {
        isi = panel;
        ((RectTransform)anaPanel.transform).sizeDelta = new Vector2(520, 560);
        KaraKutu_ = Dugme(anaPanel.transform, "KaraKutu", new Vector2(0, -230), "KARA KUTU", () => { anaPanel.SetActive(false); isi.Ac(() => { anaPanel.SetActive(true); Sec(KaraKutu_); }); });
        ((RectTransform)ayarPanel.transform).sizeDelta = new Vector2(640, 600);
        ((RectTransform)Geri_.transform).anchoredPosition = new Vector2(0, -250);
        OlayKaydi_ = Dugme(ayarPanel.transform, "OlayKaydi", new Vector2(0, -170), "", OlayKaydiDegistir);
        ((RectTransform)OlayKaydi_.transform).sizeDelta = new Vector2(460, 56);
        OlayYazisi();
    }

    public void OlayKaydiDegistir()
    {
        var k = Bolum7KayitDosyasi.Yukle(); k.olayKaydi = !k.olayKaydi; Bolum7KayitDosyasi.Kaydet(k);
        var kk = gorev != null ? gorev.GetComponent<Bolum7KaraKutu>() : null;
        if (kk != null) { if (k.olayKaydi) kk.Devam(); else kk.Durdur(); }
        OlayYazisi();
    }

    void OlayYazisi() { if (OlayKaydi_ != null) OlayKaydi_.GetComponentInChildren<Text>().text = Bolum7KayitDosyasi.Yukle().olayKaydi ? "OLAY KAYDI: AÇIK" : "OLAY KAYDI: KAPALI"; }

    void AnaMenu() { Time.timeScale = 1; AudioListener.pause = false; Acik = false; HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene); }

    void Sec(Button b) { if (b != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject); }

    void Yazilar()
    {
        muzikYazi.text = $"MÜZİK SESİ   <b>%{Bolum6Ayarlar.Muzik * 100:0}</b>";
        efektYazi.text = $"EFEKT SESİ   <b>%{Bolum6Ayarlar.Efekt * 100:0}</b>";
        sarsintiYazi.text = Bolum6Ayarlar.Sarsinti <= 0 ? "EKRAN SARSINTISI   <b>KAPALI</b>" : $"EKRAN SARSINTISI   <b>%{Bolum6Ayarlar.Sarsinti * 100:0}</b>";
    }

    // ---------- Arayüz (kodla kurulur)
    static Font Yazi() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    void Kur()
    {
        if (kok != null) return;
        kok = Kutu(transform, "Bolum6Duraklatma", Vector2.zero, Vector2.zero, new Color(0, 0, 0, .55f));
        var kr = (RectTransform)kok.transform; kr.anchorMin = Vector2.zero; kr.anchorMax = Vector2.one;
        anaPanel = Kutu(kok.transform, "DuraklatmaPaneli", Vector2.zero, new Vector2(520, 440), Koyu);
        Yazi(anaPanel.transform, "Baslik", new Vector2(0, 160), new Vector2(480, 60), 40, "DURAKLATILDI", Pirinc);
        Yazi(anaPanel.transform, "Ipucu", new Vector2(0, 112), new Vector2(480, 30), 18, "Esc: devam", new Color(.8f, .78f, .7f));
        Devam_ = Dugme(anaPanel.transform, "Devam", new Vector2(0, 40), "DEVAM", Devam);
        Ayarlar_ = Dugme(anaPanel.transform, "Ayarlar", new Vector2(0, -50), "AYARLAR", AyarlariAc);
        AnaMenu_ = Dugme(anaPanel.transform, "AnaMenu", new Vector2(0, -140), "ANA MENÜ", AnaMenu);
        ayarPanel = Kutu(kok.transform, "AyarlarPaneli", Vector2.zero, new Vector2(640, 520), Koyu);
        Yazi(ayarPanel.transform, "Baslik", new Vector2(0, 205), new Vector2(600, 60), 40, "AYARLAR", Pirinc);
        muzikYazi = Yazi(ayarPanel.transform, "MuzikYazi", new Vector2(0, 130), new Vector2(560, 30), 22, "", Color.white);
        MuzikKaydirac = Kaydirac(ayarPanel.transform, "MuzikSesi", new Vector2(0, 95), v => { Bolum6Ayarlar.Muzik = v; Yazilar(); });
        efektYazi = Yazi(ayarPanel.transform, "EfektYazi", new Vector2(0, 40), new Vector2(560, 30), 22, "", Color.white);
        EfektKaydirac = Kaydirac(ayarPanel.transform, "EfektSesi", new Vector2(0, 5), v => { Bolum6Ayarlar.Efekt = v; Yazilar(); });
        sarsintiYazi = Yazi(ayarPanel.transform, "SarsintiYazi", new Vector2(0, -50), new Vector2(560, 30), 22, "", Color.white);
        SarsintiKaydirac = Kaydirac(ayarPanel.transform, "Sarsinti", new Vector2(0, -85), v => { Bolum6Ayarlar.Sarsinti = v; Yazilar(); });
        Yazi(ayarPanel.transform, "SarsintiNot", new Vector2(0, -120), new Vector2(560, 26), 16, "En sola çekince sarsıntı kapanır", new Color(.75f, .73f, .66f));
        Geri_ = Dugme(ayarPanel.transform, "Geri", new Vector2(0, -195), "GERİ", AyarlardanDon);
        ayarPanel.SetActive(false); kok.SetActive(false);
    }

    static GameObject Kutu(Transform parent, string ad, Vector2 pos, Vector2 boyut, Color renk)
    {
        var go = new GameObject(ad, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = boyut;
        go.GetComponent<Image>().color = renk; return go;
    }

    static Text Yazi(Transform parent, string ad, Vector2 pos, Vector2 boyut, int punto, string metin, Color renk)
    {
        var go = new GameObject(ad, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = boyut;
        var t = go.AddComponent<Text>(); t.font = Yazi(); t.fontSize = punto; t.alignment = TextAnchor.MiddleCenter; t.color = renk; t.text = metin; t.raycastTarget = false; t.supportRichText = true;
        return t;
    }

    static Button Dugme(Transform parent, string ad, Vector2 pos, string metin, UnityEngine.Events.UnityAction tik)
    {
        var go = Kutu(parent, ad, pos, new Vector2(340, 70), new Color(.3f, .24f, .14f, 1));
        var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>();
        var c = b.colors; c.highlightedColor = new Color(1.25f, 1.15f, .9f); c.selectedColor = new Color(1.3f, 1.2f, .9f); c.pressedColor = new Color(.8f, .7f, .55f); b.colors = c;
        b.onClick.AddListener(tik);
        Yazi(go.transform, "Yazi", Vector2.zero, new Vector2(320, 60), 28, metin, Pirinc);
        return b;
    }

    static Slider Kaydirac(Transform parent, string ad, Vector2 pos, UnityEngine.Events.UnityAction<float> degisti)
    {
        var go = Kutu(parent, ad, pos, new Vector2(460, 24), new Color(0, 0, 0, 0));
        var arka = Kutu(go.transform, "Arka", Vector2.zero, Vector2.zero, new Color(.2f, .18f, .14f, 1)); var ar = (RectTransform)arka.transform; ar.anchorMin = new Vector2(0, .3f); ar.anchorMax = new Vector2(1, .7f);
        var dolguAlani = new GameObject("DolguAlani", typeof(RectTransform)); dolguAlani.transform.SetParent(go.transform, false);
        var da = (RectTransform)dolguAlani.transform; da.anchorMin = new Vector2(0, .3f); da.anchorMax = new Vector2(1, .7f); da.offsetMin = da.offsetMax = Vector2.zero;
        var dolgu = Kutu(dolguAlani.transform, "Dolgu", Vector2.zero, Vector2.zero, Pirinc); var dr = (RectTransform)dolgu.transform; dr.anchorMin = Vector2.zero; dr.anchorMax = new Vector2(0, 1);
        var tutAlani = new GameObject("TutamakAlani", typeof(RectTransform)); tutAlani.transform.SetParent(go.transform, false);
        var ta = (RectTransform)tutAlani.transform; ta.anchorMin = Vector2.zero; ta.anchorMax = Vector2.one; ta.offsetMin = ta.offsetMax = Vector2.zero;
        var tut = Kutu(tutAlani.transform, "Tutamak", Vector2.zero, new Vector2(22, 0), new Color(1f, .9f, .65f)); var tr = (RectTransform)tut.transform; tr.anchorMin = new Vector2(0, 0); tr.anchorMax = new Vector2(0, 1);
        var s = go.AddComponent<Slider>(); s.fillRect = dr; s.handleRect = tr; s.targetGraphic = tut.GetComponent<Image>(); s.minValue = 0; s.maxValue = 1; s.direction = Slider.Direction.LeftToRight;
        s.onValueChanged.AddListener(degisti);
        return s;
    }
}
