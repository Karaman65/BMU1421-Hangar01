using UnityEngine;

// Used only by Rota5. The original Radar keeps its geometric behavior elsewhere.
public sealed class Rota5Radar : Radar
{
    public LayerMask engelMaskesi = 1; // Default; actor hierarchies use Ignore Raycast.
    public Vector3 gozOffset = new Vector3(0,2.5f,0);
    public Vector3 hedefOffset = Vector3.up;
    [SerializeField] private bool konide;
    [SerializeField] private bool engelli;
    [SerializeField] private Collider engel;
    public bool Konide => konide;
    public bool Engelli => engelli;
    private Transform cachedTarget;
    private Collider[] ownColliders, targetColliders;
    public int EtkinEngelMaskesi
    {
        get
        {
            if(ownColliders==null || cachedTarget!=hedef)
            {
                ownColliders=GetComponentsInChildren<Collider>(true);
                targetColliders=hedef!=null?hedef.GetComponentsInChildren<Collider>(true):new Collider[0];cachedTarget=hedef;
            }
            int mask=engelMaskesi.value & ~(1<<gameObject.layer);
            if(hedef!=null)mask &= ~(1<<hedef.gameObject.layer);
            foreach(var c in ownColliders)if(c!=null)mask &= ~(1<<c.gameObject.layer);
            foreach(var c in targetColliders)if(c!=null)mask &= ~(1<<c.gameObject.layer);
            return mask;
        }
    }
    public void Yenile() { base.Update(); }
    protected override bool HedefiKontrolEt(out float yanTaraf)
    {
        yanTaraf=0;konide=false;engelli=false;engel=null;
        if(hedef==null)return false;
        Vector3 origin=transform.TransformPoint(gozOffset),end=hedef.position+hedefOffset;
        Vector3 difference=end-origin;float distance=difference.magnitude;
        if(distance<.001f){konide=true;return true;}
        Vector3 direction=difference/distance;
        yanTaraf=Vector3.Dot(Vector3.Cross(transform.forward,direction),transform.up);
        konide=distance<=Mathf.Max(0,menzil) && Vector3.Dot(transform.forward,direction)>=Mathf.Cos(Mathf.Clamp(yarimAci,0,180)*Mathf.Deg2Rad);
        if(!konide)return false;
        // Ignore triggers. Both complete actor hierarchies are excluded by layer.
        engelli=Physics.Raycast(origin,direction,out var hit,distance,EtkinEngelMaskesi,QueryTriggerInteraction.Ignore);
        if(engelli)engel=hit.collider;
        return !engelli;
    }
    protected override void OnDisable() {base.OnDisable();konide=false;engelli=false;engel=null;}
    protected override void OnDrawGizmos()
    {
        bool visible=HedefiKontrolEt(out _);var old=Gizmos.color;
        var origin=transform.TransformPoint(gozOffset);
        Gizmos.color=Color.cyan;Gizmos.DrawLine(origin,origin+transform.forward*menzil);
        if(hedef!=null)
        {
            Gizmos.color=visible?Color.green:konide?Color.yellow:Color.red;
            Gizmos.DrawLine(origin,hedef.position+hedefOffset);Gizmos.DrawWireSphere(hedef.position+hedefOffset,3);
        }
        Gizmos.color=old;
    }
}
