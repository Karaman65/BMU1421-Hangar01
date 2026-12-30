using System;
using System.Globalization;
using System.IO;
using UnityEngine;

// Bölüm 7 · kara kutu (telemetri): her uçuşta bir olay kaydı yazar.
// Olaylar: kalkış, vuruldu, bomba, hedef (gemi durdu / avcı vuruldu), tank çıktı, bölüm sonu; her satırda zaman ve konum.
// Kayıtta ad, e-posta ya da cihaz adı yok: oturum kimliği her uçuşta rastgele üretilen 6 haneli bir koddur.
// Kayıt, oyuncu başta ne kaydedildiğini okuyup izin verince başlar (Bolum7Onam); oyuncu kaydı kapatabilir.
[DisallowMultipleComponent]
public sealed class Bolum7KaraKutu : MonoBehaviour
{
    public Bolum5Gorev gorev;
    static string klasor;
    public static string Klasor { get => klasor ?? Path.Combine(Application.persistentDataPath, "NUD36", "KaraKutu"); set => klasor = value; }
    public const string Baslik = "t;olay;x;z;y;ayrinti";

    public string OturumKimligi { get; private set; }
    public string Dosya { get; private set; } = "";
    public bool Karar { get; private set; }
    public bool Kaydediyor { get; private set; }
    public int SatirSayisi { get; private set; }
    int sonCan = -1;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    void Awake() { OturumKimligi = Kimlik(); }

    /// <summary>Rastgele oturum kimliği: kişiyi değil oturumu tanır.</summary>
    public static string Kimlik() => new System.Random(Guid.NewGuid().GetHashCode()).Next(0x100000, 0xFFFFFF).ToString("x6");

    void Start()
    {
        if (gorev == null) gorev = GetComponent<Bolum5Gorev>();
        gorev.Olay += OlayGeldi;
        if (gorev.yuk != null) gorev.yuk.Birakildi += BombaBirakildi;
    }

    void OnDestroy()
    {
        if (gorev != null) { gorev.Olay -= OlayGeldi; if (gorev.yuk != null) gorev.yuk.Birakildi -= BombaBirakildi; }
    }

    /// <summary>Oyuncunun kararı: izin verdiyse kayıt başlar, vermediyse hiçbir şey yazılmaz.</summary>
    public void Baslat(bool izin)
    {
        if (Karar) return;
        Karar = true;
        var k = Bolum7KayitDosyasi.Yukle(); k.olayKaydi = izin; k.onamGosterildi = true; Bolum7KayitDosyasi.Kaydet(k);
        if (!izin) return;
        Directory.CreateDirectory(Klasor);
        Dosya = Path.Combine(Klasor, $"oturum_{OturumKimligi}.csv");
        File.WriteAllText(Dosya, $"# NU.D.36 kara kutu · oturum {OturumKimligi} · bölüm 7 · tohum {gorev.Tohum} · biçim 1\n# kayıtta ad, e-posta ya da cihaz adı yok; oturum kimliği her uçuşta rastgele üretilir\n{Baslik}\n");
        Kaydediyor = true;
        if (gorev.ucak != null) { Yaz("kalkis", gorev.ucak.fizikKoku.position, $"tohum={gorev.Tohum}"); sonCan = gorev.ucak.saglik.Can; }
    }

    /// <summary>Kaydı uçuşun ortasında kapatmak (Ayarlar): o andan sonra hiçbir satır yazılmaz.</summary>
    public void Durdur() { Kaydediyor = false; }
    /// <summary>Ayarlar'dan yeniden açılınca: aynı oturum dosyasına devam eder (daha önce hiç başlamadıysa başlatır).</summary>
    public void Devam()
    {
        if (!Karar) { Baslat(true); return; }
        if (string.IsNullOrEmpty(Dosya)) { Karar = false; Baslat(true); return; }
        Kaydediyor = true; if (gorev.ucak != null) sonCan = gorev.ucak.saglik.Can;
    }

    void Update()
    {
        if (!Kaydediyor || gorev == null || gorev.ucak == null || gorev.ucak.saglik == null) return;
        int c = gorev.ucak.saglik.Can;
        if (sonCan >= 0 && c < sonCan)
        {
            string kaynak = "?"; float bd = 700;
            foreach (var u in gorev.Ucaklar) if (u != null && u.Canli) { float m = Vector3.Distance(u.transform.position, gorev.ucak.fizikKoku.position); if (m < bd) { bd = m; kaynak = "avci"; } }
            Yaz("vuruldu", gorev.ucak.fizikKoku.position, $"can={c};hasar={sonCan - c};kaynak={kaynak}");
        }
        sonCan = c;
    }

    void OlayGeldi(string tur, Vector3 p, string ayrinti) { if (tur != "kalkis") Yaz(tur, p, ayrinti); }

    void BombaBirakildi(Bomba b)
    {
        if (b == null) return;
        var hedef = gorev.Kilit != null && gorev.Kilit.Kilitli != null ? gorev.Kilit.Kilitli.Ad : "-";
        Yaz("bomba", b.transform.position, $"kilitli={hedef}");
    }

    void Yaz(string tur, Vector3 p, string ayrinti)
    {
        if (!Kaydediyor) return;
        string satir = string.Join(";", gorev.Sure.ToString("0.0", Inv), tur, p.x.ToString("0", Inv), p.z.ToString("0", Inv), p.y.ToString("0", Inv), ayrinti.Replace(';', ',').Replace('\n', ' ')) ;
        // ayrıntıdaki alt alanlar virgülle ayrılır; CSV sütunları noktalı virgül
        File.AppendAllText(Dosya, satir + "\n");
        SatirSayisi++;
    }
}
