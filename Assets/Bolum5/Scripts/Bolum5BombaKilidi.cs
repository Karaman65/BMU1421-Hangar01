using System.Collections.Generic;
using UnityEngine;

// Hedef kilidi (Bölüm 4'teki gibi): bir gemi ya da düşman uçağı kilitSuresi kadar ekranda kalırsa kilitlenir.
// Kilitliyken bırakılan bomba (B) Bolum5GuduluBomba ile o hedefe iner; bırakıştan sonra kilit sıradakine geçer.
// Görev Start'ta bu bileşeni kendisi ekler.
[DisallowMultipleComponent]
public sealed class Bolum5BombaKilidi : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public Camera kamera;
    [Min(.1f)] public float kilitSuresi = 1.5f;
    [Min(.1f)] public float zincirKilitSuresi = 2f;
    [Min(50)] public float menzil = 900f;
    [Min(0)] public float yakinEngelPayi = 30f;
    [Min(0)] public float kayipSuresi = 1f;
    [Range(0, .4f)] public float kenarPayi = .08f;
    [Min(0)] public float ucakAltPayi = 15f;
    [Min(100)] public float yonGostermeMesafesi = 2200f;
    [Min(100), Tooltip("Kilitlenemeyen hedefin gri çerçevesi bu mesafeden yakınsa gösterilir (m).")] public float engelGostermeMesafesi = 1500f;

    public Bolum5Hedef Aday { get; private set; }
    public Bolum5Hedef Kilitli { get; private set; }
    public Bolum5Hedef Engelli { get; private set; }
    public string EngelNedeni { get; private set; } = "";
    public Bolum5Hedef EkranDisi { get; private set; }
    public int GuduluBombaSayisi { get; private set; }
    public float Ilerleme => Kilitli != null ? 1 : Mathf.Clamp01(sayac / GerekenSure);
    float GerekenSure => gerekenSure > 0 ? gerekenSure : kilitSuresi;

    float sayac, kayip, gerekenSure; int araziMaskesi; BombaYuku yuk;
    readonly Dictionary<Bomba, Bolum5Hedef> yoldaki = new Dictionary<Bomba, Bolum5Hedef>();
    readonly List<Bomba> silinecek = new List<Bomba>();

    public bool BombaYolda(Bolum5Hedef d) { foreach (var kv in yoldaki) if (kv.Key != null && kv.Value == d) return true; return false; }
    static bool Canli(Bolum5Hedef d) => d != null && d.Canli;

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
        if (kamera == null) kamera = Camera.main;
        if (kamera == null) return;
        float dt = Time.deltaTime;
        silinecek.Clear(); foreach (var kv in yoldaki) if (kv.Key == null) silinecek.Add(kv.Key);
        foreach (var b in silinecek) yoldaki.Remove(b);
        if (Kilitli != null)
        {
            Engelli = null; EngelNedeni = ""; EkranDisi = null;
            if (!Canli(Kilitli)) { Kilitli = null; Aday = null; sayac = 0; return; }
            kayip = Kontrol(Kilitli, out _) ? 0 : kayip + dt;
            if (kayip > kayipSuresi) { Kilitli = null; sayac = 0; gorev.Duyur("KİLİT KAYBOLDU"); }
            return;
        }
        var en = EnIyiAday();
        if (en == null) EngelliBul(); else { Engelli = null; EngelNedeni = ""; }
        EkranDisi = en == null && Engelli == null ? EkranDisiBul() : null;
        if (en != Aday) { Aday = en; if (gerekenSure <= 0) sayac = 0; }
        if (Aday == null)
        {
            if (gerekenSure > 0) { sayac += dt; if (sayac > gerekenSure) { gerekenSure = 0; sayac = 0; } }
            return;
        }
        sayac += dt;
        if (sayac >= GerekenSure) { Kilitli = Aday; kayip = 0; sayac = 0; gerekenSure = 0; gorev.Duyur(Kilitli.Ad + " KİLİTLENDİ — B İLE BOMBALA"); }
    }

    Bolum5Hedef EnIyiAday()
    {
        Bolum5Hedef best = null; float bd = float.MaxValue;
        foreach (var d in gorev.Hedefler())
        {
            if (!Canli(d) || BombaYolda(d) || !Kontrol(d, out _)) continue;
            Vector3 v = kamera.WorldToViewportPoint(d.NisanNoktasi);
            float m = (new Vector2(v.x, v.y) - new Vector2(.5f, .5f)).sqrMagnitude;
            if (m < bd) { bd = m; best = d; }
        }
        return best;
    }

    /// <summary>Hedef kilitlenebilir mi; değilse nedeni (HUD'da gösterilir).</summary>
    public bool Kontrol(Bolum5Hedef d, out string neden)
    {
        neden = "";
        if (kamera == null || d == null) { neden = "YOK"; return false; }
        Vector3 hedef = d.NisanNoktasi;
        Vector3 v = kamera.WorldToViewportPoint(hedef);
        if (v.z <= 0 || v.x < kenarPayi || v.x > 1 - kenarPayi || v.y < kenarPayi || v.y > 1 - kenarPayi) { neden = "EKRAN DIŞI"; return false; }
        float mesafe = Vector3.Distance(gorev.ucak.fizikKoku.position, hedef);
        if (mesafe > menzil) { neden = $"UZAK {mesafe:0} m · EN ÇOK {menzil:0}"; return false; }
        if (d.Havada && hedef.y > gorev.ucak.fizikKoku.position.y - ucakAltPayi) { neden = "UÇAK ALTINDA DEĞİL · ÜSTÜNE ÇIK"; return false; }
        Vector3 cam = kamera.transform.position;
        foreach (float yukari in new[] { 0f, 3f })
        {
            Vector3 p = hedef + Vector3.up * yukari;
            if (!Physics.Linecast(cam, p, out var hit, araziMaskesi, QueryTriggerInteraction.Ignore) || Vector3.Distance(hit.point, p) < yakinEngelPayi) return true;
        }
        neden = "DAĞ ARKASINDA"; return false;
    }

    void EngelliBul()
    {
        Engelli = null; EngelNedeni = ""; float bd = float.MaxValue;
        foreach (var d in gorev.Hedefler())
        {
            if (!Canli(d) || Vector3.Distance(gorev.ucak.fizikKoku.position, d.NisanNoktasi) > engelGostermeMesafesi) continue;
            string neden;
            if (BombaYolda(d)) { if (!Kontrol(d, out neden) && neden == "EKRAN DIŞI") continue; neden = "BOMBA YOLDA"; }
            else if (Kontrol(d, out neden) || neden == "EKRAN DIŞI") continue;
            Vector3 v = kamera.WorldToViewportPoint(d.NisanNoktasi);
            float m = (new Vector2(v.x, v.y) - new Vector2(.5f, .5f)).sqrMagnitude;
            if (m < bd) { bd = m; Engelli = d; EngelNedeni = neden; }
        }
    }

    Bolum5Hedef EkranDisiBul()
    {
        Bolum5Hedef best = null; float bd = yonGostermeMesafesi;
        // Önce gemiler: görev onları durdurmak.
        foreach (var d in gorev.Hedefler())
        {
            if (!Canli(d) || BombaYolda(d) || d.Havada) continue;
            float m = Vector3.Distance(gorev.ucak.fizikKoku.position, d.transform.position);
            if (m < bd) { bd = m; best = d; }
        }
        return best;
    }

    void Birakildi(Bomba b)
    {
        if (Kilitli == null || b == null) return;
        b.gameObject.AddComponent<Bolum5GuduluBomba>().hedef = Kilitli;
        GuduluBombaSayisi++;
        yoldaki[b] = Kilitli;
        Kilitli = null; Aday = null; kayip = 0; sayac = 0; gerekenSure = zincirKilitSuresi;
    }
}
