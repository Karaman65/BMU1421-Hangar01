using System.Collections.Generic;
using UnityEngine;

// Çıkarma gemisinin rampasından inen tank. İçinde ya da üstünde insan yok.
// Önce rampadan kumsala iner, sonra toplanma noktasına giden yolu A* ile kendi bulur;
// önüne kaya ya da enkaz çıkınca (yol ağı değişince) yolu yeniden arar ve etrafından dolaşır.
[DisallowMultipleComponent]
public sealed class Bolum5KaraTank : MonoBehaviour
{
    [Min(.5f)] public float hiz = 4.5f;
    [Min(10)] public float donusHizi = 90f;
    public float Mesafe { get; private set; } = 60f;
    public bool Karada { get; private set; }

    // Yol bulma (Hafta 11)
    public Bolum5Yol Ag { get; private set; }
    public Vector3 Hedef { get; private set; }
    public List<Vector3> Rota { get; } = new List<Vector3>();
    public int YenidenPlan { get; private set; }
    public int SonAcilan { get; private set; }
    public bool Toplandi { get; private set; }
    public bool YolYok { get; private set; }
    int rotaIndeksi, planSurum = -1;

    Vector3 yon; float gidilen;

    public void Baslat(Vector3 ileri, float mesafe)
    {
        yon = Vector3.ProjectOnPlane(ileri, Vector3.up).normalized;
        if (yon.sqrMagnitude < .01f) yon = Vector3.forward;
        Mesafe = mesafe; gidilen = 0;
        transform.rotation = Quaternion.LookRotation(yon, Vector3.up);
        Zemin();
    }

    /// <summary>Kumsala inince toplanma noktasına kendi yolunu bulacak.</summary>
    public void YolaCik(Bolum5Yol ag, Vector3 hedef)
    {
        Ag = ag; Hedef = hedef; Mesafe = 14f; // rampadan kumsala iniş
    }

    void Update()
    {
        if (gidilen < Mesafe)
        {
            float d = Mathf.Min(hiz * Time.deltaTime, Mesafe - gidilen);
            gidilen += d; transform.position += yon * d;
            Zemin();
            return;
        }
        if (Ag == null || Toplandi) return;
        if (planSurum != Ag.Surum) Planla();
        if (Rota.Count == 0) return;
        Ilerle(Time.deltaTime);
    }

    void Planla()
    {
        if (planSurum >= 0) YenidenPlan++;
        planSurum = Ag.Surum;
        var yeni = Ag.Bul(transform.position, Hedef, out int acilan);
        SonAcilan = acilan;
        Rota.Clear(); rotaIndeksi = 0;
        YolYok = yeni == null;
        if (yeni != null) Rota.AddRange(yeni);
    }

    void Ilerle(float dt)
    {
        // Yönlendirme: istenen yön − şimdiki yön; tank yerinde döner, sonra ilerler. Son noktada yavaşlar (arrive).
        while (rotaIndeksi < Rota.Count - 1 && Duz(Rota[rotaIndeksi] - transform.position).magnitude < 3f) rotaIndeksi++;
        Vector3 hedef = Rota[rotaIndeksi], fark = Duz(hedef - transform.position);
        bool son = rotaIndeksi == Rota.Count - 1;
        if (son && fark.magnitude < 1.5f) { Toplandi = true; return; }
        if (fark.sqrMagnitude < .0001f) return;
        Quaternion istenen = Quaternion.LookRotation(fark.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, istenen, donusHizi * dt);
        float aci = Quaternion.Angle(transform.rotation, istenen);
        float v = hiz * Mathf.Clamp01(1 - aci / 75f) * (son ? Mathf.Clamp01(fark.magnitude / 10f) + .2f : 1f);
        transform.position += transform.forward * Mathf.Min(v * dt, fark.magnitude);
        Zemin();
    }

    static Vector3 Duz(Vector3 v) { v.y = 0; return v; }

    void Zemin()
    {
        var t = Terrain.activeTerrain; if (t == null) return;
        Vector3 p = transform.position;
        float y = t.SampleHeight(p) + t.transform.position.y;
        Karada = y > .2f;
        p.y = Mathf.Max(y, -1.2f); transform.position = p;
    }
}
