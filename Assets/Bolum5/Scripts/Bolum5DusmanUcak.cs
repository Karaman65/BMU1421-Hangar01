using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Filoyu koruyan düşman avcısı (Hafta 11 · Düşman Hattı): algıla → düşün → yap.
// Algıla: burnunun önündeki görüş konisi (açı + menzil), dağın kestiği görüş hattı (ışın), ateş sesi (işitme yarıçapı).
// Düşün: beş durumlu makine —
//   Devriye → (gördü) Tespit → (1 sn gördü) Takip → (menzilde, hizada) Ateş
//   Ateş → (hizadan çıktı / gözden kaybetti) Takip → (iz kayboldu) Devriye
//   Tespit → (kaybetti) Devriye; çatışmadaki her durumdan (can az) → Geri çekil (gemilerin üstüne).
//   Devriyede ateş sesi duyarsa Tespit: sesin geldiği yöne döner.
// Yap: dön, kovala, ateş et. Ateşten önce burnunu oyuncuya çevirip kısa süre hizada tutar (niyetini belli eder).
// Can sıfırlanınca dumanla geri çekilir, düşmez; bir süre sonra görüşten kaybolur.
[DisallowMultipleComponent]
public sealed class Bolum5DusmanUcak : Bolum5Hedef
{
    public enum Hal { Devriye, Tespit, Takip, Ates, GeriCekil }

    public Bolum5Gorev gorev;
    public GameObject model;
    public Transform namlu;
    public ParticleSystem duman;
    public Rota5TopHasari makineliHasari;
    public Mermi mermiPrefab;
    [Header("Uçuş")]
    public float hiz = 34, donusHizi = 55, yorungeYaricapi = 260, yorungeYuksekligi = 140;
    [Header("Algı")]
    [Tooltip("Görüş konisinin menzili (m).")] public float gorusMenzili = 900;
    [Tooltip("Burundan iki yana görüş açısı (derece).")] public float gorusAcisi = 50;
    [Tooltip("Oyuncu ateş edince bu uzaklıktaki avcı sesi duyar (m).")] public float isitmeYaricapi = 800;
    [Tooltip("Tespitten takibe geçmek için görmesi gereken süre (sn).")] public float dogrulamaSuresi = 1f;
    [Tooltip("Takipte görmediği bu süreyi geçince izi kaybeder (sn).")] public float izKayipSuresi = 3f;
    [Tooltip("Tespitte bu süre görmezse devriyeye döner (sn).")] public float tespitKayipSuresi = 4f;
    [Header("Ateş")]
    public float menzil = 420, atisAraligi = .3f, sacilma = 1.4f;
    [Min(0)] public int hasar = 2;
    [Tooltip("Ateş durumuna geçmek için burun ile oyuncu arası en çok açı.")] public float atisHizasi = 20;
    [Tooltip("Bu açıyı aşarsa hizadan çıkar, takibe döner.")] public float hizadanCikis = 32;
    [Tooltip("Niyetini belli etme: ilk atıştan önce hizada kalma süresi (sn).")] public float nisanPayi = .6f;
    [Tooltip("Canı bu oranın altına inince geri çekilir.")] [Range(0, 1)] public float geriCekilCan = .4f;

    public Hal Durum { get; private set; } = Hal.Devriye;
    public bool Susturuldu { get; private set; }
    public bool Ayrildi { get; private set; }
    public bool Goruyor { get; private set; }
    public bool Kovaliyor => !Susturuldu && (Durum == Hal.Takip || Durum == Hal.Ates);
    public Vector3 SonBilinen { get; private set; }
    public float SonSesZamani { get; private set; } = -1;
    public int AtisSayisi { get; private set; }
    public readonly List<string> Gecmis = new List<string>();
    public string DurumAdi => Susturuldu ? "VURULDU" : DurumMetni(Durum);
    public static string DurumMetni(Hal h) => h == Hal.Devriye ? "DEVRİYE" : h == Hal.Tespit ? "TESPİT" : h == Hal.Takip ? "TAKİP" : h == Hal.Ates ? "ATEŞ" : "GERİ ÇEKİL";
    float yorungeAci, cekilme, gorduSure, gormediSure, hizaSure; double sonrakiAtis; int araziMaskesi;

    public override bool Canli => !Susturuldu && !Ayrildi && isActiveAndEnabled && (model == null || model.activeInHierarchy);
    public override bool Havada => true;
    public override string Ad => "UÇAK";
    public float CanOrani => makineliHasari == null ? 1 : makineliHasari.Can / (float)Mathf.Max(1, makineliHasari.enCokCan);

    public void Baslat(Bolum5Gorev g, Vector3 konum)
    {
        gorev = g; transform.position = konum;
        Vector3 f = Vector3.ProjectOnPlane(g.FiloMerkezi - konum, Vector3.up); if (f.sqrMagnitude < 1) f = Vector3.forward;
        transform.rotation = Quaternion.LookRotation(f.normalized, Vector3.up);
        yorungeAci = Random.value * 360; sonrakiAtis = Time.timeAsDouble + 2 + Random.value;
        if (duman != null) duman.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        Gecmis.Clear(); Gecmis.Add(DurumMetni(Hal.Devriye)); Durum = Hal.Devriye;
    }

    void Awake() { araziMaskesi = 1 << LayerMask.NameToLayer("Arazi"); }

    void Gec(Hal h)
    {
        if (Durum == h) return;
        Durum = h; Gecmis.Add(DurumMetni(h)); gorduSure = gormediSure = hizaSure = 0;
        if (h == Hal.Ates) sonrakiAtis = Time.timeAsDouble + nisanPayi; // ateşten önce kısa nişan: oyuncuya kaçma payı
    }

    void Update()
    {
        if (gorev == null || gorev.Bitti || Ayrildi) return;
        if (!Susturuldu && makineliHasari != null && makineliHasari.Imha) Sustur();
        float dt = Time.deltaTime;
        if (!Susturuldu) Dusun(dt);
        Uc(dt);
        if (!Susturuldu && Durum == Hal.Ates) Ates();
    }

    // ---------- Algıla
    /// <summary>Görüş konisi + görüş hattı: oyuncu burnun önünde, menzilde ve arada dağ yoksa görülür.</summary>
    public bool Gorur(Vector3 p, out string neden)
    {
        Vector3 d = p - transform.position; float m = d.magnitude;
        if (m > gorusMenzili) { neden = "MENZİL DIŞI"; return false; }
        if (Vector3.Angle(transform.forward, d) > gorusAcisi) { neden = "KONİ DIŞI"; return false; }
        if (Physics.Linecast(transform.position, p, araziMaskesi, QueryTriggerInteraction.Ignore)) { neden = "DAĞ ARKASINDA"; return false; }
        neden = ""; return true;
    }

    /// <summary>Oyuncu ateş etti: yakındaki avcı sesin geldiği yöne döner.</summary>
    public void SesDuydu(Vector3 kaynak)
    {
        if (Susturuldu || Ayrildi || Durum == Hal.GeriCekil) return;
        if (Vector3.Distance(kaynak, transform.position) > isitmeYaricapi) return;
        SonSesZamani = Time.time;
        if (Durum == Hal.Devriye || Durum == Hal.Tespit) { SonBilinen = kaynak; if (Durum == Hal.Devriye) Gec(Hal.Tespit); }
    }

    // ---------- Düşün
    void Dusun(float dt)
    {
        Vector3 oyuncu = gorev.ucak.fizikKoku.position;
        bool canli = gorev.ucak.saglik.Can > 0;
        Goruyor = canli && Gorur(oyuncu, out _);
        if (Goruyor) SonBilinen = oyuncu;
        bool catisma = Durum == Hal.Tespit || Durum == Hal.Takip || Durum == Hal.Ates;
        if (catisma && CanOrani <= geriCekilCan) { Gec(Hal.GeriCekil); return; }
        float aci = Vector3.Angle(transform.forward, oyuncu - transform.position), mesafe = Vector3.Distance(oyuncu, transform.position);
        switch (Durum)
        {
            case Hal.Devriye:
                if (Goruyor) Gec(Hal.Tespit);
                break;
            case Hal.Tespit:
                if (Goruyor) { gorduSure += dt; gormediSure = 0; if (gorduSure >= dogrulamaSuresi) Gec(Hal.Takip); }
                else { gorduSure = 0; gormediSure += dt; if (gormediSure > tespitKayipSuresi) Gec(Hal.Devriye); }
                break;
            case Hal.Takip:
                if (Goruyor) { gormediSure = 0; if (mesafe <= menzil && aci <= atisHizasi) Gec(Hal.Ates); }
                else { gormediSure += dt; if (gormediSure > izKayipSuresi) Gec(Hal.Devriye); }
                break;
            case Hal.Ates:
                if (!Goruyor) Gec(Hal.Takip);                                     // gözden kaybetti
                else if (aci > hizadanCikis || mesafe > menzil * 1.15f) Gec(Hal.Takip); // hizadan çıktı
                else hizaSure += dt;
                break;
        }
    }

    public void Sustur()
    {
        if (Susturuldu) return;
        Susturuldu = true; cekilme = 0; Gecmis.Add("VURULDU");
        if (duman != null) duman.Play(true);
        if (gorev != null) gorev.UcakSustu(this);
    }

    public override void BombaIsabeti() => Sustur();

    float ZemindenYukseklik(Vector3 p)
    {
        var t = Terrain.activeTerrain; float y = t != null ? t.SampleHeight(p) + t.transform.position.y : 0;
        return p.y - Mathf.Max(y, gorev != null ? gorev.denizSeviyesi : 0);
    }

    // ---------- Yap
    void Uc(float dt)
    {
        Vector3 hedef; float hizCarpani = 1;
        Vector3 oyuncu = gorev.ucak.fizikKoku.position;
        if (Susturuldu)
        {
            // Can bitti: filodan açığa, yükselerek; 20 sn sonra görüşten kaybol.
            cekilme += dt; hizCarpani = .8f;
            Vector3 uzak = transform.position - oyuncu; uzak.y = 0; if (uzak.sqrMagnitude < 1) uzak = transform.forward;
            hedef = transform.position + uzak.normalized * 400 + Vector3.up * 160;
            if (cekilme > 20) { Ayrildi = true; if (model != null) model.SetActive(false); if (duman != null) duman.Stop(true, ParticleSystemStopBehavior.StopEmitting); gorev.UcakAyrildi(this); return; }
        }
        else switch (Durum)
        {
            case Hal.Tespit: hedef = SonBilinen; break;                                       // dön, bak
            case Hal.Takip: hedef = Goruyor ? oyuncu + gorev.OyuncuHizi * 1.2f : SonBilinen; break;
            case Hal.Ates: hedef = oyuncu + gorev.OyuncuHizi * (Vector3.Distance(oyuncu, transform.position) / Mermi.Hiz); break;
            case Hal.GeriCekil:
                // Çatışmayı bırak: gemilerin üstünde, yüksekte dar tur.
                yorungeAci += hiz / 150f * Mathf.Rad2Deg * dt;
                hedef = gorev.FiloMerkezi + Quaternion.Euler(0, yorungeAci, 0) * Vector3.forward * 150 + Vector3.up * (yorungeYuksekligi + 90); break;
            default:
                yorungeAci += hiz / Mathf.Max(50, yorungeYaricapi) * Mathf.Rad2Deg * dt;
                hedef = gorev.FiloMerkezi + Quaternion.Euler(0, yorungeAci, 0) * Vector3.forward * yorungeYaricapi + Vector3.up * yorungeYuksekligi; break;
        }
        Vector3 istenen = hedef - transform.position;
        if (ZemindenYukseklik(transform.position) < 60) istenen.y = Mathf.Max(istenen.y, istenen.magnitude * .6f);
        if (istenen.sqrMagnitude < 1) istenen = transform.forward;
        float onceYaw = transform.eulerAngles.y;
        Quaternion yeni = Quaternion.RotateTowards(Quaternion.LookRotation(transform.forward, Vector3.up), Quaternion.LookRotation(istenen.normalized, Vector3.up), donusHizi * dt);
        float yawHizi = Mathf.DeltaAngle(onceYaw, yeni.eulerAngles.y) / Mathf.Max(.0001f, dt);
        transform.rotation = yeni * Quaternion.Euler(0, 0, Mathf.Clamp(-yawHizi * .9f, -50, 50));
        transform.position += transform.forward * hiz * hizCarpani * dt;
    }

    void Ates()
    {
        if (mermiPrefab == null || hizaSure < nisanPayi) return;
        var oyuncu = gorev.ucak; if (oyuncu.saglik == null || oyuncu.saglik.Can <= 0) return;
        Vector3 cikis = namlu != null ? namlu.position : transform.position + transform.forward * 5;
        Vector3 hedefNokta = oyuncu.fizikKoku.position;
        float mesafe = Vector3.Distance(cikis, hedefNokta);
        if (mesafe > menzil * 1.15f) return;
        Vector3 yon = (hedefNokta + gorev.OyuncuHizi * (mesafe / Mermi.Hiz) - cikis).normalized;
        if (Vector3.Angle(transform.forward, yon) > hizadanCikis) return;
        if (Time.timeAsDouble < sonrakiAtis) return;
        sonrakiAtis = Time.timeAsDouble + atisAraligi * Random.Range(.85f, 1.15f);
        if (sacilma > 0) yon = Quaternion.Euler(Random.Range(-sacilma, sacilma), Random.Range(-sacilma, sacilma), 0) * yon;
        // Bölüm 7: mermi havuzdan alınır (her atışta yeniden yaratılmaz)
        Mermi m;
        if (gorev.Havuz != null) m = gorev.Havuz.DusmanMermisi(mermiPrefab, cikis, Quaternion.LookRotation(yon));
        else { m = Instantiate(mermiPrefab, cikis, Quaternion.LookRotation(yon)); SceneManager.MoveGameObjectToScene(m.gameObject, gameObject.scene); }
        m.hasar = hasar; m.Baslat(transform, oyuncu.saglik, yon); AtisSayisi++;
        if (namlu != null) { var flas = namlu.GetComponentInChildren<ParticleSystem>(); if (flas != null) flas.Play(); }
    }
}
