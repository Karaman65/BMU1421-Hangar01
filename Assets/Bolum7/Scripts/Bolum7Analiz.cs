using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// Bölüm 7 · kara kutu kayıtlarını okur: oturum sayısı, bitirme oranı, itibar dağılımı, vurulma yerleri, ısı haritası.
// Oyundaki KARA KUTU paneli ve editördeki "Kara Kutu Raporu" aynı hesabı kullanır. Gerçek kayıtlar yoksa sayı uydurmaz.
public static class Bolum7Analiz
{
    public struct Olay { public string oturum, tur, ayrinti; public float t, x, z, y; }

    public sealed class Ozet
    {
        public int Oturum, Biten, Kazanan, Vurulma, GecitteVurulma, AvciVurmasi, Bomba, Hedef;
        public List<int> Itibar = new List<int>();
        public List<Vector2> VurulmaYerleri = new List<Vector2>();
        public float BitirmeOrani => Oturum == 0 ? 0 : Kazanan / (float)Oturum;
        public float VurulmaOturumBasina => Oturum == 0 ? 0 : Vurulma / (float)Oturum;
        public float GecitPayi => Vurulma == 0 ? 0 : GecitteVurulma / (float)Vurulma;
        public float OrtalamaItibar => Itibar.Count == 0 ? 0 : (float)Itibar.Average();
        public float MedyanItibar { get { if (Itibar.Count == 0) return 0; var s = Itibar.OrderBy(x => x).ToList(); int n = s.Count; return n % 2 == 1 ? s[n / 2] : (s[n / 2 - 1] + s[n / 2]) / 2f; } }
    }

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static List<Olay> Oku(string klasor)
    {
        var liste = new List<Olay>();
        if (!Directory.Exists(klasor)) return liste;
        foreach (var dosya in Directory.GetFiles(klasor, "oturum_*.csv"))
        {
            string oturum = Path.GetFileNameWithoutExtension(dosya).Substring(7);
            foreach (var satir in File.ReadAllLines(dosya))
            {
                if (satir.StartsWith("#") || satir.StartsWith("t;") || string.IsNullOrWhiteSpace(satir)) continue;
                var p = satir.Split(';'); if (p.Length < 5) continue;
                if (!float.TryParse(p[0], NumberStyles.Float, Inv, out float t)) continue;
                float.TryParse(p[2], NumberStyles.Float, Inv, out float x); float.TryParse(p[3], NumberStyles.Float, Inv, out float z); float.TryParse(p[4], NumberStyles.Float, Inv, out float y);
                liste.Add(new Olay { oturum = oturum, t = t, tur = p[1], x = x, z = z, y = y, ayrinti = p.Length > 5 ? p[5] : "" });
            }
        }
        return liste;
    }

    public static Ozet Hesapla(List<Olay> olaylar)
    {
        var o = new Ozet { Oturum = olaylar.Select(x => x.oturum).Distinct().Count() };
        foreach (var e in olaylar)
        {
            switch (e.tur)
            {
                case "vuruldu":
                    o.Vurulma++; o.VurulmaYerleri.Add(new Vector2(e.x, e.z));
                    if (e.z < Bolum5Harita.KoyGirisiZ) o.GecitteVurulma++;
                    if (e.ayrinti.Contains("kaynak=avci")) o.AvciVurmasi++;
                    break;
                case "bomba": o.Bomba++; break;
                case "hedef": o.Hedef++; break;
                case "bolum_sonu":
                    o.Biten++; if (e.ayrinti.StartsWith("tamam")) o.Kazanan++;
                    var m = Regex.Match(e.ayrinti, @"itibar=(\d+)"); if (m.Success) o.Itibar.Add(int.Parse(m.Groups[1].Value));
                    break;
            }
        }
        return o;
    }

    public static string Rapor(Ozet o, Bolum7Denge d)
    {
        var s = new StringBuilder();
        s.AppendLine($"Oturum: {o.Oturum} (bitirilen {o.Biten}, kazanılan {o.Kazanan}, bitirme oranı %{o.BitirmeOrani * 100:0})");
        s.AppendLine($"Vurulma: {o.Vurulma} (oturum başına {o.VurulmaOturumBasina:0.0}; avcıdan {o.AvciVurmasi}; geçitte %{o.GecitPayi * 100:0})");
        s.AppendLine($"Bomba: {o.Bomba} · durdurulan hedef: {o.Hedef}");
        if (o.Itibar.Count > 0) s.AppendLine($"İtibar (oturum başına): ortalama {o.OrtalamaItibar:0}, medyan {o.MedyanItibar:0}, en düşük {o.Itibar.Min()}, en yüksek {o.Itibar.Max()}");
        if (d != null) s.AppendLine($"Şu anki denge: nişan eşiği {d.nisanEsigi} itibar · avcı ateş aralığı {d.avciAtisAraligi:0.00} sn, hasar {d.avciHasar}, aynı anda {d.ayniAndaAvci}");
        if (o.Oturum == 0) s.AppendLine("Henüz kayıt yok: Bölüm 7'yi kayda izin vererek oyna.");
        return s.ToString();
    }

    // ---------- Harita ve ısı haritası
    public static readonly Rect Alan = Rect.MinMaxRect(-1000, -2200, 1000, 1800); // geçitten koya, kuşbakışı

    /// <summary>Kuşbakışı harita: deniz, kumsal, ova, dağ renkleri; üstüne vurulma noktaları ya da ısı hücreleri.</summary>
    public static Texture2D Harita(int w, int h, Func<float, float, float> yukseklik, List<Vector2> noktalar, bool isi, float hucre = 100)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "KaraKutuHaritasi", filterMode = FilterMode.Bilinear };
        var px = new Color[w * h];
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
        {
            float x = Mathf.Lerp(Alan.xMin, Alan.xMax, (i + .5f) / w), z = Mathf.Lerp(Alan.yMin, Alan.yMax, (j + .5f) / h), y = yukseklik(x, z);
            Color c = y < 0 ? Color.Lerp(new Color(.1f, .25f, .38f), new Color(.2f, .42f, .52f), Mathf.InverseLerp(-24, 0, y))
                    : y < 18 ? new Color(.74f, .67f, .5f)
                    : y < 60 ? new Color(.36f, .44f, .26f)
                    : Color.Lerp(new Color(.42f, .4f, .36f), new Color(.88f, .88f, .9f), Mathf.InverseLerp(200, 560, y));
            px[j * w + i] = c;
        }
        if (isi && noktalar.Count > 0)
        {
            int gx = Mathf.CeilToInt(Alan.width / hucre), gz = Mathf.CeilToInt(Alan.height / hucre); var say = new int[gx, gz]; int enCok = 1;
            foreach (var n in noktalar) { int a = Mathf.FloorToInt((n.x - Alan.xMin) / hucre), b = Mathf.FloorToInt((n.y - Alan.yMin) / hucre); if (a < 0 || b < 0 || a >= gx || b >= gz) continue; enCok = Mathf.Max(enCok, ++say[a, b]); }
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                int a = (int)(i / (float)w * gx), b = (int)(j / (float)h * gz); if (say[a, b] == 0) continue;
                float k = say[a, b] / (float)enCok; var isiRenk = Color.Lerp(new Color(1, .85f, .2f), new Color(.9f, .1f, .05f), k);
                px[j * w + i] = Color.Lerp(px[j * w + i], isiRenk, .35f + .5f * k);
            }
        }
        else
            foreach (var n in noktalar)
            {
                int ci = (int)((n.x - Alan.xMin) / Alan.width * w), cj = (int)((n.y - Alan.yMin) / Alan.height * h);
                for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++)
                {
                    int i = ci + di, j = cj + dj; if (i < 0 || j < 0 || i >= w || j >= h || di * di + dj * dj > 9) continue;
                    px[j * w + i] = di * di + dj * dj > 5 ? new Color(.1f, .05f, .05f) : new Color(.95f, .15f, .1f);
                }
            }
        t.SetPixels(px); t.Apply(); return t;
    }
}
