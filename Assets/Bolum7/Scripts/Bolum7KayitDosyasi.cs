using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;

// Bölüm 7 · ilerleme kaydı: sürüm numaralı JSON dosyası (kayit.json).
// Kaydedilen: oyuncunun emeği (itibar, açılan ve tamamlanan bölümler, oturum sayısı, olay kaydı tercihi).
// Kaydedilmeyen: yeniden hesaplanabilen şeyler (mermiler, parçacıklar, sarsıntı).
// Güvenli yazma: önce .tmp'ye yaz, okuyup denetle, eski dosyayı .bak olarak tut, sonra adını değiştir.
// Dosya o an yazılamıyorsa (virüs taraması, yedekleme) birkaç kez dener; yine olmazsa oyun bellekteki değerle sürer, hata oyuna fırlamaz.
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

    const int Deneme = 5, AraMs = 25; // en çok yaklaşık 0,1 sn bekler

    /// <summary>Kaydeder; hiçbir durumda oyuna hata fırlatmaz. Diske yazılamazsa false döner, değer bellekte kalır ve sonraki kayıtla yazılır.</summary>
    public static bool Kaydet(Bolum7KayitVerisi v)
    {
        v.surum = Surum; onbellek = v;
        string tmp = Yol + ".tmp"; Exception hata = null;
        if (Dene(() => TmpYaz(tmp, v), Deneme, ref hata))
        {
            if (Dene(() => { if (File.Exists(Yol)) File.Replace(tmp, Yol, Yol + ".bak"); else File.Move(tmp, Yol); }, Deneme, ref hata)) return true; // 3-4 · yedekle, adını değiştir
            if (Dene(() => File.Copy(tmp, Yol, true), 1, ref hata)) return true; // ad değiştirilemiyor ama içine yazılabiliyor
        }
        Debug.LogWarning("[Kayıt] kayit.json yazılamadı, oyun bellekteki değerle sürüyor: " + hata?.Message);
        return false;
    }

    static void TmpYaz(string tmp, Bolum7KayitVerisi v)
    {
        Directory.CreateDirectory(Klasor);
        File.WriteAllText(tmp, JsonUtility.ToJson(v, true));                 // 1 · yaz
        var kontrol = new Bolum7KayitVerisi(); JsonUtility.FromJsonOverwrite(File.ReadAllText(tmp), kontrol);
        if (kontrol.itibar != v.itibar || kontrol.surum != Surum) throw new IOException("Kayıt denetlenemedi: " + tmp); // 2 · denetle
    }

    static bool Dene(Action adim, int kez, ref Exception hata)
    {
        for (int i = 0; i < kez; i++)
        {
            if (i > 0) Thread.Sleep(AraMs);
            try { adim(); return true; } catch (Exception e) { hata = e; }
        }
        return false;
    }

    /// <summary>"İLERLEMEYİ SIFIRLA": itibar, tamamlanan bölümler ve oturum sayısı sıfırlanır; olay kaydı tercihi kalır.</summary>
    public static bool IlerlemeyiSifirla()
    {
        var k = Yukle(); k.itibar = k.enIyiItibar = k.oturumSayisi = 0; k.tamamlananBolumler.Clear();
        return Kaydet(k);
    }

    /// <summary>"Oyun kapatılıp açıldı": bellekteki kopyayı unut, sonraki yükleme diskten okur.</summary>
    public static void BellegiBosalt() => onbellek = null;
}
