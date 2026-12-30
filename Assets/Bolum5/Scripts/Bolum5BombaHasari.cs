using System.Collections.Generic;
using UnityEngine;

// Bölüm 5 bombası: çarpma noktasının çevresindeki gemi ve uçakları durdurur. Her hedef tek bombalıktır.
[RequireComponent(typeof(Bomba))]
public sealed class Bolum5BombaHasari : MonoBehaviour
{
    [Min(1), Tooltip("Bu mesafedeki hedefler durur (metre).")] public float yaricap = 18f;
    Bomba bomba; bool bitti;

    void OnEnable() { bomba = GetComponent<Bomba>(); bomba.Carpisti += Carpti; }
    void OnDisable() { if (bomba != null) bomba.Carpisti -= Carpti; }

    void Carpti(RaycastHit hit)
    {
        if (bitti) return; bitti = true;
        var gorev = FindFirstObjectByType<Bolum5Gorev>();
        if (gorev == null || gorev.Bitti) return;
        var vurulan = new HashSet<Bolum5Hedef>();
        var dogrudan = hit.collider != null ? hit.collider.GetComponentInParent<Bolum5Hedef>() : null;
        if (dogrudan != null) vurulan.Add(dogrudan);
        foreach (var c in Physics.OverlapSphere(hit.point, yaricap, ~0, QueryTriggerInteraction.Ignore))
        {
            var d = c.GetComponentInParent<Bolum5Hedef>();
            if (d != null) vurulan.Add(d);
        }
        int n = 0;
        foreach (var d in vurulan) if (d.Canli) { d.BombaIsabeti(); n++; }
        gorev.BombaPatladi(hit.point, n);
    }
}
