using System.Collections.Generic;
using UnityEngine;

// Bölüm 7 · nesne havuzu: mermiler ve patlamalar her atışta yeniden yaratılmaz.
// Baştan yaratılır, kullanılınca kapatılıp havuza geri verilir; çöp toplayıcı oyunu durdurmaz.
// Düşman mermisi (Mermi), oyuncu mermisi (Rota5OyuncuMermisi) ve patlama (parçacık + ses) havuzdan gelir.
[DisallowMultipleComponent]
public sealed class Bolum7Havuz : MonoBehaviour
{
    public Bolum5Gorev gorev;
    [Min(1)] public int dusmanOnden = 48, oyuncuOnden = 48, patlamaOnden = 8;

    public int DusmanYaratilan { get; private set; }
    public int DusmanAlinan { get; private set; }
    public int OyuncuYaratilan { get; private set; }
    public int OyuncuAlinan { get; private set; }
    public int PatlamaYaratilan { get; private set; }
    public int PatlamaAlinan { get; private set; }

    readonly Stack<Mermi> dusman = new Stack<Mermi>();
    readonly Stack<Rota5OyuncuMermisi> oyuncu = new Stack<Rota5OyuncuMermisi>();
    readonly Stack<Patlayan> patlama = new Stack<Patlayan>();
    Mermi dusmanPrefab; Rota5OyuncuMermisi oyuncuPrefab; Transform kok; Material patlamaMat;

    sealed class Patlayan { public GameObject go; public ParticleSystem ates, duman; public AudioSource ses; public float bitis; }
    readonly List<Patlayan> calisan = new List<Patlayan>();

    void Start()
    {
        kok = new GameObject("Bolum7Havuz").transform; kok.SetParent(transform, false);
        // Düşman mermisi: avcının prefab'ı
        foreach (var u in FindObjectsByType<Bolum5DusmanUcak>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (u.mermiPrefab != null) { dusmanPrefab = u.mermiPrefab; break; }
        if (dusmanPrefab == null && gorev != null && gorev.ucakPrefab != null) dusmanPrefab = gorev.ucakPrefab.mermiPrefab;
        if (dusmanPrefab != null) for (int i = 0; i < dusmanOnden; i++) dusman.Push(YeniDusman());
        // Oyuncu mermisi: silahın prefab'ı; silah artık havuzdan alır
        var silah = gorev != null && gorev.cephane != null ? gorev.cephane.silah : null;
        if (silah != null && silah.prefab != null)
        {
            oyuncuPrefab = silah.prefab;
            for (int i = 0; i < oyuncuOnden; i++) oyuncu.Push(YeniOyuncu());
            silah.MermiAl = OyuncuMermisi;
        }
        for (int i = 0; i < patlamaOnden; i++) patlama.Push(YeniPatlama());
    }

    void OnDestroy() { var silah = gorev != null && gorev.cephane != null ? gorev.cephane.silah : null; if (silah != null && silah.MermiAl == OyuncuMermisi) silah.MermiAl = null; }

    // ---------- Düşman mermisi
    Mermi YeniDusman()
    {
        var m = Instantiate(dusmanPrefab, kok); m.gameObject.SetActive(false); m.Geri = GeriVer; DusmanYaratilan++; return m;
    }
    public Mermi DusmanMermisi(Mermi prefab, Vector3 p, Quaternion r)
    {
        if (dusmanPrefab == null) dusmanPrefab = prefab;
        var m = dusman.Count > 0 ? dusman.Pop() : YeniDusman();
        DusmanAlinan++;
        m.transform.SetPositionAndRotation(p, r); m.gameObject.SetActive(true); return m;
    }
    void GeriVer(Mermi m) { if (m == null) return; m.gameObject.SetActive(false); dusman.Push(m); }

    // ---------- Oyuncu mermisi
    Rota5OyuncuMermisi YeniOyuncu()
    {
        var m = Instantiate(oyuncuPrefab, kok); m.gameObject.SetActive(false); m.Geri = GeriVer; OyuncuYaratilan++; return m;
    }
    public Rota5OyuncuMermisi OyuncuMermisi(Vector3 p, Quaternion r)
    {
        var m = oyuncu.Count > 0 ? oyuncu.Pop() : YeniOyuncu();
        OyuncuAlinan++;
        m.Hazirla(); m.transform.SetPositionAndRotation(p, r); m.gameObject.SetActive(true); return m;
    }
    void GeriVer(Rota5OyuncuMermisi m) { if (m == null) return; m.gameObject.SetActive(false); oyuncu.Push(m); }

    // ---------- Patlama
    Patlayan YeniPatlama()
    {
        var p = new Patlayan { go = new GameObject("Patlama") }; p.go.transform.SetParent(kok, false);
        if (patlamaMat == null) { patlamaMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); patlamaMat.SetColor("_BaseColor", Color.white); }
        p.ates = Parcacik(p.go.transform, "Ates", new Color(2.4f, 1.3f, .4f), .5f, 8, 40, 16, 30, -.2f);
        p.duman = Parcacik(p.go.transform, "Duman", new Color(.12f, .11f, .1f, .8f), 2.6f, 4, 10, 20, 24, -.05f);
        p.ses = p.go.AddComponent<AudioSource>(); p.ses.playOnAwake = false; p.ses.spatialBlend = 1; p.ses.minDistance = 40; p.ses.maxDistance = 1600; p.ses.dopplerLevel = 0;
        p.go.SetActive(false); PatlamaYaratilan++; return p;
    }

    ParticleSystem Parcacik(Transform parent, string ad, Color renk, float omur, float hizMin, float hizMax, float boy, int adet, float yercekimi)
    {
        var go = new GameObject(ad); go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.loop = false; m.playOnAwake = false; m.duration = .3f; m.startLifetime = new ParticleSystem.MinMaxCurve(omur * .6f, omur);
        m.startSpeed = new ParticleSystem.MinMaxCurve(hizMin, hizMax); m.startSize = new ParticleSystem.MinMaxCurve(boy * .5f, boy); m.startColor = renk; m.gravityModifier = yercekimi;
        m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = adet;
        var e = ps.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, adet) });
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 2;
        var col = ps.colorOverLifetime; col.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.gray, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); col.color = g;
        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = patlamaMat;
        return ps;
    }

    /// <summary>Patlama: havuzdan alınır, süresi bitince geri döner. İsabette büyük, ıskada küçük.</summary>
    public void Patlama(Vector3 nokta, bool isabet, AudioClip ses)
    {
        var p = patlama.Count > 0 ? patlama.Pop() : YeniPatlama();
        PatlamaAlinan++;
        p.go.transform.position = nokta; p.go.transform.localScale = Vector3.one * (isabet ? 1.4f : .8f); p.go.SetActive(true);
        p.ates.Clear(); p.duman.Clear(); p.ates.Play(); p.duman.Play();
        if (ses != null) { p.ses.clip = ses; p.ses.volume = .9f * Bolum6Ayarlar.Efekt; p.ses.Play(); }
        p.bitis = Time.time + Mathf.Max(3f, ses != null ? ses.length : 0);
        calisan.Add(p);
    }

    void Update()
    {
        for (int i = calisan.Count - 1; i >= 0; i--)
            if (Time.time >= calisan[i].bitis) { var p = calisan[i]; calisan.RemoveAt(i); p.go.SetActive(false); patlama.Push(p); }
    }

    public int BostaDusman => dusman.Count;
    public int BostaOyuncu => oyuncu.Count;
}
