using UnityEngine;

// Lokomotif ve vagonlar rayı mesafeyle izler: her araç ön ve arka bojisi
// rayın üstünde kalacak şekilde konumlanır, böylece virajda raydan çıkmaz.
[DisallowMultipleComponent, RequireComponent(typeof(Saglik))]
public sealed class Bolum4Tren : MonoBehaviour
{
    public Bolum4Ray ray;
    public Bolum4Gorev gorev;
    [Tooltip("Lokomotif önde; sonra vagonlar.")] public Transform[] araclar;
    public float[] aracBoylari;
    [Min(0)] public float bosluk = 1.2f;
    [Min(1), Tooltip("Düşmanlar kapalıyken güvenli bölgeye varış süresi (saniye).")] public float yolculukSuresi = 300f;
    [Min(0)] public float rayUstu = .55f;

    public Saglik Saglik { get; private set; }
    public float Ilerleme { get; private set; }
    public float BaslangicS { get; private set; }
    public float Hiz { get; private set; }
    public bool Vardi { get; private set; }
    public bool Durdu { get; private set; }
    public float KalanSure => Hiz > 0 ? Mathf.Max(0, (ray.Uzunluk - Ilerleme) / Hiz) : 0;
    public Vector3 Konum => araclar != null && araclar.Length > 0 ? araclar[0].position : transform.position;
    public Vector3 HizVektoru => (Vardi || Durdu) ? Vector3.zero : ray.Yon(Ilerleme) * Hiz;
    public float ToplamBoy { get { float t = 0; for (int i = 0; i < aracBoylari.Length; i++) t += aracBoylari[i] + (i > 0 ? bosluk : 0); return t; } }

    void Awake()
    {
        Saglik = GetComponent<Saglik>();
        Saglik.Oldu += () => Durdu = true;
        BasaKoy();
    }

    /// <summary>Treni kalkış istasyonuna koyar; kurucu da editörde çağırır.</summary>
    public void BasaKoy()
    {
        BaslangicS = ToplamBoy + 2f;
        Ilerleme = BaslangicS;
        Hiz = (ray.Uzunluk - BaslangicS) / Mathf.Max(1, yolculukSuresi);
        Vardi = Durdu = false;
        Yerlestir();
    }

    void Update()
    {
        if (gorev != null && gorev.Bitti) return;
        if (!Vardi && !Durdu)
        {
            Ilerleme = Mathf.Min(ray.Uzunluk, Ilerleme + Hiz * Time.deltaTime);
            if (Ilerleme >= ray.Uzunluk) Vardi = true;
        }
        Yerlestir();
    }

    public void Yerlestir()
    {
        float bas = Ilerleme;
        for (int i = 0; i < araclar.Length; i++)
        {
            float boy = aracBoylari[i];
            float merkez = bas - boy * .5f;
            Vector3 on = ray.Konum(merkez + boy * .35f), arka = ray.Konum(merkez - boy * .35f);
            Vector3 yon = on - arka;
            araclar[i].position = (on + arka) * .5f + Vector3.up * rayUstu;
            if (yon.sqrMagnitude > .0001f) araclar[i].rotation = Quaternion.LookRotation(yon.normalized, Vector3.up);
            bas -= boy + bosluk;
        }
    }

    /// <summary>Test: düşman yokken varış süresi.</summary>
    public float HesaplananSure => (ray.Uzunluk - BaslangicS) / Mathf.Max(.001f, Hiz);
}
