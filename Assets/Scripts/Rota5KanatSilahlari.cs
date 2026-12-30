using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
// Presentation and fire input only; never alters aircraft forces, bombs or mission rewards.
[DisallowMultipleComponent]
public sealed class Rota5KanatSilahlari:MonoBehaviour {
 public Rota5UcakReferansi ucak;public Rota5GorevYoneticisi gorev;
 public Transform[] namlular;public ParticleSystem[] parlamalar;public Rota5OyuncuMermisi prefab;public AudioSource ses;
 public string atesBinding="<Keyboard>/f";[Range(2,30)]public float saniyedeMermi=16;public float mermiHizi=780;public int hasar=12;
 [Range(50,600)]public float yakinsamaMesafesi=200;
 public Vector3 NisanNoktasi=>ucak.fizikKoku.position+ucak.fizikKoku.up*1.23f+ucak.fizikKoku.forward*yakinsamaMesafesi;
 public event System.Action<Rota5TopHasari,int,Vector3> IsabetOnaylandi;
 public Vector3 MermiHizi(Transform muzzle){var u=(NisanNoktasi-muzzle.position).normalized;var inherited=ucak.BirakmaHizi(muzzle.position);float along=Vector3.Dot(inherited,u);float perpendicular=inherited.sqrMagnitude-along*along;
 return u*(along+Mathf.Sqrt(Mathf.Max(1,mermiHizi*mermiHizi-perpendicular)));}
 public event System.Action<Rota5MuhimmatDeposu,int,Vector3> DepoIsabetOnaylandi;
 /// <summary>Bölüm 7 nesne havuzu: atanırsa mermi havuzdan alınır. Boşsa eski davranış (Instantiate).</summary>
 public System.Func<Vector3,Quaternion,Rota5OyuncuMermisi> MermiAl;
 public int AtisSayisi{get;private set;}public int SonNamlu{get;private set;}public bool Basili=>action!=null&&action.IsPressed();
 InputAction action;float bekleme;int siradaki;AudioClip clip;
 void Awake(){clip=AudioClip.Create("Procedural short gun report",4410,1,44100,false);var data=new float[4410];var random=new System.Random(1421);for(int i=0;i<data.Length;i++){float t=i/44100f;data[i]=(float)((random.NextDouble()*2-1)*.65+Mathf.Sin(t*190*2*Mathf.PI)*.35)*Mathf.Exp(-t*65)*.65f;}clip.SetData(data,0);}
 void OnEnable(){if(action==null)action=new InputAction("Rota5WingGuns",InputActionType.Button,atesBinding);action.Enable();bekleme=0;}
 void OnDisable(){action?.Disable();if(ses!=null)ses.Stop();}
 void OnDestroy(){action?.Dispose();if(clip!=null)Destroy(clip);}
 void FixedUpdate(){if(!Basili||Time.timeScale<=0||gorev==null||gorev.Bitti||ucak==null||ucak.kontrol==null||!ucak.kontrol.isActiveAndEnabled||ucak.saglik.Can<=0){bekleme=0;return;}
 bekleme-=Time.fixedDeltaTime;if(bekleme>0)return;bekleme+=1/Mathf.Max(1,saniyedeMermi);Ates();}
 void Ates(){if(prefab==null||namlular==null||namlular.Length==0)return;int index=siradaki++%namlular.Length;var muzzle=namlular[index];if(muzzle==null)return;
 Vector3 velocity=MermiHizi(muzzle);Vector3 direction=velocity.normalized;var b=MermiAl!=null?MermiAl(muzzle.position,Quaternion.LookRotation(direction)):Instantiate(prefab,muzzle.position,Quaternion.LookRotation(direction));if(MermiAl==null)SceneManager.MoveGameObjectToScene(b.gameObject,gameObject.scene);
 b.sahip=ucak.fizikKoku;b.hiz=velocity;b.HasarVerildi+=Hasar;b.DepoHasarVerildi+=DepoHasar;b.hasar=hasar;b.gorev=gorev;
 if(parlamalar!=null&&index<parlamalar.Length&&parlamalar[index]!=null)parlamalar[index].Play();if(ses!=null&&clip!=null)ses.PlayOneShot(clip,.32f);SonNamlu=index;AtisSayisi++;}
 void DepoHasar(Rota5MuhimmatDeposu depot,int damage,Vector3 point){DepoIsabetOnaylandi?.Invoke(depot,damage,point);}
 void Hasar(Rota5TopHasari target,int damage,Vector3 point){IsabetOnaylandi?.Invoke(target,damage,point);}
#if UNITY_EDITOR
 void OnDrawGizmosSelected(){if(ucak==null||ucak.fizikKoku==null||namlular==null)return;Gizmos.color=Color.cyan;foreach(var m in namlular)if(m!=null)Gizmos.DrawLine(m.position,NisanNoktasi);Gizmos.DrawWireSphere(NisanNoktasi,1);}
#endif
}
