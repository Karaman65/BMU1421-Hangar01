#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
public sealed class Rota5SilahNisanKontrolu:MonoBehaviour {
 int failures;const string D="GunAimChecks/";
 void Check(bool ok,string msg){File.AppendAllText(D+"play.txt",(ok?"PASS: ":"FAIL: ")+msg+"\n");if(!ok)failures++;}
 IEnumerator Start(){DontDestroyOnLoad(gameObject);Directory.CreateDirectory(D);File.WriteAllText(D+"play.txt","Automated Play ballistic fixtures + actual rendered frames. Not human aiming test.\n");var it=Run();while(true){bool n;object v=null;try{n=it.MoveNext();if(n)v=it.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!n)break;yield return v;}File.WriteAllText(D+"done.txt","failures="+failures);}
 void Shot(Rota5KanatSilahlari g)=>typeof(Rota5KanatSilahlari).GetMethod("Ates",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(g,null);
 void Picture(string name){var hud=FindFirstObjectByType<Rota5GorevHUD>();var gun=FindFirstObjectByType<Rota5KanatSilahlari>();hud.kamera.transform.position=gun.ucak.fizikKoku.position+new Vector3(0,4,-13);hud.kamera.transform.LookAt(gun.NisanNoktasi);FindFirstObjectByType<Rota5SilahGeriBildirim>().SendMessage("LateUpdate");typeof(Rota5BombaKameraKontrolu).GetMethod("Snapshot",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{hud.kamera,hud.GetComponent<Canvas>(),FindFirstObjectByType<Rota5BombaKamerasi>(),D+name});}
 IEnumerator Run(){yield return null;var g=FindFirstObjectByType<Rota5KanatSilahlari>();var m=g.gorev;var fb=FindFirstObjectByType<Rota5SilahGeriBildirim>();
 Check(g.yakinsamaMesafesi==200&&g.namlular.All(x=>x.IsChildOf(g.ucak.fizikKoku)),"200m convergence and physical wing muzzles");
 // Static ballistic stand in the real scene. No saved aircraft/mission settings changed.
 m.ucus.enabled=false;m.kaza.enabled=false;m.ucak.govde.isKinematic=true;m.ucak.govde.interpolation=RigidbodyInterpolation.None;m.ucak.govde.position=new Vector3(10000,1000,10000);m.ucak.govde.rotation=Quaternion.identity;m.ucak.fizikKoku.SetPositionAndRotation(new Vector3(10000,1000,10000),Quaternion.identity);Physics.SyncTransforms();yield return null;
 var camera=FindFirstObjectByType<Rota5GorevHUD>().kamera;var follow=camera.GetComponent<UcakTakipKamerasi>();if(follow!=null)follow.enabled=false;camera.transform.position=m.ucak.fizikKoku.position+new Vector3(0,4,-13);camera.transform.LookAt(g.NisanNoktasi);
 Physics.SyncTransforms();
 foreach(float distance in new[]{100f,200f}){
  var target=GameObject.CreatePrimitive(PrimitiveType.Cube);target.name="AA ballistic fixture "+distance;target.transform.position=m.ucak.fizikKoku.position+new Vector3(0,1.23f,distance);target.transform.localScale=new Vector3(distance==100?5:2,3,.5f);var hp=target.AddComponent<Rota5TopHasari>();Physics.SyncTransforms();
  var paths=g.namlular.Select(x=>{var velocity=g.MermiHizi(x);return x.position+velocity*((distance-x.localPosition.z)/velocity.z);}).ToArray();
  Check(paths.All(p=>Mathf.Abs(p.y-target.transform.position.y)<.001f)&&Mathf.Abs(paths[0].x-paths[1].x)<(distance==100?3.1f:.002f),"Actual rays at "+distance+"m separation="+Vector3.Distance(paths[0],paths[1]).ToString("F3"));
  int confirms=fb.OnaySayisi;Shot(g);Shot(g);yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();yield return null;
  var bullets=FindObjectsByType<Rota5OyuncuMermisi>(FindObjectsSortMode.None).Where(b=>!b.Isabet).ToArray();Check(bullets.Length>=2&&bullets.All(b=>b.GetComponent<LineRenderer>().startWidth>=.14f),"Visible physical tracer widths "+distance);
  foreach(var b in bullets){var line=b.GetComponent<LineRenderer>();Check(Vector3.Cross(line.GetPosition(0)-line.GetPosition(1),b.hiz.normalized).magnitude<.001f,"Streak lies on actual path");}
  Picture("tracers-"+distance+".png");float limit=Time.time+1;while(hp.Can==120&&Time.time<limit)yield return null;yield return null;
  Check(hp.Can==96&&fb.OnaySayisi==confirms+2,"Two actual hits reduce HP and confirm only real damage at "+distance+"m");Picture("hits-"+distance+".png");
  for(int i=0;i<8;i++)Shot(g);yield return new WaitForSeconds(.4f);Check(hp.Imha&&FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Any(p=>p.name=="Rota5_AAWreckSmoke"),"Destruction smoke "+distance);Picture("destroyed-"+distance+".png");
  confirms=fb.OnaySayisi;Shot(g);yield return new WaitForSeconds(.35f);Check(fb.OnaySayisi==confirms,"Wreck hit is not confirmed damage");Destroy(target);yield return null;
 }
 // Real Unity TerrainCollider, slope crossing the ray before the receiver.
 var td=new TerrainData();td.heightmapResolution=33;td.size=new Vector3(20,10,20);var heights=new float[33,33];for(int z=0;z<33;z++)for(int x=0;x<33;x++)heights[z,x]=z/32f;td.SetHeights(0,0,heights);var terrain=Terrain.CreateTerrainGameObject(td);terrain.transform.position=new Vector3(9990,995,10030);
 var blocked=GameObject.CreatePrimitive(PrimitiveType.Cube);blocked.transform.position=new Vector3(10000,1001.23f,10100);blocked.transform.localScale=new Vector3(5,3,1);var blockedHp=blocked.AddComponent<Rota5TopHasari>();Physics.SyncTransforms();int count=fb.OnaySayisi;Shot(g);Shot(g);yield return new WaitForSeconds(.4f);
 Check(blockedHp.Can==120&&fb.OnaySayisi==count,"TerrainCollider blocks bullets and suppresses enemy hit marker");Destroy(terrain);Destroy(td);Destroy(blocked);
 Check(m.Puan==0&&m.yuk.Kalan==2&&m.depolar.All(x=>!x.YokEdildi),"Score/bombs/objectives unchanged");
 UnityEngine.SceneManagement.SceneManager.LoadScene(HangarAnaMenu.Level2);yield return null;yield return null;
 File.Delete("GunChecks/done.txt");new GameObject("Existing gun regression").AddComponent<Rota5KanatSilahKontrolu>();float end=Time.realtimeSinceStartup+90;while(!File.Exists("GunChecks/done.txt")&&Time.realtimeSinceStartup<end)yield return null;Check(File.Exists("GunChecks/done.txt")&&File.ReadAllText("GunChecks/done.txt").Contains("failures=0"),"Existing F/turn/dive/AA/depot/bomb/mission regression suite");
 }
}
#endif
