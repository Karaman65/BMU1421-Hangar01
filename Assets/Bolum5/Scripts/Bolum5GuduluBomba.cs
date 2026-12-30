using UnityEngine;

// Kilitli hedefe giden bomba (Bölüm 4'teki yöntem): dikey hareket yerçekimiyle sürer, yatay hız her adımda
// bomba hedefin yüksekliğine indiğinde hedefin üstünde olacak şekilde ayarlanır. Hareketli hedefte gideceği yer kestirilir;
// uçağa yaklaşınca yakınlık tapası patlatır.
[DefaultExecutionOrder(-10), RequireComponent(typeof(Bomba))]
public sealed class Bolum5GuduluBomba : MonoBehaviour
{
    public Bolum5Hedef hedef;
    [Min(10)] public float enCokYatayHiz = 260f;
    [Min(1)] public float yakinlikTapasi = 14f;
    Bomba bomba; Vector3 oncekiKonum, hedefHizi; bool ilk = true;

    void Awake() { bomba = GetComponent<Bomba>(); }

    void FixedUpdate()
    {
        if (hedef == null || bomba == null) return;
        float dt = Time.fixedDeltaTime;
        Vector3 hp = hedef.NisanNoktasi;
        if (!ilk && dt > 0) hedefHizi = Vector3.Lerp(hedefHizi, (hp - oncekiKonum) / dt, .5f);
        oncekiKonum = hp; ilk = false;
        Vector3 p = transform.position, v = bomba.Hiz;
        if (hedef.Havada && hedef.Canli && Vector3.Distance(p, hp) < yakinlikTapasi) { Patlat(p, hp); return; }
        float g = Mathf.Max(.1f, -Physics.gravity.y), yukseklik = p.y - hp.y;
        if (yukseklik < .3f) return;
        float T = (v.y + Mathf.Sqrt(Mathf.Max(0, v.y * v.y + 2 * g * yukseklik))) / g;
        if (T < .02f) return;
        Vector3 t = hp + new Vector3(hedefHizi.x, 0, hedefHizi.z) * T;
        Vector3 yatay = Vector3.ClampMagnitude(new Vector3(t.x - p.x, 0, t.z - p.z) / T, enCokYatayHiz);
        bomba.HizAyarla(new Vector3(yatay.x, v.y, yatay.z));
    }

    void Patlat(Vector3 p, Vector3 hp)
    {
        Vector3 yon = hp - p; float uz = yon.magnitude + 20f;
        foreach (var h in Physics.RaycastAll(p, yon.normalized, uz, ~0, QueryTriggerInteraction.Ignore))
            if (h.collider.GetComponentInParent<Bolum5Hedef>() == hedef) { bomba.Carp(h); return; }
        hedef.BombaIsabeti();
        var gorev = FindFirstObjectByType<Bolum5Gorev>(); if (gorev != null) gorev.BombaPatladi(p, 1);
        Destroy(gameObject);
    }
}
