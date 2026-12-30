using UnityEngine;
using UnityEngine.UI;

// Ana menüye dördüncü bölüm girişi ekler. Rota7Menu üçüncüyü ekledikten sonra çalışır;
// mevcut menü tasarımı ve kayıtları değişmez.
[DefaultExecutionOrder(100)]
public sealed class Bolum4Menu : MonoBehaviour
{
    public const string ScenePath = "Assets/Bolum4/Bolum4_KursunDaglari.unity";
    HangarAnaMenu menu; Button dorduncu;

    void Start()
    {
        menu = GetComponent<HangarAnaMenu>();
        if (menu == null || menu.bolum2 == null) return;
        var parent = menu.bolum2.transform.parent;
        var ucuncu = parent.Find("Level3")?.GetComponent<Button>();
        dorduncu = Instantiate(menu.bolum2, parent);
        dorduncu.name = "Level4";
        dorduncu.onClick = new Button.ButtonClickedEvent();
        dorduncu.onClick.AddListener(() => HangarAnaMenu.Yukle(ScenePath));
        dorduncu.interactable = true;
        var t = dorduncu.GetComponentInChildren<Text>();
        if (t != null) t.text = "04  KURŞUN DAĞLARI\n<size=20>Tren • Tank • Uçaksavar</size>";
        Yerlestir(menu.bolum1, 270); Yerlestir(menu.bolum2, 130);
        if (ucuncu != null) Yerlestir(ucuncu, -10);
        Yerlestir(dorduncu, -150);
    }

    static void Yerlestir(Button b, float y)
    {
        var r = b.GetComponent<RectTransform>(); r.sizeDelta = new Vector2(540, 124); r.anchoredPosition = new Vector2(0, y);
    }

    void LateUpdate()
    {
        if (menu != null && menu.ilerleme != null)
            menu.ilerleme.text = menu.bolumIlerleme.text = $"KARİYER PUANI: {Rota4Career.SavedPoints} • 4 BÖLÜM AÇIK";
    }
}
