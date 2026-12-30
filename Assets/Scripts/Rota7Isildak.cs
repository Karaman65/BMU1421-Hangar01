using UnityEngine;
public sealed class Rota7Isildak:MonoBehaviour {
 public Rota7Gorev gorev;public SesDinleyici ses;public UcakSesGecmisi gecmis;public Transform baslik;public Light spot;public Renderer huzme;
 public float menzil=1200,yarimAci=8,taramaHizi=3,donusHizi=18,oncuSaniye=2.5f;public bool Aydinlatiyor{get;private set;}
 void Awake(){if(baslik!=null&&gorev!=null){baslik.SetParent(gorev.transform,true);baslik.localScale=Vector3.one;}}
 public bool Gorur(Vector3 position){Vector3 d=position-baslik.position;if(d.magnitude>menzil||d.sqrMagnitude<1||gorev.Bulutta(position))return false;if(Vector3.Dot(baslik.forward,d.normalized)<Mathf.Cos(yarimAci*Mathf.Deg2Rad))return false;int mask=(1<<LayerMask.NameToLayer("Arazi"))|1;return !Bomba.Tara(baslik.position,d,transform,mask,out _);}
 void LateUpdate(){if(gorev.Bitti)return;bool on=gorev.Gece;spot.enabled=on;huzme.enabled=on;if(!on){Aydinlatiyor=false;return;}
 Aydinlatiyor=Gorur(gorev.ucus.transform.position);Vector3 target;bool information=false;
 if(Aydinlatiyor||gorev.Isikta){target=gorev.ucus.transform.position+gorev.ucak.govde.linearVelocity*oncuSaniye;information=true;}
 else if(ses!=null&&ses.Duyuyor){Vector3 velocity=Vector3.zero;double t=Time.timeAsDouble-ses.Gecikme;if(gecmis.Ornekle(t,out var p,out _)&&gecmis.Ornekle(t-.1,out var prior,out _))velocity=(p-prior)/.1f;target=ses.DuyulanKonum+velocity*(ses.Gecikme+oncuSaniye);information=true;}
 else target=baslik.position+baslik.forward*menzil;
 if(information){var d=target-baslik.position;if(d.sqrMagnitude>1)baslik.rotation=Quaternion.RotateTowards(baslik.rotation,Quaternion.LookRotation(d),donusHizi*Time.deltaTime);}
 else baslik.Rotate(Vector3.up,taramaHizi*Time.deltaTime,Space.World);float length=menzil;if(Bomba.Tara(baslik.position,baslik.forward*menzil,transform,(1<<LayerMask.NameToLayer("Arazi"))|1,out var stop))length=stop.distance;huzme.transform.localScale=Vector3.one*Mathf.Clamp(length/1200,.001f,1); }
 void OnDisable(){Aydinlatiyor=false;if(spot!=null)spot.enabled=false;if(huzme!=null)huzme.enabled=false;}
}
