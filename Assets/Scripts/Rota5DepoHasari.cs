using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Bomba))]
public sealed class Rota5DepoHasari : MonoBehaviour
{
    [Min(0)] public float yaricap=12;
    [Min(0)] public int hasar=100;
    public LayerMask engelMaskesi=1;
    Bomba bomba;bool uygulandi;
    void OnEnable(){bomba=GetComponent<Bomba>();bomba.Carpisti+=Patla;}
    void OnDisable(){if(bomba!=null)bomba.Carpisti-=Patla;}
    void Patla(RaycastHit impact)
    {
        if(uygulandi)return;uygulandi=true;
        var hitDepots=new HashSet<Rota5MuhimmatDeposu>();
        Vector3 origin=impact.point+impact.normal*.08f;
        foreach(var collider in Physics.OverlapSphere(impact.point,yaricap,~0,QueryTriggerInteraction.Ignore))
        {
            var depot=collider.GetComponentInParent<Rota5MuhimmatDeposu>();
            if(depot==null||depot.YokEdildi||hitDepots.Contains(depot))continue;
            Vector3 point=collider.ClosestPoint(origin),delta=point-origin;
            bool blocked=delta.sqrMagnitude>.0001f&&Physics.Raycast(origin,delta.normalized,out var blocker,delta.magnitude+.02f,engelMaskesi,QueryTriggerInteraction.Ignore)
                &&!blocker.transform.IsChildOf(depot.transform);
            if(blocked)continue;
            hitDepots.Add(depot);depot.BombaVur(hasar);
        }
    }
}
