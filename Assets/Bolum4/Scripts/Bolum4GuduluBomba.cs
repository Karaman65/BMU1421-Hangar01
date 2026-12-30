using UnityEngine;

// Kilitli hedefe giden bomba. Dikey hareket yerçekimiyle aynen sürer; her fizik adımında
// kalan düşüş süresi hesaplanır ve yatay hız, bomba hedefin yüksekliğine indiğinde hedefin üstünde olacak şekilde ayarlanır.
// Hareket eden hedefte (düşman uçağı) hedefin gideceği yer kestirilir; yakınlık tapası bombayı hedefin yanında patlatır.
// Bomba'nın kendi FixedUpdate'inden önce çalışır (-10).
[DefaultExecutionOrder(-10), RequireComponent(typeof(Bomba))]
public sealed class Bolum4GuduluBomba : MonoBehaviour
{
    public Transform hedef;
    [Min(10)] public float enCokYatayHiz = 260f;
    [Min(1), Tooltip("Hedefe bu kadar yaklaşınca patlar (metre).")] public float yakinlikTapasi = 14f;
    Bomba bomba; Bolum4Dusman dusman; Vector3 oncekiKonum, hedefHizi; bool ilk = true;

    void Awake() { bomba = GetComponent<Bomba>(); }

    void FixedUpdate()
    {
        if (hedef == null || bomba == null) return;
        if (dusman == null) dusman = hedef.GetComponent<Bolum4Dusman>();
        float dt = Time.fixedDeltaTime;
        Vector3 hp = hedef.position;
        if (!ilk && dt > 0) hedefHizi = Vector3.Lerp(hedefHizi, (hp - oncekiKonum) / dt, .5f);
        oncekiKonum = hp; ilk = false;
        Vector3 p = transform.position, v = bomba.Hiz;
        bool havada = dusman != null && dusman.tur == Bolum4Dusman.Tur.Ucak;
        if (havada && !dusman.Susturuldu && Vector3.Distance(p, hp) < yakinlikTapasi) { Patlat(p, hp); return; }

        Vector3 t = hp + Vector3.up * (havada ? 0 : 1.2f);
        float g = Mathf.Max(.1f, -Physics.gravity.y), yukseklik = p.y - t.y;
        if (yukseklik < .3f) return;
        // yukseklik + vy·T − g·T²/2 = 0  →  T = (vy + √(vy² + 2·g·yukseklik)) / g
        float T = (v.y + Mathf.Sqrt(Mathf.Max(0, v.y * v.y + 2 * g * yukseklik))) / g;
        if (T < .02f) return;
        if (havada) t += new Vector3(hedefHizi.x, 0, hedefHizi.z) * T; // hedefin T sonra olacağı yer
        Vector3 yatay = Vector3.ClampMagnitude(new Vector3(t.x - p.x, 0, t.z - p.z) / T, enCokYatayHiz);
        bomba.HizAyarla(new Vector3(yatay.x, v.y, yatay.z));
    }

    void Patlat(Vector3 p, Vector3 hp)
    {
        // Gerçek bir isabet üret: Bolum4BombaHasari, patlama ve bomba kamerası olağan yoldan çalışsın.
        Vector3 yon = hp - p; float uz = yon.magnitude + 20f;
        foreach (var h in Physics.RaycastAll(p, yon.normalized, uz, ~0, QueryTriggerInteraction.Ignore))
            if (h.collider.GetComponentInParent<Bolum4Dusman>() == dusman) { bomba.Carp(h); return; }
        // Çarpıştırıcı bulunamazsa hedef doğrudan susar.
        dusman.Sustur();
        var gorev = FindFirstObjectByType<Bolum4Gorev>(); if (gorev != null) gorev.BombaPatladi(p, 1);
        Destroy(gameObject);
    }
}
