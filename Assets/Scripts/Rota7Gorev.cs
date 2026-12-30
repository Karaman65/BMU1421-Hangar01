using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public sealed class Rota7Gorev:MonoBehaviour {
 public Rota4UcakKontrol ucus;public Rota5UcakReferansi ucak;public Rota4CrashDetector kaza;public BombaYuku yuk;public Rota7Kopru kopru;public Transform pist;public TopcuAtes[] toplar;public Rota7Isildak[] isiklar;public Renderer[] bulutlar;public Light gunes;
 public float geceSuresi=180,sonSure=270,ikmalBekleme=3,ikmalHizi=3;public float yuksekIrtifa=300;
 public float Sure{get;private set;}public float Kalan=>Mathf.Max(0,sonSure-Sure);public bool Gece=>Sure<geceSuresi;
 public bool Bitti{get;private set;}public bool Kazandi{get;private set;}public string Neden{get;private set;}public int IkmalSayisi{get;private set;}
 public bool Isikta{get{if(isiklar!=null)foreach(var i in isiklar)if(i!=null&&i.Aydinlatiyor)return true;return false;}}
 public float SafakT{get;private set;}
 public event Action Degisti;float bekleme;bool ayrildi;
 void OnEnable(){ucak.saglik.Oldu+=Oldu;if(kaza!=null)kaza.Crashed+=Kaza;}
 void OnDisable(){if(ucak!=null&&ucak.saglik!=null)ucak.saglik.Oldu-=Oldu;if(kaza!=null)kaza.Crashed-=Kaza;}
 void Oldu()=>Bitir(false,"UÇAK VURULDU");void Kaza(string s)=>Bitir(false,"ÇAKILDIN: "+s);
 public bool Bulutta(Vector3 p){if(p.y<yuksekIrtifa)return false;foreach(var cloud in bulutlar){var b=cloud.bounds;if(p.x>=b.min.x&&p.x<=b.max.x&&p.z>=b.min.z&&p.z<=b.max.z)return true;}return false;}
 void Update(){Guncelle(Time.deltaTime);}
 public void Guncelle(float dt){if(Bitti)return;Sure+=Mathf.Max(0,dt);float dawn=Mathf.SmoothStep(0,1,Mathf.Clamp01((Sure-geceSuresi)/8));SafakT=dawn;if(gunes!=null){gunes.intensity=Mathf.Lerp(.22f,.85f,dawn);gunes.color=Color.Lerp(new Color(.624f,.706f,.851f),new Color(1,.88f,.7f),dawn);gunes.transform.rotation=Quaternion.Slerp(Quaternion.Euler(25,-30,0),Quaternion.Euler(18,-70,0),dawn);}RenderSettings.ambientLight=Color.Lerp(new Color(.1f,.14f,.23f),new Color(.5f,.52f,.57f),dawn);if(Camera.main!=null)Camera.main.backgroundColor=Color.Lerp(new Color(.043f,.078f,.141f),new Color(.48f,.59f,.7f),dawn);RenderSettings.fogColor=Color.Lerp(new Color(.043f,.078f,.141f),new Color(.53f,.63f,.7f),dawn);
 Vector3 local=pist.InverseTransformPoint(ucus.transform.position);bool ground=ucak.Agl(out float agl);if(!ucus.Yerde&&ground&&agl>5&&new Vector2(local.x*pist.lossyScale.x,local.z*pist.lossyScale.z).magnitude>200)ayrildi=true;
 // Runway itself is a scaled600x2x60 cube. Use its actual unit box footprint.
 bool atBase=Mathf.Abs(local.x)<.5f&&Mathf.Abs(local.z)<.5f&&ucus.Yerde&&ground&&agl<3&&Vector3.Angle(ucus.transform.up,Vector3.up)<18;
 if(kopru.Yikildi&&atBase&&ucus.Hiz<=12){Bitir(true,"KÖPRÜ İMHA EDİLDİ - ÜSSE DÖNDÜN");return;}
 bool refill=ayrildi&&atBase&&ucus.Hiz<=ikmalHizi&&yuk.Kalan==0;bekleme=refill?bekleme+Mathf.Max(0,dt):0;
 if(bekleme>=ikmalBekleme&&yuk.IkmalEt()){IkmalSayisi++;ayrildi=false;bekleme=0;Degisti?.Invoke();}
 if(Sure>=sonSure)Bitir(false,"SÜRE DOLDU - ŞAFAKTAN SONRA ÜSSE DÖNEMEDİN");}
 public void Bitir(bool success,string reason){if(Bitti)return;Bitti=true;Kazandi=success;Neden=reason;ucus.enabled=false;yuk.enabled=false;if(kaza!=null)kaza.enabled=false;var rb=ucak.govde;if(!rb.isKinematic){rb.linearVelocity=rb.angularVelocity=Vector3.zero;}rb.isKinematic=true;foreach(var t in toplar)if(t!=null)t.enabled=false;foreach(var i in isiklar)if(i!=null)i.enabled=false;foreach(var root in gameObject.scene.GetRootGameObjects()){foreach(var b in root.GetComponentsInChildren<Bomba>())Destroy(b.gameObject);foreach(var m in root.GetComponentsInChildren<Mermi>())Destroy(m.gameObject);}Degisti?.Invoke();}
 public void Yeniden(){if(!Application.CanStreamedLevelBeLoaded(gameObject.scene.path)){Debug.LogError("Bölüm3 Build listesinde yok");return;}Time.timeScale=1;SceneManager.LoadScene(gameObject.scene.path);}
}
