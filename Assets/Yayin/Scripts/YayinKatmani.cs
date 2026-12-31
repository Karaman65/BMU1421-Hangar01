using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Hafta 14 · Sorti Tamam: yayın katmanı.
// - Kapakta (ana menü) sürüm numarası ve KÜNYE ekranı.
// - Her bölümde Esc kapağa döndürür. Bölüm 6 ve 7'de Esc duraklatma menüsünü açar (Hafta 12); oradaki ANA MENÜ kapağa döner.
// - Kapakta Esc açık paneli kapatır; kapaktaki ÇIKIŞ oyunu kapatır (HangarAnaMenu).
// Sahnelere elle eklenmez: oyun açılınca kendini kurar, sahne değişse de kalır.
public sealed class YayinKatmani : MonoBehaviour
{
    /// <summary>Yayın sürümü. Derleme betiği PlayerSettings.bundleVersion'ı buna eşitler; kapak Application.version'ı gösterir.</summary>
    public const string Surum = "1.0.1";
    public const string KunyeKaynagi = "Yayin/Kunye";

    public static YayinKatmani Ornek { get; private set; }
    public Text SurumYazisi { get; private set; }
    public Button KunyeDugmesi { get; private set; }
    public GameObject KunyePaneli { get; private set; }
    public Text KunyeMetni { get; private set; }
    Button kunyeGeri;
    HangarAnaMenu menu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        if (Ornek != null) return;
        var go = new GameObject("YayinKatmani");
        DontDestroyOnLoad(go);
        Ornek = go.AddComponent<YayinKatmani>();
        SceneManager.sceneLoaded += (s, m) => Ornek.StartCoroutine(Ornek.SahneAcildi());
        Ornek.StartCoroutine(Ornek.SahneAcildi());
#if SORTI_TESTI
        YayinDumanTesti.Baslat(go);
#endif
    }

    IEnumerator SahneAcildi()
    {
        yield return null; // menünün kendi Start'ları (bölüm düğmeleri) önce çalışsın
        menu = FindFirstObjectByType<HangarAnaMenu>();
        if (menu != null) KapagiKur();
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (menu != null)
        {
            if (KunyePaneli != null && KunyePaneli.activeSelf) KunyeyiKapat();
            else if (!menu.anaPanel.activeSelf) menu.AnaSayfa();
            return;
        }
        if (FindFirstObjectByType<Bolum6Duraklat>() != null) return; // Bölüm 6–7: Esc duraklatma menüsünü açar
        KapagaDon();
    }

    public static void KapagaDon()
    {
        Time.timeScale = 1; AudioListener.pause = false;
        HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene);
    }

    // ================= Kapak

    void KapagiKur()
    {
        var canvas = menu.GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        var font = menu.kontroller.GetComponentInChildren<Text>().font;

        // Sürüm: sağ alt köşe
        SurumYazisi = Yazi(canvas.transform, "Surum", font, 22, TextAnchor.LowerRight, new Color(.95f, .85f, .6f, .9f));
        var sr = SurumYazisi.rectTransform; sr.anchorMin = sr.anchorMax = sr.pivot = new Vector2(1, 0); sr.anchoredPosition = new Vector2(-24, 16); sr.sizeDelta = new Vector2(360, 34);
        SurumYazisi.text = "SÜRÜM " + Application.version;

        // KÜNYE düğmesi: alttaki küçük İLERLEMEYİ SIFIRLA ile yan yana; büyük düğmeler ve ilerleme yazısı yerinde kalır
        var sr0 = menu.sifirla.GetComponent<RectTransform>();
        float kay = sr0.rect.width / 2 + 10;
        KunyeDugmesi = Instantiate(menu.sifirla, menu.sifirla.transform.parent);
        KunyeDugmesi.name = "Kunye";
        KunyeDugmesi.onClick = new Button.ButtonClickedEvent();
        KunyeDugmesi.onClick.AddListener(KunyeyiAc);
        KunyeDugmesi.GetComponentInChildren<Text>().text = "KÜNYE";
        KunyeDugmesi.GetComponent<RectTransform>().anchoredPosition = sr0.anchoredPosition + new Vector2(kay, 0);
        sr0.anchoredPosition -= new Vector2(kay, 0);

        // KÜNYE paneli: kaydırılabilir metin + GERİ
        KunyePaneli = new GameObject("KunyePaneli", typeof(RectTransform), typeof(Image));
        KunyePaneli.transform.SetParent(canvas.transform, false);
        var pr = (RectTransform)KunyePaneli.transform; pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = pr.offsetMax = Vector2.zero;
        KunyePaneli.GetComponent<Image>().color = new Color(.06f, .05f, .04f, .97f);
        var baslik = Yazi(KunyePaneli.transform, "Baslik", font, 40, TextAnchor.MiddleCenter, new Color(.95f, .8f, .5f));
        var bt = baslik.rectTransform; bt.anchorMin = bt.anchorMax = new Vector2(.5f, 1); bt.pivot = new Vector2(.5f, 1); bt.anchoredPosition = new Vector2(0, -30); bt.sizeDelta = new Vector2(900, 56);
        baslik.text = "KÜNYE";
        var ipucu = Yazi(KunyePaneli.transform, "Ipucu", font, 16, TextAnchor.MiddleRight, new Color(.8f, .75f, .6f));
        var ir = ipucu.rectTransform; ir.anchorMin = ir.anchorMax = new Vector2(.5f, 1); ir.pivot = new Vector2(.5f, 1); ir.anchoredPosition = new Vector2(320, -45); ir.sizeDelta = new Vector2(580, 30);
        ipucu.text = "fare tekerleğiyle kaydır · Esc: kapak";

        var gorunum = new GameObject("Gorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
        gorunum.transform.SetParent(KunyePaneli.transform, false);
        gorunum.GetComponent<Image>().color = new Color(0, 0, 0, .25f);
        var gr = (RectTransform)gorunum.transform; gr.anchorMin = new Vector2(.5f, 0); gr.anchorMax = new Vector2(.5f, 1); gr.pivot = new Vector2(.5f, .5f);
        gr.sizeDelta = new Vector2(1240, -270); gr.anchoredPosition = new Vector2(0, 25); // alt kenar GERİ düğmesinin üstünde kalır
        KunyeMetni = Yazi(gorunum.transform, "Metin", font, 19, TextAnchor.UpperLeft, new Color(.92f, .9f, .85f));
        var tr = KunyeMetni.rectTransform; tr.anchorMin = new Vector2(0, 1); tr.anchorMax = new Vector2(1, 1); tr.pivot = new Vector2(.5f, 1); tr.anchoredPosition = Vector2.zero; tr.sizeDelta = new Vector2(-40, 0);
        KunyeMetni.horizontalOverflow = HorizontalWrapMode.Wrap; KunyeMetni.verticalOverflow = VerticalWrapMode.Overflow;
        KunyeMetni.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var kaynak = Resources.Load<TextAsset>(KunyeKaynagi);
        KunyeMetni.text = kaynak != null ? kaynak.text : "Künye dosyası bulunamadı: Resources/" + KunyeKaynagi;
        var kaydir = gorunum.AddComponent<ScrollRect>(); kaydir.content = tr; kaydir.horizontal = false; kaydir.viewport = gr; kaydir.scrollSensitivity = 30; kaydir.movementType = ScrollRect.MovementType.Clamped;

        kunyeGeri = Instantiate(menu.kontroller, KunyePaneli.transform);
        kunyeGeri.name = "KunyeGeri";
        kunyeGeri.onClick = new Button.ButtonClickedEvent(); kunyeGeri.onClick.AddListener(KunyeyiKapat);
        kunyeGeri.GetComponentInChildren<Text>().text = "GERİ";
        var gb = kunyeGeri.GetComponent<RectTransform>(); gb.anchorMin = gb.anchorMax = gb.pivot = new Vector2(.5f, 0); gb.anchoredPosition = new Vector2(0, 28);
        KunyePaneli.SetActive(false);
    }

    public void KunyeyiAc()
    {
        if (KunyePaneli == null) return;
        KunyePaneli.SetActive(true); KunyePaneli.transform.SetAsLastSibling();
        KunyeMetni.rectTransform.anchoredPosition = Vector2.zero;
        kunyeGeri.Select();
    }

    public void KunyeyiKapat()
    {
        if (KunyePaneli == null) return;
        KunyePaneli.SetActive(false);
        if (KunyeDugmesi != null) KunyeDugmesi.Select();
    }

    static Text Yazi(Transform ust, string ad, Font font, int punto, TextAnchor hiza, Color renk)
    {
        var go = new GameObject(ad, typeof(RectTransform)); go.transform.SetParent(ust, false);
        var t = go.AddComponent<Text>(); t.font = font; t.fontSize = punto; t.alignment = hiza; t.color = renk; t.raycastTarget = false; t.supportRichText = true;
        return t;
    }
}
