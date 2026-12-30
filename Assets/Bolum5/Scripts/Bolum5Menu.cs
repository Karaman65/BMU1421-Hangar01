using UnityEngine;
using UnityEngine.UI;

// Ana menüye beşinci bölüm girişi ekler. Bolum4Menu (100) dördüncüyü ekledikten sonra çalışır (110)
// ve beş düğmeyi yeniden dizer; mevcut menü tasarımı ve kayıtları değişmez.
[DefaultExecutionOrder(110)]
public sealed class Bolum5Menu : MonoBehaviour
{
    public const string ScenePath = "Assets/Bolum5/Bolum5_KartalGecidi.unity";
    HangarAnaMenu menu; Button besinci;

    void Start()
    {
        menu = GetComponent<HangarAnaMenu>();
        if (menu == null || menu.bolum2 == null) return;
        var parent = menu.bolum2.transform.parent;
        besinci = Instantiate(menu.bolum2, parent);
        besinci.name = "Level5";
        besinci.onClick = new Button.ButtonClickedEvent();
        besinci.onClick.AddListener(() => HangarAnaMenu.Yukle(ScenePath));
        besinci.interactable = true;
        var t = besinci.GetComponentInChildren<Text>();
        if (t != null) t.text = "05  KARTAL GEÇİDİ\n<size=18>Geçit • Koy • Çıkarma gemileri</size>";
        var dugmeler = new[] { menu.bolum1, menu.bolum2, parent.Find("Level3")?.GetComponent<Button>(), parent.Find("Level4")?.GetComponent<Button>(), besinci };
        float y = 290;
        foreach (var b in dugmeler) { if (b == null) continue; Yerlestir(b, y); y -= 112; }
    }

    static void Yerlestir(Button b, float y)
    {
        var r = b.GetComponent<RectTransform>(); r.sizeDelta = new Vector2(540, 102); r.anchoredPosition = new Vector2(0, y);
    }

    void LateUpdate()
    {
        if (menu != null && menu.ilerleme != null)
            menu.ilerleme.text = menu.bolumIlerleme.text = $"KARİYER PUANI: {Rota4Career.SavedPoints} • 5 BÖLÜM AÇIK";
    }
}
