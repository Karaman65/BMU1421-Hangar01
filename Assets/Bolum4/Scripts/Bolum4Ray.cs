using UnityEngine;

// Bölüm 4: ray hattı. Kontrol noktaları Catmull-Rom eğrisiyle yumuşatılır,
// sonra mesafeye göre örneklenir. Tren ve düşman yerleşimi aynı tabloyu kullanır.
[DisallowMultipleComponent]
public sealed class Bolum4Ray : MonoBehaviour
{
    [Tooltip("Dünya koordinatında kontrol noktaları (y = ray yüksekliği).")]
    public Vector3[] noktalar;
    [Min(1)] public float ornekAdimi = 4f;

    Vector3[] tablo; float[] mesafe;
    public float Uzunluk { get { Hazirla(); return mesafe[mesafe.Length - 1]; } }

    void Awake() { Hazirla(); }

    public void Yenile() { tablo = null; Hazirla(); }

    void Hazirla()
    {
        if (tablo != null) return;
        tablo = Ornekle(noktalar, ornekAdimi, out mesafe);
    }

    public static Vector3[] Ornekle(Vector3[] p, float adim, out float[] kumulatif)
    {
        var liste = new System.Collections.Generic.List<Vector3>();
        for (int i = 0; i < p.Length - 1; i++)
        {
            Vector3 p0 = p[Mathf.Max(0, i - 1)], p1 = p[i], p2 = p[i + 1], p3 = p[Mathf.Min(p.Length - 1, i + 2)];
            int n = Mathf.Max(2, Mathf.CeilToInt(Vector3.Distance(p1, p2) / Mathf.Max(.5f, adim)));
            for (int k = 0; k < n; k++) liste.Add(CatmullRom(p0, p1, p2, p3, k / (float)n));
        }
        liste.Add(p[p.Length - 1]);
        kumulatif = new float[liste.Count];
        for (int i = 1; i < liste.Count; i++) kumulatif[i] = kumulatif[i - 1] + Vector3.Distance(liste[i - 1], liste[i]);
        return liste.ToArray();
    }

    static Vector3 CatmullRom(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return .5f * (2 * b + (-a + c) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (-a + 3 * b - 3 * c + d) * t3);
    }

    /// <summary>Hat başından s metre ilerideki nokta.</summary>
    public Vector3 Konum(float s)
    {
        Hazirla();
        s = Mathf.Clamp(s, 0, mesafe[mesafe.Length - 1]);
        int lo = 0, hi = mesafe.Length - 1;
        while (hi - lo > 1) { int mid = (lo + hi) / 2; if (mesafe[mid] <= s) lo = mid; else hi = mid; }
        float seg = Mathf.Max(.0001f, mesafe[hi] - mesafe[lo]);
        return Vector3.Lerp(tablo[lo], tablo[hi], (s - mesafe[lo]) / seg);
    }

    public Vector3 Yon(float s)
    {
        Vector3 d = Konum(s + 2f) - Konum(s - 2f);
        return d.sqrMagnitude > .0001f ? d.normalized : Vector3.forward;
    }

    /// <summary>Verilen noktaya en yakın hat mesafesi ve yatay uzaklık (kaba arama).</summary>
    public float EnYakin(Vector3 p, out float yatayUzaklik)
    {
        Hazirla();
        float best = float.MaxValue; int bi = 0;
        for (int i = 0; i < tablo.Length; i++)
        {
            float dx = tablo[i].x - p.x, dz = tablo[i].z - p.z, d = dx * dx + dz * dz;
            if (d < best) { best = d; bi = i; }
        }
        yatayUzaklik = Mathf.Sqrt(best);
        return mesafe[bi];
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (noktalar == null || noktalar.Length < 2) return;
        var t = Ornekle(noktalar, 20, out _);
        Gizmos.color = Color.yellow;
        for (int i = 1; i < t.Length; i++) Gizmos.DrawLine(t[i - 1], t[i]);
    }
#endif
}
