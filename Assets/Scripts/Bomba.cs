using System;
using UnityEngine;

public sealed class Bomba : MonoBehaviour
{
    [Min(.1f)] public float maksOmur=25;
    public LayerMask carpismaMaskesi=~0;
    public Vector3 Hiz { get; private set; }
    public int AdimSayisi { get; private set; }
    public event Action<RaycastHit> Carpisti;
    private Transform sahip;
    private float yas;
    private bool bitti;
    public void Baslat(Transform kaynak,Vector3 hiz){sahip=kaynak;Hiz=hiz;yas=0;bitti=false;AdimSayisi=0;}
    /// <summary>Bölüm 4 güdümlü bomba: uçuş sırasında hızı düzeltir. Yerçekimi adımı değişmez.</summary>
    public void HizAyarla(Vector3 hiz){if(!bitti)Hiz=hiz;}
    /// <summary>Bölüm 4 yakınlık tapası: bombayı verilen isabetle hemen patlatır.</summary>
    public void Carp(RaycastHit hit){if(bitti)return;bitti=true;transform.position=hit.point;Carpisti?.Invoke(hit);Destroy(gameObject);}
    public static void Euler(ref Vector3 position,ref Vector3 velocity,Vector3 gravity,float dt)
    {
        velocity+=gravity*dt;position+=velocity*dt; // semi-implicit Euler, order matters
    }
    public static bool Tara(Vector3 start,Vector3 delta,Transform owner,int mask,out RaycastHit hit)
    {
        hit=default;float distance=delta.magnitude;if(distance<.000001f)return false;
        var direction=delta/distance;
        if(!Physics.Raycast(start,direction,out hit,distance,mask,QueryTriggerInteraction.Ignore))return false;
        if(owner==null||!hit.collider.transform.IsChildOf(owner))return true;
        bool found=false;float nearest=float.PositiveInfinity;
        foreach(var h in Physics.RaycastAll(start,direction,distance,mask,QueryTriggerInteraction.Ignore))
            if(!h.collider.transform.IsChildOf(owner)&&h.distance<nearest){nearest=h.distance;hit=h;found=true;}
        return found;
    }
    public static bool TahminEt(Vector3 position,Vector3 velocity,Transform owner,int mask,float dt,int steps,out RaycastHit hit,out float time)
    {
        hit=default;time=0;if(dt<=0)return false;
        for(int i=0;i<steps;i++)
        {
            Vector3 next=position;Euler(ref next,ref velocity,Physics.gravity,dt);
            if(Tara(position,next-position,owner,mask,out hit)){time=(i+hit.distance/Mathf.Max(.000001f,(next-position).magnitude))*dt;return true;}
            position=next;
        }
        return false;
    }
    private void FixedUpdate()
    {
        if(bitti)return;
        Vector3 next=transform.position,velocity=Hiz;Euler(ref next,ref velocity,Physics.gravity,Time.fixedDeltaTime);Hiz=velocity;AdimSayisi++;
        if(Tara(transform.position,next-transform.position,sahip,carpismaMaskesi,out var hit))
        {bitti=true;transform.position=hit.point;Carpisti?.Invoke(hit);Destroy(gameObject);return;}
        transform.position=next;
        if(velocity.sqrMagnitude>.001f)transform.rotation=Quaternion.LookRotation(velocity);
        yas+=Time.fixedDeltaTime;if(yas>=maksOmur){bitti=true;Destroy(gameObject);}
    }
}
