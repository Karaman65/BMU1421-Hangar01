using UnityEngine;

// Bölüm 5'te kilitlenip bombalanabilen her şey: çıkarma gemisi ve düşman uçağı.
public abstract class Bolum5Hedef : MonoBehaviour
{
    /// <summary>Hâlâ tehdit mi: kilit, bomba ve yön oku yalnız bunlara bakar.</summary>
    public abstract bool Canli { get; }
    /// <summary>Havadaki hedef: bomba ancak üstünden bırakılırsa yetişir.</summary>
    public abstract bool Havada { get; }
    public abstract string Ad { get; }
    /// <summary>Bomba isabeti: her hedef tek bombalıktır.</summary>
    public abstract void BombaIsabeti();
    public virtual Vector3 NisanNoktasi => transform.position + Vector3.up * 2f;
}
