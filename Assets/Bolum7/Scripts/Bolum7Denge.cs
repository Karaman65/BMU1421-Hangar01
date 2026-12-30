using UnityEngine;

// Bölüm 7 · Denge verisi (Hafta 13): sayılar koddan ayrı, bir varlıkta (Assets/Bolum7/Denge/Denge.asset).
// Oyun testinden ve kara kutu kaydından gelen sayılara göre burada değiştirilir; her değişiklik DENGE_NOTU.md'ye yazılır.
[CreateAssetMenu(menuName = "NU.D.36/Bölüm 7 Denge Verisi", fileName = "Denge")]
public sealed class Bolum7Denge : ScriptableObject
{
    [Header("İtibar")]
    [Tooltip("Kartal Nişanı bu toplam itibarda açılır.")] public int nisanEsigi = 600;
    public int gemiPuani = 25, avciPuani = 15, tankCezasi = 10, zaferPuani = 100;

    [Header("Avcı saldırganlığı")]
    [Min(0)] public int ayniAndaAvci = 2;
    [Min(0)] public int toplamAvci = 4;
    [Tooltip("İki atış arası (sn): büyüdükçe avcı daha az ateş eder.")] [Min(.05f)] public float avciAtisAraligi = .3f;
    [Min(0)] public int avciHasar = 2;
    [Tooltip("Atış saçılması (derece): büyüdükçe isabet düşer.")] [Range(0, 15)] public float avciSacilma = 1.4f;
    [Tooltip("Görüş konisinin yarı açısı (derece).")] [Range(10, 90)] public float avciGorusAcisi = 50;
}
