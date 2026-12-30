using UnityEngine;

// Oyuncu ayarları (Bölüm 6 · Kokpit, Hafta 12): müzik sesi, efekt sesi ve ekran sarsıntısı. PlayerPrefs'te kalır.
public static class Bolum6Ayarlar
{
    const string Anahtar = "NUD36.Ayar.";
    public static float Muzik { get => PlayerPrefs.GetFloat(Anahtar + "Muzik", .7f); set { PlayerPrefs.SetFloat(Anahtar + "Muzik", Mathf.Clamp01(value)); Degisti?.Invoke(); } }
    public static float Efekt { get => PlayerPrefs.GetFloat(Anahtar + "Efekt", 1f); set { PlayerPrefs.SetFloat(Anahtar + "Efekt", Mathf.Clamp01(value)); Degisti?.Invoke(); } }
    /// <summary>0: sarsıntı kapalı, 1: tam sarsıntı.</summary>
    public static float Sarsinti { get => PlayerPrefs.GetFloat(Anahtar + "Sarsinti", 1f); set { PlayerPrefs.SetFloat(Anahtar + "Sarsinti", Mathf.Clamp01(value)); Degisti?.Invoke(); } }
    public static event System.Action Degisti;
    public static void Kaydet() => PlayerPrefs.Save();
}
