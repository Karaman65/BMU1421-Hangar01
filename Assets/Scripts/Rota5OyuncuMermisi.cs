using UnityEngine;
// Player ammunition only. Reuses the existing complete-segment sweep; no bomb/score API calls.
public sealed class Rota5OyuncuMermisi:MonoBehaviour {
 public Transform sahip;public Vector3 hiz;public int hasar=12;public float omur=2;public LayerMask maske=~0;
 [Min(.02f)]public float izGenisligi=.14f;[Min(.1f)]public float izUzunlugu=12;
 [Min(.02f)]public float izOmru=.8f;public Material duman;
 public event System.Action<Rota5TopHasari,int,Vector3> HasarVerildi;
 public event System.Action<Rota5MuhimmatDeposu,int,Vector3> DepoHasarVerildi;
 public Rota5IsabetEfektleri yuzeyEfekti;
 public Vector3 SonIsabet {get;private set;}
 public Material efekt;public Rota5GorevYoneticisi gorev;
 public bool Isabet{get;private set;}public float SonAdim{get;private set;}
 float yas,alinanYol;bool bitti;LineRenderer iz;float donus=-1;
 /// <summary>Bölüm 7 nesne havuzu: atanırsa mermi yok edilmez, havuza geri verilir. Boşsa eski davranış (Destroy).</summary>
 public System.Action<Rota5OyuncuMermisi> Geri;
 /// <summary>Havuzdan yeniden kullanılırken: durum ve eski olay abonelikleri sıfırlanır.</summary>
 public void Hazirla(){yas=0;alinanYol=0;bitti=false;donus=-1;Isabet=false;HasarVerildi=null;DepoHasarVerildi=null;}
 void Sonlandir(float gecikme){if(Geri==null){Destroy(gameObject,gecikme);return;}if(gecikme<=0)Geri(this);else donus=gecikme;}
 void Awake(){iz=GetComponent<LineRenderer>();}
 void OnEnable(){if(iz==null)iz=GetComponent<LineRenderer>();if(iz!=null){iz.startWidth=izGenisligi;iz.endWidth=izGenisligi*.15f;iz.SetPosition(0,transform.position);iz.SetPosition(1,transform.position);}}
 void IzCiz(Vector3 point){if(iz==null)return;iz.enabled=yas<=izOmru;iz.SetPosition(0,point);iz.SetPosition(1,point-hiz.normalized*Mathf.Min(izUzunlugu,alinanYol));}
 void FixedUpdate(){if(bitti&&donus>0){donus-=Time.fixedDeltaTime;if(donus<=0){donus=-1;Geri?.Invoke(this);}return;}Ilerle(Time.fixedDeltaTime);}
 public void Ilerle(float dt){if(bitti)return;if(gorev!=null&&gorev.Bitti){Bitir();return;}
 Vector3 p=transform.position,delta=hiz*Mathf.Max(0,dt);SonAdim=delta.magnitude;
 if(Bomba.Tara(p,delta,sahip,maske,out var hit)){
 Isabet=true;SonIsabet=hit.point;transform.position=hit.point;alinanYol+=hit.distance;IzCiz(hit.point);
 // Explicit receiver paths: existing depot event owns mission points. Never award score here.
 var target=hit.collider.GetComponentInParent<Rota5TopHasari>();
 int applied=target!=null?target.Vur(hasar):0;
 if(applied>0)HasarVerildi?.Invoke(target,applied,hit.point);
 if(target==null){var depot=hit.collider.GetComponentInParent<Rota5MuhimmatDeposu>();if(depot!=null){int damage=depot.MermiVur(hasar);if(damage>0)DepoHasarVerildi?.Invoke(depot,damage,hit.point);}}
#if UNITY_EDITOR
 Debug.DrawRay(hit.point,hit.normal*2,Color.yellow,1);
#endif
 if(yuzeyEfekti==null)yuzeyEfekti=FindFirstObjectByType<Rota5IsabetEfektleri>();if(yuzeyEfekti!=null)yuzeyEfekti.Isabet(hit);bitti=true;Sonlandir(.04f);return;}
 transform.position=p+delta;alinanYol+=delta.magnitude;IzCiz(transform.position);
 yas+=dt;if(yas>=omur)Bitir();}
#if UNITY_EDITOR
 void OnDrawGizmosSelected(){Gizmos.color=Color.yellow;if(Isabet){Gizmos.DrawWireSphere(SonIsabet,.3f);}else{Gizmos.DrawRay(transform.position,hiz.normalized*15);}}
#endif
 void Bitir(){bitti=true;Sonlandir(0);}
}
