using System.Collections.Generic;
using UnityEngine;

// Kumsalın yol ağı (Hafta 11 · Düşman Hattı): kıyı bir ızgaraya (graf) bölünür, her geçilebilir kare bir düğümdür.
// Geçilemeyen kare: denizin içi, dik yamaç, kaya ve enkaz (Bolum5Engel). Tanklar toplanma noktasına
// giden en ucuz yolu A* ile (f = g + h, h: sekiz yönlü uzaklık) bulur. Bir engel eklenip kalkınca Surum artar,
// yoldaki tanklar yeniden arar.
[DisallowMultipleComponent]
public sealed class Bolum5Yol : MonoBehaviour
{
    public Transform toplanma;
    public Vector2 xAraligi = new Vector2(-720, 720), zAraligi = new Vector2(230, 600);
    [Min(1)] public float hucre = 5f;
    [Tooltip("Tankın engelden uzak durduğu pay (m).")] public float pay = 3.5f;
    public float enAlcak = -1.6f, enYuksek = 30f, enDik = 26f;

    public int Surum { get; private set; } = 1;
    public int En => nx; public int Boy => nz;
    readonly List<Bolum5Engel> engeller = new List<Bolum5Engel>();
    bool[] kapali; int nx, nz; bool kirli = true;

    public IReadOnlyList<Bolum5Engel> Engeller => engeller;

    public void Kaydet(Bolum5Engel e) { if (!engeller.Contains(e)) { engeller.Add(e); kirli = true; Surum++; } }
    public void Sil(Bolum5Engel e) { if (engeller.Remove(e)) { kirli = true; Surum++; } }

    public Vector3 ToplanmaYeri(int i)
    {
        Vector3 m = toplanma != null ? toplanma.position : transform.position;
        int halka = i / 8; float r = 14 + halka * 10, a = (i % 8) * 45f + halka * 22.5f;
        Vector3 p = m + Quaternion.Euler(0, a, 0) * Vector3.forward * r;
        return Yer(p);
    }

    static Vector3 Yer(Vector3 p)
    {
        var t = Terrain.activeTerrain; if (t != null) p.y = t.SampleHeight(p) + t.transform.position.y;
        return p;
    }

    void Insa()
    {
        kirli = false;
        nx = Mathf.CeilToInt((xAraligi.y - xAraligi.x) / hucre); nz = Mathf.CeilToInt((zAraligi.y - zAraligi.x) / hucre);
        kapali = new bool[nx * nz];
        var t = Terrain.activeTerrain;
        for (int z = 0; z < nz; z++)
            for (int x = 0; x < nx; x++)
            {
                Vector3 p = Merkez(x, z);
                bool k = false;
                if (t != null)
                {
                    float y = t.SampleHeight(p) + t.transform.position.y;
                    Vector3 n = t.transform.InverseTransformPoint(p); var td = t.terrainData;
                    float dik = td.GetSteepness(n.x / td.size.x, n.z / td.size.z);
                    k = y < enAlcak || y > enYuksek || dik > enDik;
                }
                kapali[z * nx + x] = k;
            }
        foreach (var e in engeller)
        {
            if (e == null) continue;
            var b = e.Sinir; b.Expand(new Vector3(pay * 2, 0, pay * 2));
            int x0 = Mathf.Max(0, Mathf.FloorToInt((b.min.x - xAraligi.x) / hucre)), x1 = Mathf.Min(nx - 1, Mathf.FloorToInt((b.max.x - xAraligi.x) / hucre));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((b.min.z - zAraligi.x) / hucre)), z1 = Mathf.Min(nz - 1, Mathf.FloorToInt((b.max.z - zAraligi.x) / hucre));
            for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) kapali[z * nx + x] = true;
        }
    }

    public Vector3 Merkez(int x, int z) => new Vector3(xAraligi.x + (x + .5f) * hucre, 0, zAraligi.x + (z + .5f) * hucre);
    bool Hucre(Vector3 p, out int x, out int z)
    {
        x = Mathf.FloorToInt((p.x - xAraligi.x) / hucre); z = Mathf.FloorToInt((p.z - zAraligi.x) / hucre);
        return x >= 0 && z >= 0 && x < nx && z < nz;
    }

    public bool Kapali(Vector3 p)
    {
        if (kirli) Insa();
        return !Hucre(p, out int x, out int z) || kapali[z * nx + x];
    }

    /// <summary>a'dan b'ye en ucuz yol (dünya noktaları). Yol yoksa null.</summary>
    public List<Vector3> Bul(Vector3 a, Vector3 b, out int acilan)
    {
        if (kirli) Insa();
        acilan = 0;
        if (!Hucre(a, out int ax, out int az) || !Hucre(b, out int bx, out int bz)) return null;
        int bas = EnYakinAcik(ax, az), son = EnYakinAcik(bx, bz);
        if (bas < 0 || son < 0) return null;
        int n = nx * nz;
        var g = new float[n]; var gelis = new int[n]; var kapandi = new bool[n];
        for (int i = 0; i < n; i++) { g[i] = float.MaxValue; gelis[i] = -1; }
        var acik = new Yigin();
        g[bas] = 0; acik.Ekle(bas, H(bas, son));
        int[] dx = { 1, -1, 0, 0, 1, 1, -1, -1 }, dz = { 0, 0, 1, -1, 1, -1, 1, -1 };
        while (acik.Sayi > 0)
        {
            int c = acik.Al();
            if (kapandi[c]) continue;
            kapandi[c] = true; acilan++;
            if (c == son) break;
            int cx = c % nx, cz = c / nx;
            for (int k = 0; k < 8; k++)
            {
                int x = cx + dx[k], z = cz + dz[k];
                if (x < 0 || z < 0 || x >= nx || z >= nz) continue;
                int j = z * nx + x;
                if (kapali[j] || kapandi[j]) continue;
                if (k >= 4 && (kapali[cz * nx + x] || kapali[z * nx + cx])) continue; // köşe kesme yok
                float yeni = g[c] + (k < 4 ? 1f : 1.41421f);
                if (yeni < g[j]) { g[j] = yeni; gelis[j] = c; acik.Ekle(j, yeni + H(j, son)); }
            }
        }
        if (!kapandi[son]) return null;
        var hucreler = new List<int>();
        for (int c = son; c >= 0; c = gelis[c]) hucreler.Add(c);
        hucreler.Reverse();
        // Aynı doğrultudaki ara noktaları at (yalnız dönüşler kalır)
        var yol = new List<Vector3>();
        for (int i = 0; i < hucreler.Count; i++)
        {
            if (i > 0 && i < hucreler.Count - 1)
            {
                int p0 = hucreler[i - 1], p1 = hucreler[i], p2 = hucreler[i + 1];
                if (p1 - p0 == p2 - p1) continue;
            }
            yol.Add(Yer(Merkez(hucreler[i] % nx, hucreler[i] / nx)));
        }
        yol.Add(Yer(b));
        return yol;
    }

    float H(int a, int b)
    {
        int ddx = Mathf.Abs(a % nx - b % nx), ddz = Mathf.Abs(a / nx - b / nx);
        return Mathf.Max(ddx, ddz) + .41421f * Mathf.Min(ddx, ddz);
    }

    int EnYakinAcik(int x, int z)
    {
        for (int r = 0; r < 12; r++)
            for (int ddz = -r; ddz <= r; ddz++)
                for (int ddx = -r; ddx <= r; ddx++)
                {
                    if (Mathf.Max(Mathf.Abs(ddx), Mathf.Abs(ddz)) != r) continue;
                    int xx = x + ddx, zz = z + ddz;
                    if (xx < 0 || zz < 0 || xx >= nx || zz >= nz) continue;
                    if (!kapali[zz * nx + xx]) return zz * nx + xx;
                }
        return -1;
    }

    // Küçük ikili yığın (öncelik kuyruğu): en küçük f önce.
    sealed class Yigin
    {
        readonly List<int> d = new List<int>(); readonly List<float> f = new List<float>();
        public int Sayi => d.Count;
        public void Ekle(int i, float p)
        {
            d.Add(i); f.Add(p); int c = d.Count - 1;
            while (c > 0) { int u = (c - 1) / 2; if (f[u] <= f[c]) break; Degis(u, c); c = u; }
        }
        public int Al()
        {
            int s = d[0]; int last = d.Count - 1; d[0] = d[last]; f[0] = f[last]; d.RemoveAt(last); f.RemoveAt(last);
            int c = 0;
            while (true)
            {
                int l = c * 2 + 1, r = l + 1, m = c;
                if (l < d.Count && f[l] < f[m]) m = l;
                if (r < d.Count && f[r] < f[m]) m = r;
                if (m == c) break; Degis(m, c); c = m;
            }
            return s;
        }
        void Degis(int a, int b) { (d[a], d[b]) = (d[b], d[a]); (f[a], f[b]) = (f[b], f[a]); }
    }
}
