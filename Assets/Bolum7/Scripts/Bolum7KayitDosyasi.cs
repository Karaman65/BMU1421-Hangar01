using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Bölüm 7 · ilerleme kaydı: sürüm numaralı JSON dosyası (kayit.json).
// Kaydedilen: oyuncunun emeği (itibar, açılan ve tamamlanan bölümler, oturum sayısı, olay kaydı tercihi).
// Kaydedilmeyen: yeniden hesaplanabilen şeyler (mermiler, parçacıklar, sarsıntı).
// Güvenli yazma: önce .tmp'ye yaz, okuyup denetle, eski dosyayı .bak olarak tut, sonra adını değiştir.
// Eski sürüm dosyası açılır: eksik alan varsayılan değerle dolar. Dosya yoksa ya da bozuksa oyun baştan (bölüm 1 açık) başlar.
[Serializable]
public sealed class Bolum7KayitVerisi
{
    public int surum = Bolum7KayitDosyasi.Surum;
    public int itibar;
    public List<int> acilanBolumler = new List<int> { 1, 2, 3, 4, 5, 6, 7 };
    public List<int> tamamlananBolumler = new List<int>();
    public int oturumSayisi;
    public int enIyiItibar;
    public bool olayKaydi = true;
    public bool onamGosterildi;
}

public static class Bolum7KayitDosyasi
{
    public const int Surum = 2;
    static string klasor; static Bolum7KayitVerisi onbellek;
    /// <summary>Kayıt klasörü (test başka bir klasör verebilir).</summary>
    public static string Klasor { get => klasor ?? Path.Combine(Application.persistentDataPath, "NUD36"); set { klasor = value; onbellek = null; } }
    public static string Yol => Path.Combine(Klasor, "kayit.json");
    /// <summary>Son yüklemede ne oldu: yeni, okundu, yükseltildi, yedekten, bozuk.</summary>
    public static string SonDurum { get; private set; } = "";

    public static Bolum7KayitVerisi Yukle(bool diskten = false)
    {
        if (!diskten && onbellek != null) return onbellek;
        if (Oku(Yol, out var v, out int eski)) SonDurum = eski < Surum ? $"sürüm {eski} → {Surum} yükseltildi" : "okundu";
        else if (Oku(Yol + ".bak", out v, out eski)) SonDurum = "ana dosya bozuk, yedekten açıldı";
        else { v = new Bolum7KayitVerisi(); SonDurum = File.Exists(Yol) ? "bozuk dosya, baştan başlandı" : "yeni kayıt"; }
        v.surum = Surum;
        if (v.acilanBolumler == null || v.acilanBolumler.Count == 0) v.acilanBolumler = new List<int> { 1 };
        if (v.tamamlananBolumler == null) v.tamamlananBolumler = new List<int>();
        return onbellek = v;
    }

    static bool Oku(string yol, out Bolum7KayitVerisi v, out int eskiSurum)
    {
        v = null; eskiSurum = 0;
        try
        {
            if (!File.Exists(yol)) return false;
            string metin = File.ReadAllText(yol);
            if (string.IsNullOrWhiteSpace(metin) || !metin.TrimEnd().EndsWith("}")) return false; // yarım yazılmış dosya
            var y = new Bolum7KayitVerisi { surum = 1 };     // dosyada "surum" yoksa sürüm 1 sayılır
            JsonUtility.FromJsonOverwrite(metin, y);          // eksik alanlar varsayılan değerinde kalır
            eskiSurum = y.surum; v = y; return true;
        }
        catch (Exception) { return false; }
    }

    public static void Kaydet(Bolum7KayitVerisi v)
    {
        Directory.CreateDirectory(Klasor);
        v.surum = Surum;
        string json = JsonUtility.ToJson(v, true), tmp = Yol + ".tmp";
        File.WriteAllText(tmp, json);                                        // 1 · yaz
        var kontrol = new Bolum7KayitVerisi(); JsonUtility.FromJsonOverwrite(File.ReadAllText(tmp), kontrol);
        if (kontrol.itibar != v.itibar || kontrol.surum != Surum) throw new IOException("Kayıt denetlenemedi: " + tmp); // 2 · denetle
        if (File.Exists(Yol)) File.Replace(tmp, Yol, Yol + ".bak");          // 3-4 · yedekle, adını değiştir
        else File.Move(tmp, Yol);
        onbellek = v;
    }

    /// <summary>"Oyun kapatılıp açıldı": bellekteki kopyayı unut, sonraki yükleme diskten okur.</summary>
    public static void BellegiBosalt() => onbellek = null;
}
