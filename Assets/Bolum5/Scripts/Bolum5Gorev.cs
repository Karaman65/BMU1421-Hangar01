using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bölüm 5 · Kartal Geçidi görev akışı:
// geçidin son bölümünde, havada başla (koya yaklaşık 10 sn) → dar geçitten Kartal Koyu'na uç → çıkarma gemilerini durdur.
// Koyda her an 4 şeritte 4 gemi; toplam 12 gemi gelir. Yanaşan gemi 3 tank indirir. İlk 4 gemi bölüm başlarken açıkta hazırdır.
// Karaya 12 tank çıkarsa "KIYI DÜŞTÜ"; uçağın canı biterse ya da çakılırsa "VURULDUN" (bölüm baştan başlar).
// 12 geminin hepsi geldikten sonra kıyı düşmediyse "GÖREV TAMAM".
// Hafta 11 · Düşman Hattı: gemilerin geliş sırası, açıkta bekleme süreleri ve yanaşma yerleri bir tohum sayısından üretilir
// (ekranda yazar; aynı tohum aynı düzen, her yeni başlatmada yeni tohum). Oyuncu ateş edince yakındaki avcılar sesi duyar.
// Karaya çıkan tanklar toplanma noktasına yolu Bolum5Yol ağı üstünde A* ile bulur.
[DefaultExecutionOrder(-20), DisallowMultipleComponent]
public sealed class Bolum5Gorev : MonoBehaviour
{
    public enum Asama { Gecit, Savunma, Bitti }

    [Header("Oyuncu uçağı (Bölüm 3'teki uçak)")]
    public Rota4UcakKontrol ucus;
    public Rota5UcakReferansi ucak;
    public Rota4CrashDetector kaza;
    public BombaYuku yuk;
    public Bolum4Cephane cephane;
    public int ucakEnCokCan = 100;
    public float baslangicHizi = 34, baslangicGazi = .78f;

    [Header("Dünya")]
    [Tooltip("Geçidin koya açılan ağzı: ileri yönü koya bakar.")] public Transform koyGirisi;
    [Tooltip("Gemilerin yanaştığı kıyı noktaları; ileri yönü kıyıya bakar. Her biri bir şerit.")] public Transform[] inisNoktalari;
    public Transform filoKoku, karaKoku;
    public float denizSeviyesi = 0;
    [Min(100), Tooltip("İlk dalgadan sonraki gemiler kıyıdan bu kadar açıkta belirir (m).")] public float yaklasmaMesafesi = 1100;
    [Min(100), Tooltip("İlk dalga: her şeridin ilk gemisi bölüm başlarken kıyıdan bu kadar açıkta hazırdır (m).")] public float ilkDalgaMesafesi = 600;

    [Header("Çıkarma")]
    public Bolum5Gemi gemiPrefab;
    [Min(1)] public int toplamGemi = 12;
    [Min(1)] public int kayipSiniri = 12;
    [Tooltip("İlk dalgadaki gemilerin kıyıya yönelme arası (sn): sıra farkı açıkta bekleme süresine eklenir.")] public float ilkGemiAraligi = 9;
    [Tooltip("Durdurulan ya da boşalan geminin yerine yenisinin gelmesi (sn).")] public float yenilemeGecikmesi = 5;

    [Header("Düşman uçakları")]
    public Bolum5DusmanUcak ucakPrefab;
    [Min(0)] public int toplamUcak = 4;
    [Min(0)] public int ayniAndaUcak = 2;
    public float ucakYenilemeGecikmesi = 20;
    [Min(0)] public float yenidenBaslamaGecikmesi = 4f;

    [Header("Tohum ve yol (Hafta 11)")]
    [Tooltip("0: her başlatmada yeni tohum. Bir sayı yazılırsa hep o düzen kurulur.")] public int tohum;
    [Tooltip("Açıkta bekleme süresi aralığı (sn).")] public Vector2 aciktaBekleme = new Vector2(3, 14);
    [Tooltip("Yanaşma yerinin şerit ortasından en çok kayması (m).")] public float yanasmaKaymasi = 45;
    public Bolum5Yol yol;

    [Header("Bölüm 6 · Kokpit (Hafta 12)")]
    [Tooltip("Açıkken köşe HUD, ses ve müzik, ekran sarsıntısı, Esc menüsü ve dost/düşman şekilleri çalışır.")] public bool kokpit;
    [Tooltip("Arkadaki avcı bu mesafeden yakınsa uyarı verilir (m).")] public float arkaUyariMesafesi = 700;
    /// <summary>Bomba yere/hedefe vurdu: nokta, durdurulan hedef sayısı (ses ve sarsıntı dinler).</summary>
    public event Action<Vector3, int> Patladi;

    [Header("Bölüm 7 · Denge (Hafta 13)")]
    [Tooltip("Açıkken kara kutu (olay kaydı, onamla), nesne havuzu, performans ölçümü ve sürüm numaralı kayıt dosyası çalışır.")] public bool denge;
    [Tooltip("Denge verisi: itibar eşiği ve avcı saldırganlığı (veriye göre ayarlanır).")] public Bolum7Denge dengeVerisi;
    /// <summary>Kara kutu için oyun olayı: tür, konum, ayrıntı.</summary>
    public event Action<string, Vector3, string> Olay;
    public Bolum7Havuz Havuz { get; private set; }
    public int ItibarPuani { get; private set; }
    public int ToplamItibar { get; private set; }
    void OlayYaz(string tur, Vector3 p, string ayrinti = "") => Olay?.Invoke(tur, p, ayrinti);
    /// <summary>Test ve "aynı düzeni tekrar oyna" için: bir sonraki başlatmada bu tohum kullanılır (sonra sıfırlanır).</summary>
    public static int SonrakiTohum;

    public Asama Durum { get; private set; } = Asama.Gecit;
    public bool Bitti => Durum == Asama.Bitti;
    public bool Kazandi { get; private set; }
    public string Neden { get; private set; } = "";
    public float Sure { get; private set; }
    public int GelenGemi { get; private set; }
    public int DurdurulanGemi { get; private set; }
    public int BosalanGemi { get; private set; }
    public int KarayaCikan { get; private set; }
    public int GelenUcak { get; private set; }
    public int DusurulenUcak { get; private set; }
    public int CikanGemi { get; private set; }
    public int Tohum { get; private set; }
    /// <summary>Tohumdan üretilen düzen: i. geminin ilk şeridi (ilk dalga), açıkta bekleme süresi (ilk dalgada sıra farkıyla birlikte) ve yanaşma kayması.</summary>
    public int[] IlkSira { get; private set; }
    public float[] PlanBekleme { get; private set; }
    public float[] PlanKayma { get; private set; }
    public string Duzen { get; private set; } = "";
    public float YenidenBaslamaKalan { get; private set; }
    public bool GecitGecildi { get; private set; }
    public Transform KaraKoku => karaKoku != null ? karaKoku : transform;
    public Bolum5BombaKilidi Kilit { get; private set; }
    public event Action Degisti;
    public event Action<string> Bildirim;
    public void Duyur(string s) => Bildirim?.Invoke(s);

    readonly List<Bolum5Gemi> gemiler = new List<Bolum5Gemi>();
    readonly List<Bolum5DusmanUcak> ucaklar = new List<Bolum5DusmanUcak>();
    readonly List<Bolum5Hedef> hedefler = new List<Bolum5Hedef>();
    Bolum5Gemi[] seritteki; float[] seritZamani; float sonrakiUcak;

    public IReadOnlyList<Bolum5Gemi> Gemiler => gemiler;
    public IReadOnlyList<Bolum5DusmanUcak> Ucaklar => ucaklar;
    public int AktifGemi { get { int n = 0; foreach (var g in gemiler) if (g != null && g.Canli) n++; return n; } }

    /// <summary>Kilitlenebilir hedefler: yüzen gemiler ve uçan düşman uçakları.</summary>
    public List<Bolum5Hedef> Hedefler()
    {
        hedefler.Clear();
        foreach (var g in gemiler) if (g != null) hedefler.Add(g);
        foreach (var u in ucaklar) if (u != null) hedefler.Add(u);
        return hedefler;
    }

    public Vector3 FiloMerkezi
    {
        get
        {
            if (inisNoktalari == null || inisNoktalari.Length == 0) return transform.position;
            Vector3 t = Vector3.zero, f = Vector3.zero;
            foreach (var n in inisNoktalari) { t += n.position; f += n.forward; }
            t /= inisNoktalari.Length; f = Vector3.ProjectOnPlane(f, Vector3.up).normalized;
            return new Vector3(t.x, denizSeviyesi, t.z) - f * 380;
        }
    }

    void OnEnable()
    {
        if (ucak != null && ucak.saglik != null) ucak.saglik.Oldu += UcakDustu;
        if (kaza != null) kaza.Crashed += Cakildi;
    }
    void OnDisable()
    {
        if (ucak != null && ucak.saglik != null) ucak.saglik.Oldu -= UcakDustu;
        if (kaza != null) kaza.Crashed -= Cakildi;
    }

    void Start()
    {
        Time.timeScale = 1;
        Kilit = GetComponent<Bolum5BombaKilidi>(); if (Kilit == null) Kilit = gameObject.AddComponent<Bolum5BombaKilidi>();
        Kilit.gorev = this;
        if (kokpit)
        {
            if (GetComponent<Bolum6Ses>() == null) gameObject.AddComponent<Bolum6Ses>().gorev = this;
            var cam = Camera.main; if (cam != null && cam.GetComponent<Bolum6Sarsinti>() == null) cam.gameObject.AddComponent<Bolum6Sarsinti>().gorev = this;
        }
        if (denge)
        {
            // Bölüm 7: havuz, kara kutu, performans; avcı sayısı denge verisinden
            Havuz = GetComponent<Bolum7Havuz>(); if (Havuz == null) Havuz = gameObject.AddComponent<Bolum7Havuz>(); Havuz.gorev = this;
            if (GetComponent<Bolum7KaraKutu>() == null) gameObject.AddComponent<Bolum7KaraKutu>().gorev = this;
            if (GetComponent<Bolum7Performans>() == null) gameObject.AddComponent<Bolum7Performans>().gorev = this;
            if (dengeVerisi != null) { ayniAndaUcak = dengeVerisi.ayniAndaAvci; toplamUcak = dengeVerisi.toplamAvci; }
        }
        int n = inisNoktalari != null ? inisNoktalari.Length : 0;
        seritteki = new Bolum5Gemi[n]; seritZamani = new float[n];
        TohumKur(n);
        // İlk dalga: her şeridin ilk gemisi, tohumdaki sırayla, bölüm başlarken açıkta hazır
        for (int k = 0; k < n && GelenGemi < toplamGemi; k++) GemiGetir(IlkSira[k]);
        if (cephane != null && cephane.silah != null) sonAtis = cephane.silah.AtisSayisi;
        if (ucus != null) ucus.HavadaBaslat(baslangicGazi, ucus.transform.forward * baslangicHizi);
        var kam = FindFirstObjectByType<UcakTakipKamerasi>();
        if (kam != null && ucak != null)
        {
            Vector3 f = Vector3.ProjectOnPlane(ucak.fizikKoku.forward, Vector3.up).normalized;
            kam.transform.position = ucak.fizikKoku.position - f * 13 + Vector3.up * 4.5f;
            kam.transform.rotation = Quaternion.LookRotation(ucak.fizikKoku.position - kam.transform.position);
        }
        for (int i = 0; i < Mathf.Min(ayniAndaUcak, toplamUcak); i++) UcakGetir(i);
        sonrakiUcak = float.MaxValue;
        Bildirim?.Invoke("GEÇİTTEN GEÇ — KARTAL KOYU'NA UÇ");
        if (ucak != null) OlayYaz("kalkis", ucak.fizikKoku.position, $"tohum={Tohum}");
    }

    /// <summary>Tohumdan düzeni üretir: aynı tohum her zaman aynı sırayı, beklemeyi ve yanaşma yerini verir.</summary>
    void TohumKur(int seritSayisi)
    {
        Tohum = SonrakiTohum != 0 ? SonrakiTohum : tohum != 0 ? tohum : new System.Random(Guid.NewGuid().GetHashCode()).Next(10000, 99999);
        SonrakiTohum = 0;
        var r = new System.Random(Tohum);
        IlkSira = new int[seritSayisi]; for (int i = 0; i < seritSayisi; i++) IlkSira[i] = i;
        for (int i = seritSayisi - 1; i > 0; i--) { int j = r.Next(i + 1); (IlkSira[i], IlkSira[j]) = (IlkSira[j], IlkSira[i]); }
        PlanBekleme = new float[toplamGemi]; PlanKayma = new float[toplamGemi];
        var sb = new System.Text.StringBuilder($"tohum {Tohum} · ilk sıra {string.Join("-", IlkSira.Select(x => x + 1))}");
        for (int i = 0; i < toplamGemi; i++)
        {
            PlanBekleme[i] = Mathf.Round(Mathf.Lerp(aciktaBekleme.x, aciktaBekleme.y, (float)r.NextDouble()) * 10) / 10;
            if (i < seritSayisi) PlanBekleme[i] += i * ilkGemiAraligi; // ilk dalga birlikte hazır: sıra farkı beklemede
            PlanKayma[i] = Mathf.Round(((float)r.NextDouble() * 2 - 1) * yanasmaKaymasi);
            sb.Append($" | {i + 1}: bekle {PlanBekleme[i]:0.0} kay {PlanKayma[i]:0}");
        }
        Duzen = sb.ToString();
    }

    int sonAtis;
    void SesKontrol()
    {
        if (cephane == null || cephane.silah == null) return;
        int a = cephane.silah.AtisSayisi;
        if (a == sonAtis) return;
        sonAtis = a;
        Vector3 p = ucak.fizikKoku.position;
        foreach (var u in ucaklar) if (u != null) u.SesDuydu(p);
    }

    public Vector3 OyuncuHizi { get; private set; }
    Vector3 oncekiKonum; bool konumVar;
    void FixedUpdate()
    {
        if (ucak == null || ucak.fizikKoku == null) return;
        Vector3 p = ucak.fizikKoku.position;
        if (konumVar) OyuncuHizi = Vector3.Lerp(OyuncuHizi, (p - oncekiKonum) / Time.fixedDeltaTime, .5f);
        oncekiKonum = p; konumVar = true;
    }

    void Update()
    {
        if (Bitti) return;
        Sure += Time.deltaTime;
        gemiler.RemoveAll(g => g == null);
        ucaklar.RemoveAll(u => u == null);
        SesKontrol();
        if (Durum == Asama.Gecit && KoyaGirdi())
        {
            Durum = Asama.Savunma; GecitGecildi = true;
            Bildirim?.Invoke("KARTAL KOYU — GEMİLERİ DURDUR"); Degisti?.Invoke();
        }
        // Boş şeride yeni gemi
        for (int i = 0; i < seritteki.Length; i++)
            if ((seritteki[i] == null || !SeritiTutuyor(seritteki[i])) && GelenGemi < toplamGemi && Sure >= seritZamani[i]) GemiGetir(i);
        // Düşen uçağın yerine yenisi
        if (Sure >= sonrakiUcak && GelenUcak < toplamUcak && CanliUcak < ayniAndaUcak) { UcakGetir(GelenUcak); sonrakiUcak = CanliUcak < ayniAndaUcak && GelenUcak < toplamUcak ? Sure + ucakYenilemeGecikmesi : float.MaxValue; }
        // 12 gemi geldi, hiçbiri yüzmüyor ve kıyı düşmedi
        if (GelenGemi >= toplamGemi && AktifGemi == 0 && KarayaCikan < kayipSiniri) Bitir(true, "GÖREV TAMAM — KIYI TUTULDU");
    }

    bool SeritiTutuyor(Bolum5Gemi g) => g.Canli;
    /// <summary>Arkadaki en yakın canlı avcı (oyuncunun burnunun 110°'den fazla gerisinde, uyarı mesafesinde); yoksa null.</summary>
    public Bolum5DusmanUcak ArkadakiAvci
    {
        get
        {
            if (ucak == null || Bitti) return null;
            Vector3 p = ucak.fizikKoku.position, f = ucak.fizikKoku.forward; Bolum5DusmanUcak best = null; float bd = arkaUyariMesafesi;
            foreach (var u in ucaklar)
            {
                if (u == null || !u.Canli) continue;
                Vector3 d = u.transform.position - p; float m = d.magnitude;
                if (m < bd && Vector3.Angle(f, d) > 110) { bd = m; best = u; }
            }
            return best;
        }
    }

    public int CanliUcak { get { int n = 0; foreach (var u in ucaklar) if (u != null && u.Canli) n++; return n; } }

    public bool KoyaGirdi()
    {
        if (koyGirisi == null || ucak == null) return false;
        return Vector3.Dot(ucak.fizikKoku.position - koyGirisi.position, koyGirisi.forward) > 0;
    }

    void GemiGetir(int serit)
    {
        var n = inisNoktalari[serit];
        Vector3 f = Vector3.ProjectOnPlane(n.forward, Vector3.up).normalized;
        int i = Mathf.Min(GelenGemi, PlanKayma.Length - 1);
        Vector3 varis = n.position + Vector3.Cross(Vector3.up, f) * PlanKayma[i]; varis.y = denizSeviyesi;
        Vector3 baslangic = varis - f * (GelenGemi < seritteki.Length ? ilkDalgaMesafesi : yaklasmaMesafesi);
        var g = Instantiate(gemiPrefab, baslangic, Quaternion.LookRotation(f), filoKoku != null ? filoKoku : transform);
        GelenGemi++;
        g.Baslat(this, serit, GelenGemi, baslangic, varis, PlanBekleme[i]);
        seritteki[serit] = g; gemiler.Add(g);
        seritZamani[serit] = float.MaxValue;
        if (GelenGemi > seritteki.Length) Bildirim?.Invoke($"YENİ ÇIKARMA GEMİSİ — {GelenGemi}/{toplamGemi}");
        Degisti?.Invoke();
    }

    void UcakGetir(int i)
    {
        if (ucakPrefab == null || GelenUcak >= toplamUcak) return;
        Vector3 m = FiloMerkezi; float a = (i * 137 + 40) * Mathf.Deg2Rad;
        var u = Instantiate(ucakPrefab, m, Quaternion.identity, filoKoku != null ? filoKoku : transform);
        GelenUcak++; u.name = $"DusmanUcak_{GelenUcak}";
        u.Baslat(this, m + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * 420 + Vector3.up * 200);
        if (denge && dengeVerisi != null) { u.atisAraligi = dengeVerisi.avciAtisAraligi; u.hasar = dengeVerisi.avciHasar; u.sacilma = dengeVerisi.avciSacilma; u.gorusAcisi = dengeVerisi.avciGorusAcisi; }
        ucaklar.Add(u);
        if (GelenUcak > ayniAndaUcak) Bildirim?.Invoke("DÜŞMAN UÇAĞI GELİYOR");
    }

    public void GemiYanasti(Bolum5Gemi g) { if (!Bitti) { Bildirim?.Invoke("GEMİ KIYIYA YANAŞTI — TANK İNİYOR!"); Degisti?.Invoke(); } }

    public void TankIndi(Bolum5Gemi g)
    {
        if (Bitti) return;
        KarayaCikan++;
        OlayYaz("tank_cikti", g.transform.position, $"karaya={KarayaCikan}");
        Degisti?.Invoke();
        if (KarayaCikan >= kayipSiniri) Bitir(false, $"KIYI DÜŞTÜ — {KarayaCikan} TANK KARAYA ÇIKTI");
    }

    public void GemiBosaldi(Bolum5Gemi g)
    {
        if (Bitti) return;
        BosalanGemi++;
        SeritiBosalt(g, 2f);
    }

    public void GemiDurdu(Bolum5Gemi g)
    {
        if (Bitti) return;
        DurdurulanGemi++;
        OlayYaz("hedef", g.transform.position, $"gemi;indirilen={g.Indirilen}");
        Bildirim?.Invoke(g.Indirilen > 0 ? $"GEMİ DURDU — {g.tankSayisi - g.Indirilen} TANK GEMİDE KALDI" : "GEMİ DURDU — ÇIKARMA YAPAMADI");
        SeritiBosalt(g, yenilemeGecikmesi);
        Degisti?.Invoke();
    }

    void SeritiBosalt(Bolum5Gemi g, float gecikme)
    {
        if (g.Serit >= 0 && g.Serit < seritteki.Length && seritteki[g.Serit] == g)
        {
            seritteki[g.Serit] = null;
            seritZamani[g.Serit] = Sure + gecikme;
        }
    }

    public void UcakSustu(Bolum5DusmanUcak u)
    {
        if (Bitti) return;
        DusurulenUcak++;
        OlayYaz("hedef", u.transform.position, "avci");
        Bildirim?.Invoke("DÜŞMAN UÇAĞI VURULDU — GERİ ÇEKİLİYOR");
        if (GelenUcak < toplamUcak) sonrakiUcak = Mathf.Min(sonrakiUcak, Sure + ucakYenilemeGecikmesi);
        Degisti?.Invoke();
    }
    public void UcakAyrildi(Bolum5DusmanUcak u) { }
    public void GemiKoydanCikti(Bolum5Gemi g) { CikanGemi++; }

    public void BombaPatladi(Vector3 nokta, int susan)
    {
        Patladi?.Invoke(nokta, susan);
        if (susan >= 2) Bildirim?.Invoke($"TEK BOMBA, {susan} HEDEF!");
        else if (susan == 0) Bildirim?.Invoke("BOMBA ISKA — HEDEFE KİLİTLENİP BIRAK");
    }

    public string GorevMetni
    {
        get
        {
            if (Durum == Asama.Bitti) return Neden;
            if (Durum == Asama.Gecit) return "GEÇİTTEN GEÇ — KARTAL KOYU'NA UÇ (KARTAL KAYASI SAĞDA)";
            Bolum5Gemi yakin = null; float bd = float.MaxValue;
            foreach (var g in gemiler) if (g != null && g.Canli) { float k = g.Hal == Bolum5Gemi.Durum.Indiriyor ? 0 : g.KiyiyaKalan; if (k < bd) { bd = k; yakin = g; } }
            if (yakin != null && yakin.Hal == Bolum5Gemi.Durum.Indiriyor) return $"GEMİ KIYIDA — TANK İNİYOR! HEMEN DURDUR (şerit {yakin.Serit + 1})";
            if (yakin != null) return $"GEMİLERİ DURDUR — en yakını kıyıya {bd:0} m ({bd / Mathf.Max(1, yakin.hiz):0} sn)";
            return GelenGemi < toplamGemi ? "SIRADAKİ GEMİLER GELİYOR" : "SON GEMİLER — KIYIYI TUT";
        }
    }

    void UcakDustu() => Bitir(false, "VURULDUN");
    void Cakildi(string s) => Bitir(false, "VURULDUN — ÇAKILDIN: " + s);

    public void Bitir(bool basari, string neden)
    {
        if (Bitti) return;
        Durum = Asama.Bitti; Kazandi = basari; Neden = neden;
        if (denge)
        {
            // İtibar: durdurulan gemi, vurulan avcı, kıyıyı tutmak artı; karaya çıkan tank eksi (ağırlıklar denge verisinde)
            var d = dengeVerisi;
            ItibarPuani = Mathf.Max(0, DurdurulanGemi * (d ? d.gemiPuani : 25) + DusurulenUcak * (d ? d.avciPuani : 15) - KarayaCikan * (d ? d.tankCezasi : 10) + (basari ? (d ? d.zaferPuani : 100) : 0));
            var k = Bolum7KayitDosyasi.Yukle();
            k.itibar += ItibarPuani; k.oturumSayisi++; k.enIyiItibar = Mathf.Max(k.enIyiItibar, ItibarPuani);
            if (basari && !k.tamamlananBolumler.Contains(7)) k.tamamlananBolumler.Add(7);
            Bolum7KayitDosyasi.Kaydet(k); ToplamItibar = k.itibar;
            OlayYaz("bolum_sonu", ucak != null ? ucak.fizikKoku.position : Vector3.zero, $"{(basari ? "tamam" : "basarisiz")};{neden.Replace(';', ',')};itibar={ItibarPuani};karaya={KarayaCikan};durdurulan={DurdurulanGemi};vurulan_avci={DusurulenUcak};sure={Sure:0.0}");
        }
        if (ucus != null) ucus.enabled = false;
        if (yuk != null) yuk.enabled = false;
        if (kaza != null) kaza.enabled = false;
        if (cephane != null && cephane.silah != null) cephane.silah.enabled = false;
        if (ucak != null && ucak.govde != null)
        {
            var rb = ucak.govde;
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            rb.isKinematic = true;
        }
        foreach (var root in gameObject.scene.GetRootGameObjects())
        {
            foreach (var b in root.GetComponentsInChildren<Bomba>()) Destroy(b.gameObject);
            foreach (var m in root.GetComponentsInChildren<Mermi>()) Destroy(m.gameObject);
        }
        Degisti?.Invoke();
        if (!basari) StartCoroutine(BastanBasla());
    }

    IEnumerator BastanBasla()
    {
        YenidenBaslamaKalan = yenidenBaslamaGecikmesi;
        while (YenidenBaslamaKalan > 0) { yield return null; YenidenBaslamaKalan -= Time.unscaledDeltaTime; }
        Yeniden();
    }

    public void Yeniden()
    {
        Time.timeScale = 1;
        string path = gameObject.scene.path;
        if (Application.CanStreamedLevelBeLoaded(path)) SceneManager.LoadScene(path);
        else SceneManager.LoadScene(gameObject.scene.buildIndex >= 0 ? gameObject.scene.buildIndex : 0);
    }
}
