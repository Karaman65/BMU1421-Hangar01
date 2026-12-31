using UnityEngine;
using UnityEngine.UI;

// Ana menüye yedinci bölüm girişi ekler (Bolum6Menu'dan sonra, 130) ve yedi düğmeyi yeniden dizer.
// İlerleme satırı sürüm numaralı kayıt dosyasından okunur: oyun kapatılıp açılınca itibar geri gelir.
[DefaultExecutionOrder(130)]
public sealed class Bolum7Menu : MonoBehaviour
{
    public const string ScenePath = "Assets/Bolum7/Bolum7_Denge.unity";
    HangarAnaMenu menu; Button yedinci;

    void Start()
    {
        menu = GetComponent<HangarAnaMenu>();
        if (menu == null || menu.bolum2 == null) return;
        var parent = menu.bolum2.transform.parent;
        yedinci = Instantiate(menu.bolum2, parent);
        yedinci.name = "Level7";
        yedinci.onClick = new Button.ButtonClickedEvent();
        yedinci.onClick.AddListener(() => HangarAnaMenu.Yukle(ScenePath));
        yedinci.interactable = true;
        var t = yedinci.GetComponentInChildren<Text>();
        if (t != null) t.text = "07  DENGE\n<size=16>Kara kutu • Havuz • Kayıt • Profil</size>";
        var dugmeler = new[] { menu.bolum1, menu.bolum2, parent.Find("Level3")?.GetComponent<Button>(), parent.Find("Level4")?.GetComponent<Button>(), parent.Find("Level5")?.GetComponent<Button>(), parent.Find("Level6")?.GetComponent<Button>(), yedinci };
        float y = 312;
        foreach (var b in dugmeler) { if (b == null) continue; var r = b.GetComponent<RectTransform>(); r.sizeDelta = new Vector2(540, 74); r.anchoredPosition = new Vector2(0, y); y -= 82; }
        // Sıfırlama Bölüm 7'yi de kapsar: onay penceresi bunu söyler
        var uyari = menu.sifirlaOnay != null ? menu.sifirlaOnay.transform.Find("Paper/Warning") : null;
        if (uyari != null) uyari.GetComponent<Text>().text = "Kariyer puanı ve Bölüm 7 ilerlemesi\n(itibar, oturum sayısı) sıfırlanır.\nBölümler açık kalır.\nBu işlem geri alınamaz.";
    }

    void LateUpdate()
    {
        if (menu == null || menu.ilerleme == null) return;
        var k = Bolum7KayitDosyasi.Yukle();
        menu.ilerleme.text = menu.bolumIlerleme.text = $"İTİBAR: {k.itibar} • {k.acilanBolumler.Count} BÖLÜM AÇIK • KAYIT v{k.surum}";
    }
}
