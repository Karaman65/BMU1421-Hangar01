#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public sealed class HangarErisimPipKontrolu:MonoBehaviour {
 const string Dir="MenuPiPChecks/";int failures;Keyboard keys;
 void Check(bool ok,string text){File.AppendAllText(Dir+"play.txt",(ok?"PASS: ":"FAIL: ")+text+"\n");if(!ok)failures++;}
 IEnumerator Start(){DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"play.txt","Unity Play Mode automated input/scene/render tests. No manual flight.\n");var run=Run();while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}Rota4Career.TestPrefix="";File.WriteAllText(Dir+"done.txt","failures="+failures);}
 void Click(Button b){Check(b.isActiveAndEnabled&&b.interactable,"Clickable "+b.name);var ev=new PointerEventData(EventSystem.current);ExecuteEvents.Execute(b.gameObject,ev,ExecuteEvents.pointerClickHandler);}
 IEnumerator KeyPress(Key key){InputSystem.QueueStateEvent(keys,new KeyboardState(key));yield return null;yield return null;InputSystem.QueueStateEvent(keys,new KeyboardState());yield return null;yield return null;}
 void RenderCheck(Rota5BombaKamerasi pip,string file){var rt=pip.HedefDoku;Check(rt!=null&&rt.IsCreated(),"Actual RenderTexture allocated "+file);if(rt==null)return;var old=RenderTexture.active;RenderTexture.active=rt;var t=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);t.Apply();var pixels=t.GetPixels32();int colors=pixels.Select(p=>(p.r<<16)|(p.g<<8)|p.b).Distinct().Count();Check(colors>100,"Automatic camera render without Camera.Render: "+colors+" colors "+file);File.WriteAllBytes(Dir+file,t.EncodeToPNG());RenderTexture.active=old;Destroy(t);}
 IEnumerator Run(){
  string saved=PlayerPrefs.GetInt(Rota4Career.PointsKey,0)+"/"+PlayerPrefs.GetString(Rota4Career.RewardKey,"");
  Rota4Career.TestPrefix="BMU1421.FreeMenuTest.";Rota4Career.ResetSavedProgress();
  yield return null;var menu=FindFirstObjectByType<HangarAnaMenu>();menu.Yenile();
  Check(Rota4Career.SavedPoints==0&&Rota4Career.Level2Unlocked,"Both levels accessible at zero points");
  Check(!menu.ilerleme.text.Contains("1110")&&!menu.ilerlemeCubugu.transform.parent.gameObject.activeSelf,"No unlock progress UI");
  Click(menu.basla);yield return null;yield return null;Check(SceneManager.GetActiveScene().path==HangarAnaMenu.Level1,"Start defaults to Rota4");
  var mission=FindFirstObjectByType<SortieMission>();
  foreach(var nav in FindObjectsByType<HangarGorevGezinme>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(nav.rota4!=null){
    // No synthetic score is awarded: test visibility using actual result flags and restore immediately.
    var field=typeof(SortieMission).GetField("<Finished>k__BackingField",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    if(field!=null){field.SetValue(mission,true);typeof(HangarGorevGezinme).GetMethod("Yenile",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(nav,null);Check(nav.sonraki.gameObject.activeSelf,"Successful Rota4 Next visible at zero points");field.SetValue(mission,false);}
  }
  HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene);yield return null;yield return null;
  menu=FindFirstObjectByType<HangarAnaMenu>();Click(menu.bolumSec);yield return null;Click(menu.bolum1);yield return null;yield return null;Check(SceneManager.GetActiveScene().path==HangarAnaMenu.Level1,"Level1 selection");
  HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene);yield return null;yield return null;menu=FindFirstObjectByType<HangarAnaMenu>();Click(menu.bolumSec);yield return null;Click(menu.bolum2);yield return null;yield return null;
  Check(SceneManager.GetActiveScene().path==HangarAnaMenu.Level2,"Menu > selection > Level2 at zero points");
  string done="Rota5Checks/PiP/done.txt";if(!File.Exists(done)||!File.ReadAllText(done).Contains("failures=0")){File.Delete(done);new GameObject("Existing input flight PiP regression").AddComponent<Rota5BombaKameraKontrolu>();}
  float deadline=Time.realtimeSinceStartup+150;while(!File.Exists(done)&&Time.realtimeSinceStartup<deadline)yield return null;
  Check(File.Exists(done)&&File.ReadAllText(done).Contains("failures=0"),"Menu entry: existing takeoff, two bombs, impact, fade, V, restart and mission tests");
  SceneManager.LoadScene(HangarAnaMenu.Level2);yield return null;yield return null;
  var pip=FindFirstObjectByType<Rota5BombaKamerasi>();var m=FindFirstObjectByType<Rota5GorevYoneticisi>();
  Check(pip.acik&&!pip.kamera.enabled,"Direct reload default enabled, camera dormant");
  // Controlled airborne input fixture, not a player-flown approach. No production settings saved.
  m.ucak.govde.position+=Vector3.up*150;m.ucak.govde.linearVelocity=Vector3.forward*20;Physics.SyncTransforms();
  var policy=InputSystem.settings.editorInputBehaviorInPlayMode;var bg=InputSystem.settings.backgroundBehavior;bool run=Application.runInBackground;
  InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;keys=InputSystem.AddDevice<Keyboard>("MenuPiPKeyboard");
  try {
   yield return KeyPress(Key.B);yield return new WaitForSeconds(.35f);
   File.AppendAllText(Dir+"play.txt",$"DEBUG B: remaining={m.yuk.Kalan} mission={m.Bitti} control={m.ucus.enabled} health={m.ucak.saglik.Can} y={m.ucak.govde.position.y} keyboard={Keyboard.current?.name} drops={pip.IzlemeSayisi}\n");
   Check(m.yuk.Kalan==1&&pip.Izlenen!=null&&pip.kamera.enabled&&pip.grup.alpha>.7f,"Actual B input drops bomb and opens PiP");RenderCheck(pip,"actual-falling.png");
   yield return KeyPress(Key.V);Check(!pip.acik&&!pip.kamera.enabled,"V disables camera");
   yield return KeyPress(Key.V);yield return new WaitForSeconds(.2f);Check(pip.acik&&pip.Izlenen!=null&&pip.kamera.enabled,"V re-enable resumes already falling bomb");
   yield return KeyPress(Key.B);yield return new WaitForSeconds(.2f);Check(m.yuk.Kalan==0&&pip.Izlenen!=null,"Second B release tracked without second window");
   deadline=Time.time+12;while(!pip.PatlamaIzleniyor&&Time.time<deadline)yield return null;
   Check(pip.PatlamaIzleniyor,"Actual swept impact enters explosion view");yield return new WaitForSeconds(.16f);RenderCheck(pip,"actual-impact.png");
   Check(FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Any(p=>p.isPlaying),"Explosion particles active");
   yield return new WaitForSeconds(1.2f);RenderCheck(pip,"actual-smoke.png");
   yield return new WaitForSeconds(2f);Check(!pip.kamera.enabled&&pip.HedefDoku==null,"2.5-second hold then fade releases RT");
  } finally {InputSystem.RemoveDevice(keys);InputSystem.settings.editorInputBehaviorInPlayMode=policy;InputSystem.settings.backgroundBehavior=bg;Application.runInBackground=run;}
  SceneManager.LoadScene(HangarAnaMenu.Level2);yield return null;yield return null;pip=FindFirstObjectByType<Rota5BombaKamerasi>();Check(pip.acik&&pip.IzlemeSayisi==0,"Restart restores PiP and subscriptions");
  HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene);yield return null;yield return null;Check(FindFirstObjectByType<HangarAnaMenu>()!=null&&FindFirstObjectByType<Rota5BombaKamerasi>()==null,"Return to menu destroys inset");
  Check(saved==PlayerPrefs.GetInt(Rota4Career.PointsKey,0)+"/"+PlayerPrefs.GetString(Rota4Career.RewardKey,""),"Actual saved scores and reward receipt unchanged");Rota4Career.ResetSavedProgress();
 }
}
#endif
