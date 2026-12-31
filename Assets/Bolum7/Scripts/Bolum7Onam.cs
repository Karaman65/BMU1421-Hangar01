using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bölüm 7 · kayıt başlamadan oyuncuya ne kaydedildiği söylenir; oyuncu izin verir ya da kaydı kapatır.
// Karar verilene kadar oyun durur. Seçim kayıt dosyasında saklanır, Ayarlar'dan değiştirilebilir.
[DisallowMultipleComponent]
public sealed class Bolum7Onam : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public Button Izin, Ret;
    public bool Acik { get; private set; }
    // Söz yalnız kara kutu dosyası için verilir. Aynı iki cümle OyunTesti/ONAM.md'de de durur.
    public const string KaraKutuSozu = "Kara kutu dosyasına ad, e-posta ya da cihaz adı yazılmaz; dosya yalnız bu bilgisayarda durur.";
    public const string UnityNotu = "Unity motoru kendi teknik istatistiğini ayrıca toplar, onda bilgisayar adı geçebilir.";
    GameObject panel; float oncekiOlcek = 1;

    void Start()
    {
        var kk = FindFirstObjectByType<Bolum7KaraKutu>();
        Kur();
        Acik = true; oncekiOlcek = Time.timeScale > 0 ? Time.timeScale : 1; Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        panel.SetActive(true); panel.transform.SetAsLastSibling();
        var varsayilan = Bolum7KayitDosyasi.Yukle().olayKaydi ? Izin : Ret;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(varsayilan.gameObject);
    }

    public void Sec(bool izin)
    {
        if (!Acik) return;
        Acik = false; panel.SetActive(false); Time.timeScale = oncekiOlcek;
        var kk = gorev != null ? gorev.GetComponent<Bolum7KaraKutu>() : FindFirstObjectByType<Bolum7KaraKutu>();
        if (kk != null) kk.Baslat(izin);
        gorev?.Duyur(izin ? "KARA KUTU KAYITTA" : "KARA KUTU KAPALI — KAYIT YOK");
    }

    void Kur()
    {
        panel = new GameObject("Bolum7Onam", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(transform, false);
        var r = (RectTransform)panel.transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.sizeDelta = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0, 0, 0, .6f);
        var kutu = new GameObject("Kutu", typeof(RectTransform), typeof(Image)); kutu.transform.SetParent(panel.transform, false);
        var kr = (RectTransform)kutu.transform; kr.anchorMin = kr.anchorMax = new Vector2(.5f, .5f); kr.sizeDelta = new Vector2(900, 560);
        kutu.GetComponent<Image>().color = new Color(.08f, .07f, .05f, .96f);
        Yazi(kutu.transform, new Vector2(0, 232), new Vector2(840, 50), 36, "KARA KUTU · OLAY KAYDI", new Color(.95f, .8f, .5f));
        Yazi(kutu.transform, new Vector2(0, 50), new Vector2(840, 290), 20,
            "Bu uçuşta oyunu dengelemek için şunlar kaydedilir:\n<b>kalkış, vurulma, bomba, durdurulan hedef, karaya çıkan tank, bölüm sonu</b>\n— her biri zaman ve harita konumuyla. Her uçuş rastgele bir oturum koduyla yazılır.\n\n<b>" + KaraKutuSozu + "</b>\n" + UnityNotu + "\n\nİstersen kaydı kapatabilirsin; oyun aynı çalışır.\nKararını Esc → Ayarlar'dan değiştirebilirsin.",
            Color.white);
        var yol = Yazi(kutu.transform, new Vector2(0, -124), new Vector2(840, 26), 14, "Kayıt yeri: " + Bolum7KaraKutu.Klasor.Replace('\\', '/'), new Color(.7f, .7f, .66f));
        yol.horizontalOverflow = HorizontalWrapMode.Wrap;
        Izin = Dugme(kutu.transform, new Vector2(-190, -208), "KAYDA İZİN VER", () => Sec(true));
        Ret = Dugme(kutu.transform, new Vector2(190, -208), "KAYDETME", () => Sec(false));
        panel.SetActive(false);
    }

    static Text Yazi(Transform p, Vector2 pos, Vector2 boy, int punto, string metin, Color renk)
    {
        var go = new GameObject("Yazi", typeof(RectTransform)); go.transform.SetParent(p, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = boy;
        var t = go.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.fontSize = punto; t.color = renk; t.alignment = TextAnchor.MiddleCenter; t.text = metin; t.supportRichText = true; t.raycastTarget = false;
        return t;
    }

    static Button Dugme(Transform p, Vector2 pos, string metin, UnityEngine.Events.UnityAction tik)
    {
        var go = new GameObject(metin, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false);
        var r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(330, 70);
        go.GetComponent<Image>().color = new Color(.3f, .24f, .14f);
        var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>(); b.onClick.AddListener(tik);
        Yazi(go.transform, Vector2.zero, new Vector2(320, 60), 24, metin, new Color(.95f, .8f, .5f));
        return b;
    }
}
