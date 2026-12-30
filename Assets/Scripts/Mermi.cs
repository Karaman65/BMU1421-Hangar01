using UnityEngine;

// Phase 3 implementation, not an imported instructor asset.
public sealed class Mermi : MonoBehaviour
{
    public const float Hiz=260f;
    [Min(0)] public int hasar=25;
    [Min(.1f)] public float omur=8;
    public LayerMask carpismaMaskesi=~0; // Explicitly includes aircraft layer 2.
    private Transform atici;
    private Saglik hedef;
    private Vector3 yon;
    private float yas;
    private bool harcandi;
    public float SonAdimMesafesi { get; private set; }
    /// <summary>Bölüm 7 nesne havuzu: atanırsa mermi yok edilmez, havuza geri verilir. Boşsa eski davranış (Destroy).</summary>
    public System.Action<Mermi> Geri;
    void Sonlandir(){if(Geri!=null)Geri(this);else Destroy(gameObject);}
    public void Baslat(Transform kaynak,Saglik ucak,Vector3 direction)
    {
        atici=kaynak;hedef=ucak;yon=direction.normalized;yas=0;harcandi=false;
        if(yon.sqrMagnitude>.5f)transform.rotation=Quaternion.LookRotation(yon);
    }
    private bool Kendisi(Collider c)=>c.transform.IsChildOf(transform)||(atici!=null&&c.transform.IsChildOf(atici));
    private void FixedUpdate(){Ilerle(Time.fixedDeltaTime);}
    public void Ilerle(float dt)
    {
        if(harcandi)return;
        dt=Mathf.Max(0,dt);SonAdimMesafesi=Hiz*dt;
        if(yon.sqrMagnitude<.5f){Bitir();return;}
        Vector3 start=transform.position;
        bool found=Physics.Raycast(start,yon,out var hit,SonAdimMesafesi,carpismaMaskesi,QueryTriggerInteraction.Ignore);
        if(found&&Kendisi(hit.collider))
        {
            // A shared actor layer cannot be removed: shooter AND aircraft are layer 2.
            // Re-query the full segment and choose the closest non-shooter hit.
            found=false;float nearest=float.PositiveInfinity;
            foreach(var candidate in Physics.RaycastAll(start,yon,SonAdimMesafesi,carpismaMaskesi,QueryTriggerInteraction.Ignore))
                if(!Kendisi(candidate.collider)&&candidate.distance<nearest){nearest=candidate.distance;hit=candidate;found=true;}
        }
        if(found)
        {
            harcandi=true;transform.position=hit.point;
            var health=hit.collider.GetComponentInParent<Saglik>();
            if(hedef!=null&&health==hedef)health.Vur(Mathf.Max(0,hasar));
            Sonlandir();return;
        }
        transform.position=start+yon*SonAdimMesafesi;
        yas+=dt;if(yas>=omur)Bitir();
    }
    private void Bitir(){harcandi=true;Sonlandir();}
}
