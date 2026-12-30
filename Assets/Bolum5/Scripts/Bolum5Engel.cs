using UnityEngine;

// Kumsaldaki kaya ya da enkaz: yol ağında geçilmez kare olur. Sahneye girince/çıkınca ağ yeniden kurulur,
// yoldaki tanklar etrafından dolaşan yeni bir yol arar.
[DisallowMultipleComponent]
public sealed class Bolum5Engel : MonoBehaviour
{
    Bolum5Yol ag;

    /// <summary>Engelin dünyadaki kapladığı alan (çocuklarındaki çarpıştırıcıların toplamı).</summary>
    public Bounds Sinir
    {
        get
        {
            var c = GetComponentsInChildren<Collider>();
            if (c.Length == 0) return new Bounds(transform.position, Vector3.one * 4);
            var b = c[0].bounds; for (int i = 1; i < c.Length; i++) b.Encapsulate(c[i].bounds);
            return b;
        }
    }

    void OnEnable()
    {
        Physics.SyncTransforms();
        ag = FindFirstObjectByType<Bolum5Yol>();
        if (ag != null) ag.Kaydet(this);
    }
    void OnDisable() { if (ag != null) ag.Sil(this); }
}
