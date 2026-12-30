using System.Collections.Generic;
using UnityEngine;

// Bölüm 6 · Kokpit (Hafta 12) ses katmanı. Bütün sesler kodla üretilir; dışarıdan dosya yok.
// Efekt: motor (perdesi gazla değişir), düşman avcısının motoru (uzamsal: yön, sönüm, Doppler), ateş, patlama, "arkanda avcı" uyarı tonu.
// Müzik: dört katmanlı, aynı tempoda döngü (dikey katmanlama): geçitte yalnız zemin; koyda bas ve davul; çatışmada nefesli.
// Gemi batınca kısa vurgu motifi. Uyarı ve patlamada müzik bir anlığına kısılır (ducking).
// Müzik ve efekt sesi ayarlardan ayrı ayrı gelir (Bolum6Ayarlar).
[DisallowMultipleComponent]
public sealed class Bolum6Ses : MonoBehaviour
{
    public Bolum5Gorev gorev;
    const int SR = 22050;
    const float Tempo = 100f, DonguSn = 8 * 60f / Tempo; // 2 ölçü

    public AudioSource Motor { get; private set; }
    public AudioSource UyariKaynagi { get; private set; }
    public AudioSource[] Katmanlar { get; private set; }
    public readonly string[] KatmanAdlari = { "Zemin", "Bas", "Davul", "Nefesli" };
    public float[] KatmanHedefi { get; } = new float[4];
    public int UyariSayisi { get; private set; }
    public int PatlamaSayisi { get; private set; }
    public int VurguSayisi { get; private set; }
    public int AtisSesi { get; private set; }
    public bool UyariCaliyor { get; private set; }
    public float Kisma { get; private set; } = 1;

    AudioSource vurgu, atis; AudioClip motorKlip, avciKlip, uyariKlip, patlamaKlip, vurguKlip, atisKlip;
    readonly Dictionary<AudioSource, float> taban = new Dictionary<AudioSource, float>();
    readonly HashSet<AudioSource> muzik = new HashSet<AudioSource>();
    readonly float[] katmanSes = new float[4];
    float uyariSayac; int sonAtis, sonDurdurulan;

    void Start()
    {
        if (gorev == null) gorev = GetComponent<Bolum5Gorev>();
        motorKlip = Klip("Motor", 1f, MotorDalga(62)); avciKlip = Klip("AvciMotoru", 1f, MotorDalga(88));
        uyariKlip = Klip("Uyari", .36f, t => (t < .16f ? Mathf.Sin(t * 880 * 6.2832f) : t > .2f ? Mathf.Sin(t * 660 * 6.2832f) : 0) * .55f);
        patlamaKlip = Patlama(); vurguKlip = Vurgu(); atisKlip = Atis();
        Motor = Kaynak("MotorSesi", motorKlip, true, .32f); Motor.Play();
        UyariKaynagi = Kaynak("UyariTonu", uyariKlip, false, .8f);
        atis = Kaynak("AtisSesi", atisKlip, false, .35f);
        vurgu = Kaynak("VurguMotifi", vurguKlip, false, .7f); vurgu.ignoreListenerPause = true; muzik.Add(vurgu);
        // Müzik katmanları: aynı uzunlukta, aynı anda başlar; hep birlikte döner, yalnız sesleri değişir.
        var klipler = MuzikKatmanlari();
        Katmanlar = new AudioSource[4];
        double bas = AudioSettings.dspTime + .2;
        for (int i = 0; i < 4; i++)
        {
            var k = Kaynak("Muzik_" + KatmanAdlari[i], klipler[i], true, 0); k.ignoreListenerPause = true; k.volume = 0;
            k.PlayScheduled(bas); Katmanlar[i] = k; muzik.Add(k);
        }
        var silah = gorev.cephane != null ? gorev.cephane.silah : null;
        if (silah != null) sonAtis = silah.AtisSayisi;
        sonDurdurulan = gorev.DurdurulanGemi;
        gorev.Patladi += Patladi;
    }

    void OnDestroy() { if (gorev != null) gorev.Patladi -= Patladi; }

    AudioSource Kaynak(string ad, AudioClip k, bool dongu, float ses)
    {
        var go = new GameObject(ad); go.transform.SetParent(transform, false);
        var a = go.AddComponent<AudioSource>(); a.clip = k; a.loop = dongu; a.playOnAwake = false; a.spatialBlend = 0; a.volume = ses;
        taban[a] = ses; return a;
    }

    void Patladi(Vector3 nokta, int susan)
    {
        PatlamaSayisi++;
        Kisma = Mathf.Min(Kisma, .45f);
        if (gorev.Havuz != null) { gorev.Havuz.Patlama(nokta, susan > 0, patlamaKlip); return; } // Bölüm 7: patlama havuzdan
        var go = new GameObject("PatlamaSesi"); go.transform.position = nokta;
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, gorev.gameObject.scene);
        var a = go.AddComponent<AudioSource>(); a.spatialBlend = 1; a.minDistance = 40; a.maxDistance = 1600; a.rolloffMode = AudioRolloffMode.Logarithmic; a.dopplerLevel = 0;
        a.clip = patlamaKlip; a.volume = .9f * Bolum6Ayarlar.Efekt; taban[a] = .9f; a.Play(); Destroy(go, patlamaKlip.length + .2f);
        Kisma = Mathf.Min(Kisma, .45f);
    }

    void Update()
    {
        if (gorev == null) return;
        float dt = Time.unscaledDeltaTime;
        // Motor: gaz açıldıkça perde yükselir
        var u = gorev.ucus;
        if (u != null) { Motor.pitch = Mathf.Lerp(.7f, 1.55f, u.Gaz) * (u.enabled ? 1 : .6f); }
        if (gorev.Bitti && Motor.isPlaying && !gorev.Kazandi) Motor.pitch = Mathf.MoveTowards(Motor.pitch, .3f, dt);
        // Düşman avcılarının motoru: 3B, yönlü, uzaklıkla söner, Doppler ile perdesi kayar
        foreach (var a in gorev.Ucaklar)
        {
            if (a == null) continue;
            var k = a.GetComponent<AudioSource>();
            if (k == null)
            {
                k = a.gameObject.AddComponent<AudioSource>(); k.clip = avciKlip; k.loop = true; k.spatialBlend = 1; k.dopplerLevel = 1.2f;
                k.minDistance = 35; k.maxDistance = 1200; k.rolloffMode = AudioRolloffMode.Logarithmic; k.pitch = 1.1f; taban[k] = .7f; k.Play();
            }
            if (a.Ayrildi && k.isPlaying) k.Stop();
        }
        // Ateş: oyuncunun makinelisi her atışta (silahın kendi sesi yoksa bu çalar)
        var silah = gorev.cephane != null ? gorev.cephane.silah : null;
        if (silah != null && silah.AtisSayisi != sonAtis)
        {
            AtisSesi += Mathf.Max(0, silah.AtisSayisi - sonAtis); sonAtis = silah.AtisSayisi;
            if (silah.ses == null || silah.ses.clip == null) atis.PlayOneShot(atisKlip);
        }
        // Uyarı: arkanda avcı varken aralıklı ton; çalınca müzik kısılır
        UyariCaliyor = gorev.ArkadakiAvci != null && !gorev.Bitti;
        uyariSayac -= dt;
        if (UyariCaliyor && uyariSayac <= 0) { UyariKaynagi.PlayOneShot(uyariKlip); UyariSayisi++; uyariSayac = .75f; }
        if (UyariCaliyor) Kisma = Mathf.Min(Kisma, .35f);
        Kisma = Mathf.MoveTowards(Kisma, 1, dt * .9f);
        // Vurgu motifi: her batan gemide
        if (gorev.DurdurulanGemi > sonDurdurulan) { sonDurdurulan = gorev.DurdurulanGemi; vurgu.PlayOneShot(vurguKlip); VurguSayisi++; }
        // Uyarlanabilir müzik: katmanlar gerilime göre açılır
        bool koyda = gorev.Durum != Bolum5Gorev.Asama.Gecit, catisma = false;
        foreach (var a in gorev.Ucaklar) if (a != null && a.Kovaliyor) catisma = true;
        foreach (var g in gorev.Gemiler) if (g != null && g.Hal == Bolum5Gemi.Durum.Indiriyor) catisma = true;
        KatmanHedefi[0] = gorev.Bitti ? .6f : 1; KatmanHedefi[1] = koyda && !gorev.Bitti ? 1 : 0; KatmanHedefi[2] = koyda && !gorev.Bitti ? 1 : 0; KatmanHedefi[3] = catisma && !gorev.Bitti ? 1 : 0;
        float m = Bolum6Ayarlar.Muzik, e = Bolum6Ayarlar.Efekt;
        for (int i = 0; i < 4; i++)
        {
            katmanSes[i] = Mathf.MoveTowards(katmanSes[i], KatmanHedefi[i], dt / 1.5f);
            Katmanlar[i].volume = katmanSes[i] * .5f * m * Kisma;
        }
        vurgu.volume = .7f * m;
        // Efekt sesi: sahnedeki bütün müzik dışı kaynaklar (makineli, isabet, patlama, motorlar) ayardaki oranla
        foreach (var a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (muzik.Contains(a)) continue;
            if (!taban.TryGetValue(a, out float t)) { t = a.volume; taban[a] = t; }
            a.volume = t * e;
        }
    }

    public float KatmanSesi(int i) => Katmanlar != null && i < Katmanlar.Length ? Katmanlar[i].volume : 0;
    public float EfektCarpani(AudioSource a) => taban.TryGetValue(a, out float t) && t > 0 ? a.volume / t : 1;

    // ---------- Ses üretimi
    static AudioClip Klip(string ad, float sure, System.Func<float, float> f)
    {
        int n = Mathf.RoundToInt(SR * sure); var d = new float[n];
        for (int i = 0; i < n; i++) d[i] = f(i / (float)SR);
        var c = AudioClip.Create(ad, n, 1, SR, false); c.SetData(d, 0); return c;
    }

    static System.Func<float, float> MotorDalga(float hz)
    {
        // Pistonlu motor: temel ve üst harmonikler, silindir vuruşuyla genlik dalgası; 1 sn'de tam tur (dikişsiz döngü)
        return t => (Mathf.Sin(t * hz * 6.2832f) * .5f + Mathf.Sin(t * hz * 2 * 6.2832f) * .3f + Mathf.Sin(t * hz * 3 * 6.2832f) * .15f + Mathf.Sin(t * hz * 5 * 6.2832f) * .08f)
                    * (.75f + .25f * Mathf.Sin(t * hz / 2 * 6.2832f)) * .6f;
    }

    static AudioClip Patlama()
    {
        var r = new System.Random(1906); float lp = 0;
        return Klip("Patlama", 1.5f, t => { float g = (float)(r.NextDouble() * 2 - 1); lp += (g - lp) * Mathf.Lerp(.25f, .03f, t / 1.5f); return (lp * 1.8f + Mathf.Sin(t * 48 * 6.2832f) * .5f * Mathf.Exp(-t * 4)) * Mathf.Exp(-t * 2.6f) * Mathf.Min(1, t * 200); });
    }

    static AudioClip Atis()
    {
        var r = new System.Random(77);
        return Klip("Atis", .09f, t => ((float)(r.NextDouble() * 2 - 1) * .7f + Mathf.Sin(t * 160 * 6.2832f) * .3f) * Mathf.Exp(-t * 55));
    }

    static float Nota(int yarim) => 440f * Mathf.Pow(2, yarim / 12f); // 0 = La4

    static AudioClip Vurgu()
    {
        int[] n = { 0, 3, 7, 12 }; // La minör arpej
        return Klip("Vurgu", 1.3f, t => { float s = 0; for (int i = 0; i < 4; i++) { float b = t - i * .12f; if (b > 0) s += Mathf.Sin(b * Nota(n[i]) * 6.2832f) * Mathf.Exp(-b * 3.2f) * .3f; } return s; });
    }

    static AudioClip[] MuzikKatmanlari()
    {
        float vurus = 60f / Tempo;
        int[][] akor = { new[] { -12, -9, -5 }, new[] { -16, -12, -9 } }; // Lam, Fa
        int[] bas = { -24, -28 };
        int[] ezgi = { 7, 5, 3, 2, 3, 0, 2, -2, 0, 3, 7, 5, 3, 2, 0, 0 }; // yarım vuruşluk notalar
        var r = new System.Random(12);
        var zemin = Klip("MuzikZemin", DonguSn, t =>
        {
            int olcu = (int)(t / (4 * vurus)) % 2; float o = t % (4 * vurus);
            float env = Mathf.Min(1, o * 2) * Mathf.Min(1, (4 * vurus - o) * 3);
            float s = 0; foreach (var a in akor[olcu]) s += Mathf.Sin(t * Nota(a) * 6.2832f) + .3f * Mathf.Sin(t * Nota(a) * 2 * 6.2832f);
            return s * .12f * env;
        });
        var basK = Klip("MuzikBas", DonguSn, t =>
        {
            int olcu = (int)(t / (4 * vurus)) % 2; float b = t % vurus;
            float f = Nota(bas[olcu]); float saw = 2 * ((t * f) % 1) - 1;
            return (saw * .4f + Mathf.Sin(t * f * 6.2832f) * .6f) * Mathf.Exp(-b * 3) * .35f;
        });
        var davul = Klip("MuzikDavul", DonguSn, t =>
        {
            int v = (int)(t / vurus); float b = t % vurus, y = t % (vurus / 2);
            float s = 0;
            if (v % 2 == 0) s += Mathf.Sin(6.2832f * (50 * b + 70 * (1 - Mathf.Exp(-b * 25)) / 25)) * Mathf.Exp(-b * 9) * .8f; // tok vuruş
            else s += (float)(r.NextDouble() * 2 - 1) * Mathf.Exp(-b * 18) * .35f;                                            // trampet
            s += (float)(r.NextDouble() * 2 - 1) * Mathf.Exp(-y * 60) * .12f;                                                  // zil
            return s * .6f;
        });
        var nefesli = Klip("MuzikNefesli", DonguSn, t =>
        {
            int i = (int)(t / (vurus / 2)) % ezgi.Length; float b = t % (vurus / 2);
            float f = Nota(ezgi[i]); float kare = Mathf.Sin(t * f * 6.2832f) + .33f * Mathf.Sin(t * f * 3 * 6.2832f) + .2f * Mathf.Sin(t * f * 5 * 6.2832f);
            return kare * Mathf.Min(1, b * 40) * Mathf.Exp(-b * 2.5f) * .18f;
        });
        return new[] { zemin, basK, davul, nefesli };
    }
}
