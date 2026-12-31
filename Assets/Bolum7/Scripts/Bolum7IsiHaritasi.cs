using System.IO;
using UnityEngine;
using UnityEngine.UI;

// Bölüm 7 · KARA KUTU paneli (Esc → Kara Kutu): kayıtlı bütün oturumların vurulma yerleri
// bölüm haritasının üstünde noktalarla ya da ısı haritasıyla; yanında sayılar (oturum, bitirme, itibar, geçitteki pay).
[DisallowMultipleComponent]
public sealed class Bolum7IsiHaritasi : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public bool Acik { get; private set; }
    public bool Isi { get; private set; }
    public Bolum7Analiz.Ozet SonOzet { get; private set; }
    public Texture2D SonHarita { get; private set; }
    public Button Geri_, IsiDugmesi, PngDugmesi;
    GameObject panel; RawImage harita; Text ozet; System.Action kapaninca;

    public void Ac(System.Action donus)
    {
        if (panel == null) Kur();
        kapaninca = donus; Acik = true; panel.SetActive(true); panel.transform.SetAsLastSibling(); Yenile();
    }

    public void Kapat() { if (!Acik) return; Acik = false; panel.SetActive(false); kapaninca?.Invoke(); }

    public void Yenile()
    {
        var olaylar = Bolum7Analiz.Oku(Bolum7KaraKutu.Klasor);
        SonOzet = Bolum7Analiz.Hesapla(olaylar);
        var t = Terrain.activeTerrain;
        System.Func<float, float, float> h = (x, z) => t != null ? t.SampleHeight(new Vector3(x, 0, z)) + t.transform.position.y : 0;
        if (SonHarita != null) Destroy(SonHarita);
        SonHarita = Bolum7Analiz.Harita(200, 400, h, SonOzet.VurulmaYerleri, Isi);
        harita.texture = SonHarita;
        ozet.text = "<b>VURULMA YERLERİ</b> · " + (Isi ? "ısı haritası (100 m hücre)" : "her nokta bir vurulma") + "\n\n" + Bolum7Analiz.Rapor(SonOzet, gorev != null ? gorev.dengeVerisi : null)
                    + $"\nKayıt klasörü:\n<size=12>{Bolum7KaraKutu.Klasor.Replace('\\', '/')}</size>\n\nAşağıda geçit, yukarıda Kartal Koyu.";
        IsiDugmesi.GetComponentInChildren<Text>().text = Isi ? "NOKTALAR" : "ISI HARİTASI";
    }

    public string PngKaydet()
    {
        if (SonHarita == null) return "";
        string yol = Path.Combine(Bolum7KaraKutu.Klasor, Isi ? "isi_haritasi.png" : "vurulma_noktalari.png");
        try { Directory.CreateDirectory(Bolum7KaraKutu.Klasor); File.WriteAllBytes(yol, SonHarita.EncodeToPNG()); }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Kara kutu] Harita kaydedilemedi: " + e.Message);
            if (gorev != null) gorev.Duyur("HARİTA KAYDEDİLEMEDİ");
            return "";
        }
        if (gorev != null) gorev.Duyur("HARİTA KAYDEDİLDİ");
        return yol;
    }

    void Kur()
    {
        panel = new GameObject("Bolum7KaraKutuPaneli", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(transform, false);
        var r = (RectTransform)panel.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1000, 760);
        panel.GetComponent<Image>().color = new Color(.08f, .07f, .05f, .97f);
        var b = Yazi(panel.transform, new Vector2(0, 345), new Vector2(900, 50), 34, "KARA KUTU", new Color(.95f, .8f, .5f)); b.alignment = TextAnchor.MiddleCenter;
        var hg = new GameObject("Harita", typeof(RectTransform), typeof(RawImage)); hg.transform.SetParent(panel.transform, false);
        var hr = (RectTransform)hg.transform; hr.anchorMin = hr.anchorMax = new Vector2(.5f, .5f); hr.anchoredPosition = new Vector2(-250, -10); hr.sizeDelta = new Vector2(310, 620);
        harita = hg.GetComponent<RawImage>();
        ozet = Yazi(panel.transform, new Vector2(200, 40), new Vector2(490, 520), 18, "", Color.white); ozet.alignment = TextAnchor.UpperLeft;
        IsiDugmesi = Dugme(panel.transform, new Vector2(65, -270), "ISI HARİTASI", () => { Isi = !Isi; Yenile(); });
        PngDugmesi = Dugme(panel.transform, new Vector2(330, -270), "PNG KAYDET", () => PngKaydet());
        Geri_ = Dugme(panel.transform, new Vector2(197, -340), "GERİ", Kapat);
        panel.SetActive(false);
    }

    static Text Yazi(Transform p, Vector2 pos, Vector2 boy, int punto, string metin, Color renk)
    {
        var go = new GameObject("Yazi", typeof(RectTransform)); go.transform.SetParent(p, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = boy;
        var t = go.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.fontSize = punto; t.color = renk; t.text = metin; t.supportRichText = true; t.raycastTarget = false;
        return t;
    }

    static Button Dugme(Transform p, Vector2 pos, string metin, UnityEngine.Events.UnityAction tik)
    {
        var go = new GameObject(metin, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(250, 56);
        go.GetComponent<Image>().color = new Color(.3f, .24f, .14f);
        var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>(); b.onClick.AddListener(tik);
        var t = Yazi(go.transform, Vector2.zero, new Vector2(240, 50), 22, metin, new Color(.95f, .8f, .5f)); t.alignment = TextAnchor.MiddleCenter;
        return b;
    }
}
