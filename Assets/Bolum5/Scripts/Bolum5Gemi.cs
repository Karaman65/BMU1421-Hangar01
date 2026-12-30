using UnityEngine;

// Çıkarma gemisi: denizden kendi şeridinde kıyıya gelir, rampayı indirir ve aralıklarla 3 tank çıkarır,
// sonra boş döner. Vurulan gemi (bomba ya da makineli) durur: tüter, yavaşça batar, kalan tanklarını indiremez.
// Gemide insan yok; rampadan yalnız araç iner.
// Durum makinesi (ekranda gemi üstünde yazar): Açıkta → Yanaş → İndir → Çekil; vurulunca her durumdan Battı.
[DisallowMultipleComponent]
public sealed class Bolum5Gemi : Bolum5Hedef
{
    public enum Durum { Yaklasiyor, Indiriyor, Donuyor, Durduruldu, Acikta }

    public Bolum5Gorev gorev;
    [Tooltip("Gövde: renk ve çarpışma kökü.")] public GameObject model;
    public Transform rampa;
    [Tooltip("Güvertedeki tanklar (görsel). Her inen tankta biri kaybolur.")] public GameObject[] yukler;
    public ParticleSystem duman;
    public Rota5TopHasari makineliHasari;
    public Bolum5KaraTank tankPrefab;
    [Min(1)] public float hiz = 12f;
    [Min(.5f)] public float indirmeAraligi = 4f;
    [Min(.1f)] public float rampaSuresi = 1.5f;
    [Min(1)] public int tankSayisi = 3;
    [Tooltip("Boşalan gemi kıyıdan bu kadar uzaklaşınca koydan çıkmış sayılır ve silinir (m).")] public float cekilMesafesi = 650f;

    public Durum Hal { get; private set; }
    public int Serit { get; private set; }
    public int Sira { get; private set; }
    public int Indirilen { get; private set; }
    public Vector3 Varis { get; private set; }
    public float DurmaZamani { get; private set; } = -1;
    public float AciktaKalan { get; private set; }
    /// <summary>Gemi bu ana kadar hangi durumlardan geçti (ekran ve test için).</summary>
    public readonly System.Collections.Generic.List<string> Gecmis = new System.Collections.Generic.List<string>();
    public string DurumAdi => DurumMetni(Hal);
    public static string DurumMetni(Durum d) => d == Durum.Acikta ? "AÇIKTA" : d == Durum.Yaklasiyor ? "YANAŞ" : d == Durum.Indiriyor ? "İNDİR" : d == Durum.Donuyor ? "ÇEKİL" : "BATTI";
    void Gec(Durum d) { Hal = d; Gecmis.Add(DurumMetni(d)); }

    Vector3 cikis, yon; float sayac, batma; bool rampaAcik;

    public override bool Canli => Hal == Durum.Yaklasiyor || Hal == Durum.Indiriyor || Hal == Durum.Acikta;
    public override bool Havada => false;
    public override string Ad => "GEMİ";
    public override Vector3 NisanNoktasi => transform.position + Vector3.up * 3f;

    public void Baslat(Bolum5Gorev g, int serit, int sira, Vector3 baslangic, Vector3 varis, float aciktaBekleme = 0)
    {
        gorev = g; Serit = serit; Sira = sira; cikis = baslangic; Varis = varis;
        yon = Vector3.ProjectOnPlane(varis - baslangic, Vector3.up).normalized;
        transform.SetPositionAndRotation(baslangic, Quaternion.LookRotation(yon, Vector3.up));
        Gecmis.Clear(); AciktaKalan = aciktaBekleme; Gec(aciktaBekleme > 0 ? Durum.Acikta : Durum.Yaklasiyor); Indirilen = 0; sayac = 0;
        if (duman != null) duman.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        name = $"Gemi_{sira:00}_Serit{serit + 1}";
    }

    public float KiyiyaKalan => Hal == Durum.Yaklasiyor || Hal == Durum.Acikta ? Vector3.Distance(Vector3.ProjectOnPlane(transform.position - Varis, Vector3.up), Vector3.zero) : 0;

    void Update()
    {
        if (gorev == null || gorev.Bitti) return;
        float dt = Time.deltaTime;
        if (Hal != Durum.Durduruldu && makineliHasari != null && makineliHasari.Imha) Durdur();
        switch (Hal)
        {
            case Durum.Acikta:
                // Açıkta bekler; sırası gelince kıyıya yönelir.
                AciktaKalan -= dt;
                if (AciktaKalan <= 0) Gec(Durum.Yaklasiyor);
                break;
            case Durum.Yaklasiyor:
            {
                Vector3 p = transform.position, h = Varis; h.y = p.y;
                Vector3 adim = Vector3.MoveTowards(p, h, hiz * dt);
                transform.position = adim;
                if ((adim - h).sqrMagnitude < .05f) { Gec(Durum.Indiriyor); sayac = 0; gorev.GemiYanasti(this); }
                break;
            }
            case Durum.Indiriyor:
                sayac += dt;
                Rampa(Mathf.Clamp01(sayac / rampaSuresi));
                if (sayac >= rampaSuresi + indirmeAraligi * .5f + Indirilen * indirmeAraligi && Indirilen < tankSayisi) TankIndir();
                if (Indirilen >= tankSayisi && sayac >= rampaSuresi + indirmeAraligi * (tankSayisi - .5f) + 1.5f)
                {
                    Gec(Durum.Donuyor); sayac = 0; gorev.GemiBosaldi(this);
                }
                break;
            case Durum.Donuyor:
                sayac += dt;
                Rampa(1 - Mathf.Clamp01(sayac / rampaSuresi));
                if (sayac > rampaSuresi)
                {
                    // Geri geri açığa çıkar; koydan çıkınca silinir.
                    Vector3 acik = Varis - yon * (cekilMesafesi + 50); acik.y = transform.position.y;
                    transform.position = Vector3.MoveTowards(transform.position, acik, hiz * .8f * dt);
                    if (Vector3.Distance(transform.position, Varis) > cekilMesafesi) { gorev.GemiKoydanCikti(this); Destroy(gameObject); }
                }
                break;
            case Durum.Durduruldu:
                // Batar: su altına iner ve yana yatar; sonra sahneden kalkar.
                batma += dt;
                transform.position += Vector3.down * .32f * dt;
                transform.rotation = Quaternion.LookRotation(yon, Vector3.up) * Quaternion.Euler(Mathf.Min(6, batma * .4f), 0, Mathf.Min(14, batma));
                if (batma > 32) Destroy(gameObject);
                break;
        }
        // Hafif dalga sallantısı (yalnız yüzerken)
        if (Hal != Durum.Durduruldu && model != null)
            model.transform.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * .9f + Sira) * 1.2f, 0, Mathf.Sin(Time.time * .7f + Sira * 2) * 1.6f);
    }

    void Rampa(float acik)
    {
        rampaAcik = acik > .95f;
        if (rampa != null) rampa.localRotation = Quaternion.Euler(Mathf.Lerp(0, 100, acik), 0, 0);
    }

    void TankIndir()
    {
        if (!rampaAcik) return;
        Indirilen++;
        if (yukler != null && Indirilen - 1 < yukler.Length && yukler[Indirilen - 1] != null) yukler[Indirilen - 1].SetActive(false);
        if (tankPrefab != null)
        {
            Vector3 ucu = rampa != null ? rampa.TransformPoint(new Vector3(0, 6.5f, 0)) : transform.position + yon * 20;
            float yan = (Indirilen - 2) * 7f;
            var t = Instantiate(tankPrefab, ucu + Vector3.Cross(Vector3.up, yon) * yan, Quaternion.LookRotation(yon), gorev.KaraKoku);
            t.name = $"KaraTank_{Sira:00}_{Indirilen}";
            t.Baslat(yon, 42 + Indirilen * 9);
            // Tank toplanma noktasına yolunu A* ile kendi bulur.
            if (gorev.yol != null) t.YolaCik(gorev.yol, gorev.yol.ToplanmaYeri(gorev.KarayaCikan));
        }
        gorev.TankIndi(this);
    }

    /// <summary>Vurulan gemi durur: kalan tankları gemide kalır.</summary>
    public void Durdur()
    {
        if (Hal == Durum.Durduruldu || Hal == Durum.Donuyor) return;
        Gec(Durum.Durduruldu); DurmaZamani = Time.time; batma = 0;
        if (duman != null) duman.Play(true);
        if (model != null)
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer) continue;
                var b = new MaterialPropertyBlock(); r.GetPropertyBlock(b); b.SetColor("_BaseColor", new Color(.1f, .09f, .08f)); r.SetPropertyBlock(b);
            }
        if (gorev != null) gorev.GemiDurdu(this);
    }

    public override void BombaIsabeti() => Durdur();
}
