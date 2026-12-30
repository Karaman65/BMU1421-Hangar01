using UnityEngine;

// Hedef kilidi: bir düşman (tank, uçaksavar ya da uçak) kilitSuresi kadar ekranda görünür kalırsa kilitlenir.
// Kilitliyken bırakılan bomba (B) Bolum4GuduluBomba ile o hedefe iner; tek bomba hedefi susturur.
// Görev Start'ta bu bileşeni kendisi ekler; sahnede ayrı bir kurulum gerekmez.
[DisallowMultipleComponent]
public sealed class Bolum4BombaKilidi : MonoBehaviour
{
    public Bolum4Gorev gorev;
    public Camera kamera;
    [Min(.1f)] public float kilitSuresi = 1.5f;
    [Min(50), Tooltip("Uçaktan hedefe en çok mesafe (metre, eğik).")] public float menzil = 850f;
    [Min(0), Tooltip("Görüş çizgisini kesen arazi hedefe bu kadar yakınsa engel sayılmaz (metre).")] public float yakinEngelPayi = 30f;
    [Min(0)] public float kayipSuresi = 1f;
    [Tooltip("Ekranın kenarından bu oran kadar içerisi sayılır.")] [Range(0, .4f)] public float kenarPayi = .08f;
    [Min(0), Tooltip("Düşman uçağı en az bu kadar aşağıdaysa kilitlenir; bomba yukarı çıkamaz (metre).")] public float ucakAltPayi = 15f;

    public Bolum4Dusman Aday { get; private set; }
    public Bolum4Dusman Kilitli { get; private set; }
    public float Ilerleme => Kilitli != null ? 1 : Mathf.Clamp01(sayac / GerekenSure);
    float GerekenSure => gerekenSure > 0 ? gerekenSure : kilitSuresi;
    public int GuduluBombaSayisi { get; private set; }

    [Min(.1f), Tooltip("Bomba bırakıldıktan sonra sıradaki hedefe kilitlenme süresi.")] public float zincirKilitSuresi = 2f;

    float sayac, kayip, gerekenSure; int araziMaskesi; BombaYuku yuk;
    // Üstüne bomba yolda olan hedefler yeniden kilitlenmez.
    readonly System.Collections.Generic.Dictionary<Bomba, Bolum4Dusman> yoldaki = new System.Collections.Generic.Dictionary<Bomba, Bolum4Dusman>();
    readonly System.Collections.Generic.List<Bomba> silinecek = new System.Collections.Generic.List<Bomba>();
    public bool BombaYolda(Bolum4Dusman d) { foreach (var kv in yoldaki) if (kv.Key != null && kv.Value == d) return true; return false; }

    void Start()
    {
        araziMaskesi = 1 << LayerMask.NameToLayer("Arazi");
        yuk = gorev != null ? gorev.yuk : null;
        if (yuk != null) yuk.Birakildi += Birakildi;
    }
    void OnDestroy() { if (yuk != null) yuk.Birakildi -= Birakildi; }

    void Update()
    {
        if (gorev == null || gorev.Bitti) { Aday = Kilitli = Engelli = EkranDisi = null; sayac = 0; return; }
        if (Kilitli != null) { Engelli = null; EngelNedeni = ""; EkranDisi = null; }
        if (kamera == null) kamera = Camera.main;
        if (kamera == null) return;
        float dt = Time.deltaTime;
        silinecek.Clear(); foreach (var kv in yoldaki) if (kv.Key == null) silinecek.Add(kv.Key);
        foreach (var b in silinecek) yoldaki.Remove(b);
        if (Kilitli != null)
        {
            if (!Canli(Kilitli)) { Kilitli = null; Aday = null; sayac = 0; return; }
            kayip = Gorunur(Kilitli) ? 0 : kayip + dt;
            if (kayip > kayipSuresi) { Kilitli = null; sayac = 0; gorev.Duyur("KİLİT KAYBOLDU"); }
            return;
        }
        var en = EnIyiAday();
        if (en == null) EngelliBul(); else { Engelli = null; EngelNedeni = ""; }
        EkranDisi = en == null && Engelli == null ? EkranDisiBul() : null;
        // Zincir: bomba bırakıldıktan sonraki 2 sn sayılır; aday değişse de sayaç sıfırlanmaz.
        if (en != Aday) { Aday = en; if (gerekenSure <= 0) sayac = 0; }
        if (Aday == null)
        {
            if (gerekenSure > 0) { sayac += dt; if (sayac > gerekenSure) { gerekenSure = 0; sayac = 0; } } // zincir süresi doldu: normal kilide dön
            return;
        }
        sayac += dt;
        if (sayac >= GerekenSure) { Kilitli = Aday; kayip = 0; sayac = 0; gerekenSure = 0; gorev.Duyur(Ad(Kilitli) + " KİLİTLENDİ — B İLE BOMBALA"); }
    }

    Bolum4Dusman EnIyiAday()
    {
        Bolum4Dusman best = null; float bd = float.MaxValue;
        foreach (var d in gorev.dusmanlar)
        {
            if (!Canli(d) || BombaYolda(d) || !Gorunur(d)) continue;
            Vector3 v = kamera.WorldToViewportPoint(d.transform.position);
            float merkez = (new Vector2(v.x, v.y) - new Vector2(.5f, .5f)).sqrMagnitude;
            if (merkez < bd) { bd = merkez; best = d; }
        }
        return best;
    }

    public bool Gorunur(Bolum4Dusman d) => Kontrol(d, out _);

    /// <summary>Ortaya çıkmış, susmamış ve görünür düşman.</summary>
    static bool Canli(Bolum4Dusman d) => d != null && d.Belirdi && !d.Susturuldu && d.isActiveAndEnabled && (d.model == null || d.model.activeInHierarchy);

    public static string Ad(Bolum4Dusman d) => d == null ? "HEDEF" : d.tur == Bolum4Dusman.Tur.Tank ? "TANK" : d.tur == Bolum4Dusman.Tur.Ucaksavar ? "UÇAKSAVAR" : "UÇAK";

    /// <summary>Hedef kilitlenebilir mi; değilse nedeni (HUD'da gösterilir).</summary>
    public bool Kontrol(Bolum4Dusman d, out string neden)
    {
        neden = "";
        if (kamera == null) return false;
        Vector3 hedef = d.transform.position + Vector3.up * 2f;
        Vector3 v = kamera.WorldToViewportPoint(hedef);
        if (v.z <= 0 || v.x < kenarPayi || v.x > 1 - kenarPayi || v.y < kenarPayi || v.y > 1 - kenarPayi) { neden = "EKRAN DIŞI"; return false; }
        float mesafe = Vector3.Distance(gorev.ucak.fizikKoku.position, hedef);
        if (mesafe > menzil) { neden = $"UZAK {mesafe:0} m · EN ÇOK {menzil:0}"; return false; }
        if (d.tur == Bolum4Dusman.Tur.Ucak && d.transform.position.y > gorev.ucak.fizikKoku.position.y - ucakAltPayi) { neden = "UÇAK ALTINDA DEĞİL · ÜSTÜNE ÇIK"; return false; }
        // Dağın arkasındaki hedef kilitlenmez; ama hedefin hemen çevresindeki tümsek engel sayılmaz.
        Vector3 cam = kamera.transform.position;
        foreach (float yukari in new[] { 2f, 4.5f })
        {
            Vector3 p = d.transform.position + Vector3.up * yukari;
            if (!Physics.Linecast(cam, p, out var hit, araziMaskesi, QueryTriggerInteraction.Ignore) || Vector3.Distance(hit.point, p) < yakinEngelPayi) return true;
        }
        neden = "DAĞ ARKASINDA"; return false;
    }

    /// <summary>Ekranda olup kilitlenemeyen en yakın canlı düşman (HUD'da gri çerçeve).</summary>
    public Bolum4Dusman Engelli { get; private set; }
    public string EngelNedeni { get; private set; } = "";

    void EngelliBul()
    {
        Engelli = null; EngelNedeni = ""; float bd = float.MaxValue;
        foreach (var d in gorev.dusmanlar)
        {
            if (!Canli(d)) continue;
            string neden;
            if (BombaYolda(d)) { if (!Kontrol(d, out neden) && neden == "EKRAN DIŞI") continue; neden = "BOMBA YOLDA"; }
            else if (Kontrol(d, out neden) || neden == "EKRAN DIŞI") continue;
            Vector3 v = kamera.WorldToViewportPoint(d.transform.position);
            float m = (new Vector2(v.x, v.y) - new Vector2(.5f, .5f)).sqrMagnitude;
            if (m < bd) { bd = m; Engelli = d; EngelNedeni = neden; }
        }
    }

    /// <summary>Ekranda olmayan en yakın canlı düşman (HUD kenarda yön oku gösterir).</summary>
    public Bolum4Dusman EkranDisi { get; private set; }
    [Min(100), Tooltip("Ekran dışındaki düşman bu mesafeden yakınsa kenarda yönü gösterilir.")] public float yonGostermeMesafesi = 1600f;

    Bolum4Dusman EkranDisiBul()
    {
        Bolum4Dusman best = null; float bd = yonGostermeMesafesi;
        foreach (var d in gorev.dusmanlar)
        {
            if (!Canli(d) || BombaYolda(d)) continue;
            float m = Vector3.Distance(gorev.ucak.fizikKoku.position, d.transform.position);
            if (m < bd) { bd = m; best = d; }
        }
        return best;
    }

    void Birakildi(Bomba b)
    {
        if (Kilitli == null || b == null) return;
        b.gameObject.AddComponent<Bolum4GuduluBomba>().hedef = Kilitli.transform;
        GuduluBombaSayisi++;
        // Kilit hemen çözülür; zincirKilitSuresi sonra sıradaki hedefe geçer.
        yoldaki[b] = Kilitli;
        Kilitli = null; Aday = null; kayip = 0; sayac = 0; gerekenSure = zincirKilitSuresi;
    }
}
