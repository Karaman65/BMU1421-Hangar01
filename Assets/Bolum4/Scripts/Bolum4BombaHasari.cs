using System.Collections.Generic;
using UnityEngine;

// Bölüm 4 bombası: çarpma noktasının çevresindeki düşmanları susturur. Her düşman tek bombalıktır.
// Düşmanlar birbirinden uzak durur; bir bomba bir hedef.
[RequireComponent(typeof(Bomba))]
public sealed class Bolum4BombaHasari : MonoBehaviour
{
    [Min(1), Tooltip("Bu mesafedeki düşmanlar susar (metre).")] public float yaricap = 25f;
    Bomba bomba; bool bitti;
    public static int SonSusturulanSayisi { get; private set; }

    void OnEnable() { bomba = GetComponent<Bomba>(); bomba.Carpisti += Carpti; }
    void OnDisable() { if (bomba != null) bomba.Carpisti -= Carpti; }

    void Carpti(RaycastHit hit)
    {
        if (bitti) return; bitti = true;
        var gorev = FindFirstObjectByType<Bolum4Gorev>();
        if (gorev == null || gorev.Bitti) return;
        var vurulan = new HashSet<Bolum4Dusman>();
        var dogrudan = hit.collider != null ? hit.collider.GetComponentInParent<Bolum4Dusman>() : null;
        if (dogrudan != null) vurulan.Add(dogrudan);
        foreach (var c in Physics.OverlapSphere(hit.point, yaricap, ~0, QueryTriggerInteraction.Ignore))
        {
            var d = c.GetComponentInParent<Bolum4Dusman>();
            if (d != null) vurulan.Add(d);
        }
        int n = 0;
        foreach (var d in vurulan)
            if (d.Belirdi && !d.Susturuldu) { d.Sustur(); n++; }
        SonSusturulanSayisi = n;
        gorev.BombaPatladi(hit.point, n);
    }
}
