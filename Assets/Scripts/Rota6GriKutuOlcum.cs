using UnityEngine;
// H6 measurement only. No night, searchlight AI, bridge damage or score system.
public sealed class Rota6GriKutuOlcum:MonoBehaviour {
 public Rota4UcakKontrol ucak;public Transform pist,kopru;public float kopruYaricapi=180,donusYaricapi=100;
 public bool Olculuyor{get;private set;}public bool KopruyeUlasti{get;private set;}public bool Tamamlandi{get;private set;}
 public float Sure{get;private set;}public float Yol{get;private set;}public float EnYuksekHiz{get;private set;}
 Vector3 onceki;float baslangic;
 public void Sifirla(){Olculuyor=KopruyeUlasti=Tamamlandi=false;Sure=Yol=EnYuksekHiz=0;onceki=ucak.transform.position;}
 void Start(){Sifirla();}
 void Update(){if(ucak==null||Tamamlandi)return;var p=ucak.transform.position;
 if(!Olculuyor&&!ucak.Yerde&&Vector3.Distance(p,pist.position)>20){Olculuyor=true;baslangic=Time.time;onceki=p;}
 if(!Olculuyor)return;Sure=Time.time-baslangic;Yol+=Vector3.Distance(p,onceki);onceki=p;EnYuksekHiz=Mathf.Max(EnYuksekHiz,ucak.Hiz);
 if(Vector2.Distance(new Vector2(p.x,p.z),new Vector2(kopru.position.x,kopru.position.z))<kopruYaricapi)KopruyeUlasti=true;
 if(KopruyeUlasti&&Vector2.Distance(new Vector2(p.x,p.z),new Vector2(pist.position.x,pist.position.z))<donusYaricapi){Tamamlandi=true;Olculuyor=false;Debug.Log($"H6 greybox roundtrip: {Sure:F2}s, {Yol:F1}m, max {EnYuksekHiz:F2}m/s");}}
 void OnGUI(){GUI.Box(new Rect(16,16,490,126),"H6 - GRI KUTU / GECE VE GOREV MANTIGI HENUZ YOK");GUI.Label(new Rect(28,43,465,24),$"Sure {Sure:F1}s | Yol {Yol:F0}m | Hiz {(ucak!=null?ucak.Hiz:0):F1}m/s");GUI.Label(new Rect(28,67,465,24),KopruyeUlasti?"Kopru ziyaret edildi - piste don":"Kopruye uc; tepeler120m, orta irtifa200m");if(GUI.Button(new Rect(28,100,160,27),"Olcumu sifirla"))Sifirla();GUI.Label(new Rect(200,100,285,24),Tamamlandi?"TUR TAMAM - SONUCU FORMA YAZ":"W/Shift gaz; oklar pitch; A/D donus");}
}
