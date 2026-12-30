using UnityEngine;
using UnityEngine.Rendering;

// Bölüm 6 · Kokpit: ekran sarsıntısı (screen shake). Bomba isabet edince ve oyuncunun uçağı vurulunca kamera kısa bir an titrer,
// sonra saniyenin bir kesrinde söner. Ayarlardaki "sarsıntı" oranı genliği küçültür; 0 kapatır.
// Kamera yalnız çizilirken kaydırılır, çizimden sonra yerine döner: takip kamerasının hesabı bozulmaz.
[DisallowMultipleComponent]
public sealed class Bolum6Sarsinti : MonoBehaviour
{
    public Bolum5Gorev gorev;
    [Tooltip("Tam güçte en büyük kayma (m).")] public float enCokKayma = .9f;
    [Tooltip("Sarsıntının sönme süresi (sn).")] public float sure = .42f;
    public int Tetiklenme { get; private set; }
    public float SonGenlik { get; private set; }
    /// <summary>Şu anki genlik: sarsıntının başlangıcından geçen süreye göre (takılan karede en çok 1/30 sn ilerler).</summary>
    public float AnlikGenlik
    {
        get
        {
            if (guc <= 0 || Bolum6Ayarlar.Sarsinti <= 0) return 0;
            float gecen = Mathf.Min(Time.unscaledTime - baslangic, (Time.frameCount - baslangicKare) / 30f);
            float k = Mathf.Clamp01(1 - gecen / sure); return guc * k * k;
        }
    }
    public float EnBuyukAnlik => SonGenlik;
    public Vector3 Kayma { get; private set; }

    Camera cam; float guc, baslangic = -99; int baslangicKare = -9999, sonCan = -1; Vector3 eski; bool kaydirildi;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
        RenderPipelineManager.beginCameraRendering += Bas; RenderPipelineManager.endCameraRendering += Son;
        Abone();
    }
    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Bas; RenderPipelineManager.endCameraRendering -= Son;
        if (abone != null) abone.Patladi -= Patladi; abone = null;
    }
    Bolum5Gorev abone;
    void Start() => Abone();
    // Görev, bileşen eklendikten sonra atanır: olay aboneliği atandığı anda (ve sahne değişiminde) kurulur.
    void Abone()
    {
        if (abone == gorev) return;
        if (abone != null) abone.Patladi -= Patladi;
        abone = gorev; if (abone != null) abone.Patladi += Patladi;
    }

    void Patladi(Vector3 nokta, int susan) { if (susan > 0) Sars(1f); }

    /// <summary>Darbe: güç 0..1; ayardaki sarsıntı oranıyla çarpılır.</summary>
    public void Sars(float darbe)
    {
        Tetiklenme++;
        float g = darbe * Bolum6Ayarlar.Sarsinti;
        SonGenlik = g;
        if (g <= 0) { guc = 0; Kayma = Vector3.zero; return; } // kapalı: süren sarsıntı da durur
        guc = Mathf.Max(AnlikGenlik, g); baslangic = Time.unscaledTime; baslangicKare = Time.frameCount;
    }

    void Update()
    {
        Abone();
        if (gorev != null && gorev.ucak != null && gorev.ucak.saglik != null)
        {
            int c = gorev.ucak.saglik.Can;
            if (sonCan >= 0 && c < sonCan && !gorev.Bitti) Sars(.5f);
            sonCan = c;
        }
        if (Bolum6Ayarlar.Sarsinti <= 0) guc = 0;
        float a = AnlikGenlik, t = Time.unscaledTime * 38;
        Kayma = a <= 0 ? Vector3.zero : new Vector3(Mathf.PerlinNoise(t, 1.3f) - .5f, Mathf.PerlinNoise(2.7f, t) - .5f, 0) * 2 * enCokKayma * a;
    }

    void Bas(ScriptableRenderContext c, Camera k)
    {
        if (k != cam || Kayma == Vector3.zero) return;
        eski = k.transform.position; k.transform.position += k.transform.rotation * Kayma; kaydirildi = true;
    }
    void Son(ScriptableRenderContext c, Camera k)
    {
        if (k != cam || !kaydirildi) return;
        k.transform.position = eski; kaydirildi = false;
    }
}
