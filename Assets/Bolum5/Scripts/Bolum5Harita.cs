using UnityEngine;

// Kartal Geçidi haritasının ölçüleri: kurucu araziyi bunlarla oluşturur, görev ve test de aynı sayıları okur.
public static class Bolum5Harita
{
    /// <summary>Geçidin orta çizgisi: z'deki x.</summary>
    public static float GecitX(float z) => 140f * Mathf.Sin((z + 1700f) / 520f);
    /// <summary>Kıyı çizgisi: x'teki z (koy ortada düz, iki yanda burunlara doğru açılır).</summary>
    public static float Kiyi(float x) => 560f + Mathf.Max(0, Mathf.Abs(x) - 520f) * 1.1f;
    /// <summary>Geçidin güney ağzı, koya açılan ucu ve uçağın başladığı yer (z). Uçak geçidin son bölümünde başlar: koya yaklaşık 10 sn.</summary>
    public const float GecitAgziZ = -1740f, KoyGirisiZ = 330f, BaslangicZ = 0f;
    /// <summary>Geçit tabanının yarı genişliği ve duvarların tam yüksekliğe vardığı uzaklık (m).</summary>
    public const float TabanYariGenislik = 72f, DuvarUzakligi = 250f;
    public static readonly float[] SeritX = { -330f, -110f, 110f, 330f };
}
