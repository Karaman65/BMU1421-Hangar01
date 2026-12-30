#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public sealed class Rota5KanatSilahKontrolu:MonoBehaviour {
 int failures;const string Dir="GunChecks/";
 void Check(bool ok,string text){File.AppendAllText(Dir+"play.txt",(ok?"PASS: ":"FAIL: ")+text+"\n");if(!ok)failures++;}
 IEnumerator Start(){DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"play.txt","Unity Play Mode controlled firing/collision fixtures, not manual flight or audio listening.\n");var it=Run();while(true){object value=null;bool next;try{next=it.MoveNext();if(next)value=it.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}File.WriteAllText(Dir+"done.txt","failures="+failures);}
 IEnumerator Run(){yield return null;var gun=FindFirstObjectByType<Rota5KanatSilahlari>();var mission=gun.gorev;var pip=FindFirstObjectByType<Rota5BombaKamerasi>();
 Check(gun.namlular.Length==2&&gun.parlamalar.Length==2&&gun.namlular[0].localPosition.x<0&&gun.namlular[1].localPosition.x>0,"Two separate wing muzzles with flashes");
 Check(mission.toplar.Length==3&&mission.depolar.Length==4&&mission.yuk.Kalan==2&&mission.baslangicSuresi==180,"Original mission configuration retained");
 Check(pip!=null&&pip.acik&&mission.yuk.birakmaTusu==Key.B&&pip.acmaKapamaBinding=="<Keyboard>/v","B bombs and V inset bindings retained");
 var policy=InputSystem.settings.editorInputBehaviorInPlayMode;var bg=InputSystem.settings.backgroundBehavior;bool run=Application.runInBackground;
 InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
 var kb=InputSystem.AddDevice<Keyboard>("WingGunTestKeyboard");
 try {
  mission.ucak.govde.position+=Vector3.up*150;mission.ucak.govde.linearVelocity=Vector3.forward*25;Physics.SyncTransforms();
  InputSystem.QueueStateEvent(kb,new KeyboardState(Key.F));yield return new WaitForSeconds(.5f);
  Check(gun.AtisSayisi>=6&&gun.AtisSayisi<=10,"Holding real F produces continuous configured fire: "+gun.AtisSayisi);
  Check(gun.Basili&&FindObjectsByType<Rota5OyuncuMermisi>(FindObjectsSortMode.None).Length>1,"Live forward tracer projectiles");
  bool[] wings=new bool[2];float deadline=Time.time+.3f;int previous=gun.AtisSayisi;while(Time.time<deadline){if(gun.AtisSayisi!=previous){wings[gun.SonNamlu]=true;previous=gun.AtisSayisi;}yield return null;}Check(wings.All(x=>x),"Both wing muzzles alternate");
  var shot=FindObjectsByType<Rota5OyuncuMermisi>(FindObjectsSortMode.None).Last();Check(shot.GetComponent<LineRenderer>().positionCount==2&&shot.hiz.magnitude>700,"Visible tracer and configured velocity");
  int before=gun.AtisSayisi;mission.ucak.govde.rotation=Quaternion.Euler(28,35,20);yield return new WaitForSeconds(.15f);Check(gun.AtisSayisi>before,"F continues during dive/turn attitude");
  var newest=FindObjectsByType<Rota5OyuncuMermisi>(FindObjectsSortMode.None).OrderBy(b=>(b.transform.position-gun.namlular[gun.SonNamlu].position).sqrMagnitude).First();Check(Vector3.Dot(newest.hiz.normalized,mission.ucak.fizikKoku.forward)>.8f,"Rounds follow current aircraft forward");
  int captureShot=gun.AtisSayisi;float captureEnd=Time.time+.4f;
  while((gun.AtisSayisi==captureShot||!gun.parlamalar.Any(p=>p.particleCount>0))&&Time.time<captureEnd)yield return null;
  Check(gun.parlamalar.Any(p=>p.particleCount>0),"Actual firing emits visible muzzle particles");
  var hud=FindFirstObjectByType<Rota5GorevHUD>();var camera=hud.kamera;var pos=camera.transform.position;var rot=camera.transform.rotation;
  camera.transform.position=gun.ucak.fizikKoku.TransformPoint(new Vector3(8,5,18));camera.transform.LookAt(gun.ucak.fizikKoku.TransformPoint(new Vector3(0,1,5)));
  typeof(Rota5BombaKameraKontrolu).GetMethod("Snapshot",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{camera,hud.GetComponent<Canvas>(),pip,Dir+"wing-fire.png"});camera.transform.SetPositionAndRotation(pos,rot);
  Check(gun.ses.isPlaying,"Procedural gun audio source plays (not listened to)");
  InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;int stopped=gun.AtisSayisi;yield return new WaitForSeconds(.2f);Check(gun.AtisSayisi==stopped&&!gun.Basili,"Release F stops firing");
 }finally{InputSystem.RemoveDevice(kb);InputSystem.settings.editorInputBehaviorInPlayMode=policy;InputSystem.settings.backgroundBehavior=bg;Application.runInBackground=run;}
 // Thin collider lies between discrete endpoints; one full swept step must hit once.
 var target=GameObject.CreatePrimitive(PrimitiveType.Cube);target.transform.position=new Vector3(10000,1000,10008);target.transform.localScale=new Vector3(2,2,.1f);var receiver=target.AddComponent<Rota5TopHasari>();
 var own=GameObject.CreatePrimitive(PrimitiveType.Cube);own.transform.SetParent(gun.ucak.fizikKoku);own.transform.position=new Vector3(10000,1000,10004);Physics.SyncTransforms();
 var b=Instantiate(gun.prefab,new Vector3(10000,1000,10000),Quaternion.identity);b.sahip=gun.ucak.fizikKoku;b.hiz=Vector3.forward*780;b.hasar=12;b.Ilerle(.02f);Check(b.Isabet&&Mathf.Abs(b.SonAdim-15.6f)<.001f&&receiver.Can==108,"15.6m swept step hits thin target, ignores aircraft collider");b.Ilerle(.02f);Check(receiver.Can==108,"One projectile damages once");Destroy(own);Destroy(target);
 int points=mission.Puan;var depot=mission.depolar[0];int health=depot.Can;var col=depot.GetComponentsInChildren<Collider>().First(c=>!c.isTrigger&&c.enabled);Physics.SyncTransforms();
 b=Instantiate(gun.prefab,col.bounds.center+Vector3.up*(col.bounds.extents.y+2),Quaternion.identity);b.sahip=gun.ucak.fizikKoku;b.hiz=Vector3.down*780;b.Ilerle(.02f);Check(b.Isabet&&depot.Can==health&&mission.Puan==points,"Actual depot collision: no damage or bomb mission score");
 var aa=mission.toplar[0];var hp=aa.GetComponent<Rota5TopHasari>();col=aa.GetComponentsInChildren<Collider>().First(c=>!c.isTrigger&&c.enabled);int initial=hp.Can;
 for(int i=0;i<10;i++){b=Instantiate(gun.prefab,col.bounds.center+Vector3.up*(col.bounds.extents.y+1),Quaternion.identity);b.sahip=gun.ucak.fizikKoku;b.hiz=Vector3.down*780;b.Ilerle(.02f);}
 Check(initial==120&&hp.Can==0&&!aa.enabled&&!aa.radar.enabled&&!aa.ses.enabled,"Actual AA collider receives ten hits; weapon and sensors disabled");
 Check(mission.Puan==points&&mission.yuk.Kalan==2&&mission.depolar.All(d=>!d.YokEdildi),"AA destruction awards no score; bomb inventory/objectives unchanged");
 Check(FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Any(p=>p.name=="Rota5_GunImpact"),"Impact sparks/dust spawned");
 // Expire the real timer, then attempt held input: no mission-end firing.
 mission.Guncelle(1000);int n=gun.AtisSayisi;yield return new WaitForSeconds(.15f);Check(gun.AtisSayisi==n&&mission.Bitti,"Mission end prevents new fire");
 mission.YenidenBaslat();yield return null;yield return null;gun=FindFirstObjectByType<Rota5KanatSilahlari>();Check(gun.AtisSayisi==0&&FindObjectsByType<Rota5TopHasari>(FindObjectsSortMode.None).All(x=>x.Can==120&&x.top.enabled),"Restart resets weapon and all AA health");
 string done="Rota5Checks/Phase5/play-done.txt";File.Delete(done);new GameObject("Existing mission regression").AddComponent<Rota5GorevKontrolu>();float end=Time.realtimeSinceStartup+90;while(!File.Exists(done)&&Time.realtimeSinceStartup<end)yield return null;Check(File.Exists(done)&&File.ReadAllText(done).Contains("failures=0"),"Existing bomb/damage/resupply/score/restart regression suite");
 }
}
#endif
