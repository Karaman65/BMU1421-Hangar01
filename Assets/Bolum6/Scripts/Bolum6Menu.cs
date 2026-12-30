using UnityEngine;
using UnityEngine.UI;

// Ana menüye altıncı bölüm girişi ekler. Bolum5Menu (110) beşinciyi ekledikten sonra çalışır (120)
// ve altı düğmeyi yeniden dizer; mevcut menü tasarımı ve kayıtları değişmez.
[DefaultExecutionOrder(120)]
public sealed class Bolum6Menu : MonoBehaviour
{
    public const string ScenePath = "Assets/Bolum6/Bolum6_Kokpit.unity";
    HangarAnaMenu menu; Button altinci;

    void Start()
    {
        menu = GetComponent<HangarAnaMenu>();
        if (menu == null || menu.bolum2 == null) return;
        var parent = menu.bolum2.transform.parent;
        altinci = Instantiate(menu.bolum2, parent);
        altinci.name = "Level6";
        altinci.onClick = new Button.ButtonClickedEvent();
        altinci.onClick.AddListener(() => HangarAnaMenu.Yukle(ScenePath));
        altinci.interactable = true;
        var t = altinci.GetComponentInChildren<Text>();
        if (t != null) t.text = "06  KOKPİT\n<size=17>Kartal Koyu • Ses • His • Ayarlar</size>";
        var dugmeler = new[] { menu.bolum1, menu.bolum2, parent.Find("Level3")?.GetComponent<Button>(), parent.Find("Level4")?.GetComponent<Button>(), parent.Find("Level5")?.GetComponent<Button>(), altinci };
        float y = 300;
        foreach (var b in dugmeler) { if (b == null) continue; Yerlestir(b, y); y -= 94; }
    }

    static void Yerlestir(Button b, float y)
    {
        var r = b.GetComponent<RectTransform>(); r.sizeDelta = new Vector2(540, 86); r.anchoredPosition = new Vector2(0, y);
    }

    void LateUpdate()
    {
        if (menu != null && menu.ilerleme != null)
            menu.ilerleme.text = menu.bolumIlerleme.text = $"KARİYER PUANI: {Rota4Career.SavedPoints} • 6 BÖLÜM AÇIK";
    }
}
