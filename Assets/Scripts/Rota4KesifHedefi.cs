using System;
using UnityEngine;

// Week 4 KesifHedefi pattern adapted to Rota4's Rigidbody pilot, without changing the course script.
[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public sealed class Rota4KesifHedefi : MonoBehaviour
{
    public Rota4UcakKontrol aircraft;
    public event Action<Rota4KesifHedefi> Fotograflandi;
    public bool Alindi { get; private set; }
    private void Awake() { Alindi=false;GetComponent<BoxCollider>().enabled=true; }
    private void OnTriggerEnter(Collider other)
    {
        if(Alindi || other == null) return;
        var pilot=other.GetComponentInParent<Rota4UcakKontrol>();
        if(pilot == null || pilot != aircraft || !pilot.isActiveAndEnabled || pilot.gameObject.scene != gameObject.scene) return;
        Alindi=true;
        GetComponent<BoxCollider>().enabled=false;
        Fotograflandi?.Invoke(this);
    }
    private void OnDrawGizmosSelected()
    {
        var box=GetComponent<BoxCollider>();if(box==null)return;
        var matrix=Gizmos.matrix;var color=Gizmos.color;
        Gizmos.matrix=transform.localToWorldMatrix;Gizmos.color=new Color(.9f,.78f,.35f,.7f);
        Gizmos.DrawWireCube(box.center,box.size);Gizmos.matrix=matrix;Gizmos.color=color;
    }
}
