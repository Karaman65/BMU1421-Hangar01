using System.IO;
using UnityEditor;
using UnityEngine;

// Editör menüsü: Hangar 01 → Bolum7 → Kara Kutu Raporu.
// Bu bilgisayardaki gerçek oturum kayıtlarını okur; sayıları ve vurulma ısı haritasını Assets/Bolum7/Denge altına yazar.
// Denge notundaki "dayandığı sayı" buradan alınır. Kayıt yoksa sayı uydurmaz, "henüz kayıt yok" yazar.
public static class Bolum7Rapor
{
    [MenuItem("Hangar 01/Bolum7/Kara Kutu Raporu")]
    public static void Olustur()
    {
        string klasor = Bolum7KaraKutu.Klasor, cikti = "Assets/Bolum7/Denge";
        Directory.CreateDirectory(cikti);
        var olaylar = Bolum7Analiz.Oku(klasor);
        var oz = Bolum7Analiz.Hesapla(olaylar);
        var d = AssetDatabase.LoadAssetAtPath<Bolum7Denge>(Bolum5Kurucu.DengeYolu);
        File.WriteAllBytes(cikti + "/IsiHaritasi.png", Bolum7Analiz.Harita(400, 800, Bolum5Kurucu.Yukseklik, oz.VurulmaYerleri, true).EncodeToPNG());
        File.WriteAllBytes(cikti + "/VurulmaNoktalari.png", Bolum7Analiz.Harita(400, 800, Bolum5Kurucu.Yukseklik, oz.VurulmaYerleri, false).EncodeToPNG());
        File.WriteAllText(cikti + "/KaraKutuRaporu.md",
            $"# Kara Kutu Raporu\n\nKayıt klasörü: `{klasor.Replace('\\', '/')}`  \nOluşturma: {System.DateTime.Now:yyyy-MM-dd HH:mm}\n\n```\n{Bolum7Analiz.Rapor(oz, d)}```\n\n" +
            "![Isı haritası](IsiHaritasi.png) ![Vurulma noktaları](VurulmaNoktalari.png)\n\nAşağıda geçit, yukarıda Kartal Koyu. Sayılar yalnız bu bilgisayardaki gerçek oturumlardan gelir.\n");
        AssetDatabase.Refresh();
        Debug.Log("Kara kutu raporu yazıldı: " + cikti + "/KaraKutuRaporu.md\n" + Bolum7Analiz.Rapor(oz, d));
        EditorUtility.RevealInFinder(cikti + "/KaraKutuRaporu.md");
    }
}
