using UnityEngine;

// Dost ve düşman yalnız renkle değil şekille de ayrılır (renk körlüğünde de okunur):
// dost = bakır üçgen, düşman = gri altıgen. Şekiller kodla çizilir.
public static class Bolum6Sekil
{
    public static readonly Color Bakir = new Color(.85f, .52f, .27f), Gri = new Color(.66f, .67f, .7f);
    static Sprite ucgen, altigen;
    public static Sprite Ucgen => ucgen != null ? ucgen : ucgen = Ciz("Ucgen", 3, 90);
    public static Sprite Altigen => altigen != null ? altigen : altigen = Ciz("Altigen", 6, 0);

    // Düzgün çokgen: kenar sayısı ve ilk köşenin açısı; içi dolu, 2 px koyu kenarlı.
    static Sprite Ciz(string ad, int kenar, float baslangic)
    {
        const int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = ad, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var k = new Vector2[kenar];
        for (int i = 0; i < kenar; i++) { float a = (baslangic + i * 360f / kenar) * Mathf.Deg2Rad; k[i] = new Vector2(.5f + Mathf.Cos(a) * .46f, .5f + Mathf.Sin(a) * .46f); }
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
        {
            var p = new Vector2((x + .5f) / n, (y + .5f) / n); float enYakin = float.MaxValue; bool ic = true;
            for (int i = 0; i < kenar; i++)
            {
                Vector2 a = k[i], b = k[(i + 1) % kenar], ab = b - a; float cross = ab.x * (p.y - a.y) - ab.y * (p.x - a.x);
                if (cross < 0) ic = false;
                enYakin = Mathf.Min(enYakin, Mathf.Abs(cross) / ab.magnitude);
            }
            float kenarPay = 2.2f / n;
            t.SetPixel(x, y, !ic ? Color.clear : enYakin < kenarPay ? new Color(.08f, .07f, .06f, 1) : Color.white);
        }
        t.Apply();
        var s = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), 100); s.name = ad; return s;
    }
}
