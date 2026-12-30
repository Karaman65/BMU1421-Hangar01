#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Actual Play Mode input-driven flight and controlled impact/render tests; not human gameplay.
[DefaultExecutionOrder(9000)]
public sealed class Rota5BombaKameraKontrolu:MonoBehaviour
{
    const string Dir="Rota5Checks/PiP/";int failures;bool fly;
    Rota5GorevYoneticisi mission;Rota4UcakKontrol flight;
    void Check(bool ok,string message){File.AppendAllText(Dir+"play.txt",(ok?"PASS: ":"FAIL: ")+message+"\n");if(!ok)failures++;}
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"play.txt","Actual Unity Play Mode: input-only aircraft takeoff/continued flight; real player load2, real Euler impacts; additional distant controlled fixture; render snapshots. Not manual gameplay.\n");
        var run=Run();while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}
        fly=false;File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    void Set(string n,object v)=>typeof(Rota4UcakKontrol).GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(flight,v);
    void LateUpdate()
    {
        if(!fly||flight==null||!flight.enabled)return;
        Set("gazGirdisi",1f);Set("hizliGaz",true);Set("fren",false);Set("manualRollInput",0f);Set("turnInput",0f);
        float up=Mathf.Asin(Mathf.Clamp(flight.transform.forward.y,-1,1))*Mathf.Rad2Deg;
        Set("pitchGirdisi",flight.Yerde?(flight.Hiz>11?-.65f:0):Mathf.Clamp((up-9)*.08f,-.6f,.6f));
    }
    IEnumerator Run()
    {
        mission=FindFirstObjectByType<Rota5GorevYoneticisi>();flight=mission.ucus;
        var pip=FindFirstObjectByType<Rota5BombaKamerasi>();var hud=FindFirstObjectByType<Rota5GorevHUD>();var camera=hud.kamera;
        var shake=camera.GetComponent<Rota5PatlamaSarsintisi>();var canvas=hud.GetComponent<Canvas>();
        Check(!pip.kamera.enabled&&pip.HedefDoku==null&&!pip.pencere.gameObject.activeSelf,"Inset camera and RT are dormant at spawn");
        Check(shake.sure==.4f&&shake.asgariSiddet==.55f&&shake.olaylariDinle,"Main camera configured with0.4s shake and distant minimum0.55");
        Check(canvas.renderMode==RenderMode.ScreenSpaceOverlay&&mission.baslangicSuresi==180&&mission.toplar.Length==3,"Overlay HUD and original mission defaults retained");
        float scale=Time.timeScale,step=Time.fixedDeltaTime;
        fly=true;float deadline=Time.time+18;
        while((flight.transform.position.y<12||flight.Yerde)&&Time.time<deadline)yield return null;
        Check(!flight.Yerde&&flight.Hiz>12&&flight.transform.position.y>10,"Actual input-only takeoff before bomb release");
        Vector3 before=flight.transform.position;float clock=mission.GecenSure;int initialEvents=shake.SarsintiSayisi,impacts=0;
        Action<Scene,Vector3> observe=(scene,p)=>{if(scene==gameObject.scene)impacts++;};
        // The persistent test object may reside in DontDestroyOnLoad; use aircraft's scene explicitly.
        observe=(scene,p)=>{if(scene==flight.gameObject.scene)impacts++;};Rota5PatlamaGorseli.Patladi+=observe;
        Check(mission.yuk.Birak(out var first),"First real player bomb released at Hurricane rack");
        yield return null;yield return null;
        Check(pip.Izlenen==first&&pip.kamera.enabled&&pip.HedefDoku!=null,"Release event automatically enables secondary camera and runtime RT");
        yield return new WaitForSeconds(.25f);
        Check(mission.yuk.Birak(out var second),"Second real player bomb consumes remaining ammunition");
        yield return null;yield return null;
        Check(pip.Izlenen==second&&pip.IzlemeSayisi==2&&FindObjectsByType<Rota5BombaKamerasi>(FindObjectsSortMode.None).Length==1,"Close releases switch to newest bomb inside one window");
        Check(pip.HedefDoku.width==640&&pip.HedefDoku.height==360&&mission.yuk.Kalan==0,"640x360 feed and capacity2 unchanged");
        Snapshot(camera,canvas,pip,Dir+"01_falling-inset.png");
        deadline=Time.time+8;
        while(!pip.PatlamaIzleniyor&&Time.time<deadline)yield return null;
        float impactTime=Time.time;
        Check(pip.PatlamaIzleniyor&&pip.IsabetSayisi==1,"Latest bomb actual impact focuses inset exactly once");
        yield return new WaitForSeconds(.085f);
        Snapshot(camera,canvas,pip,Dir+"02_impact-inset.png");
        Check(impacts==2&&shake.SarsintiSayisi-initialEvents==2,"Two actual bombs generate two events and exactly one main shake per impact");
        Check(pip.kamera.GetComponent<Rota5PatlamaSarsintisi>().SarsintiSayisi==1,"Inset camera shakes only for its tracked impact");
        Check(Vector3.Distance(before,flight.transform.position)>15&&mission.GecenSure>clock+1&&flight.enabled&&!mission.ucak.govde.isKinematic,"Aircraft keeps moving under real flight physics and mission timer continues with inset visible");
        Check(Time.timeScale==scale&&Time.fixedDeltaTime==step&&scale==1,"No pause, slow motion or physics timestep changes");
        yield return new WaitForSeconds(.5f);Snapshot(camera,canvas,pip,Dir+"03_fire-inset.png");
        yield return new WaitForSeconds(.9f);Snapshot(camera,canvas,pip,Dir+"04_smoke-inset.png");
        Check(pip.kamera.enabled&&pip.grup.alpha>.95f&&Time.time-impactTime<2.5f,"Full explosion feed remains visible during post-impact hold");
        deadline=impactTime+4;
        while(pip.kamera.enabled&&Time.time<deadline)yield return null;
        Check(!pip.kamera.enabled&&pip.HedefDoku==null&&Time.time-impactTime>=2.5f,"After2.5s hold, fade completes and camera/RT shut down");
        // Real remote impact isolates the original missing-shake case beyond180m.
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(10000,9999.5f,10000);floor.transform.localScale=new Vector3(20,1,20);
        pip.AcikAta(false);Physics.SyncTransforms();int count=shake.SarsintiSayisi;
        var remote=Instantiate(mission.yuk.prefab,new Vector3(10000,10002.5f,10000),Quaternion.identity);remote.Baslat(null,Vector3.down*260);
        bool hit=false;remote.Carpisti+=h=>hit=true;
        deadline=Time.time+2;while(!hit&&Time.time<deadline)yield return null;
        Check(hit&&shake.SarsintiSayisi==count+1&&Mathf.Abs(shake.SonSiddet-.55f)<.001f,"Actual >180m impact triggers one main-camera minimum-intensity shake");
        // Same Play frame/world state, compare render with/without the actual scheduled shake.
        yield return new WaitForSeconds(.08f);
        Vector3 pose=camera.transform.position;Quaternion rotation=camera.transform.rotation;var hudPose=canvas.transform.position;
        shake.sarsintiAcik=false;Snapshot(camera,canvas,pip,Dir+"05_far-no-shake.png");shake.sarsintiAcik=true;
        bool rendered=false;float angle=0;
        Action<ScriptableRenderContext,Camera> sample=(context,c)=>{if(c==camera){angle=Mathf.Max(angle,Quaternion.Angle(rotation,c.transform.rotation));rendered|=angle>.02f;}};
        RenderPipelineManager.beginCameraRendering+=sample;Snapshot(camera,canvas,pip,Dir+"06_far-shake.png");RenderPipelineManager.beginCameraRendering-=sample;
        Check(rendered,"Actual distant impact has a measurable final-render angular shake: "+angle.ToString("F3")+" degrees");
        Check(Vector3.Distance(camera.transform.position,pose)<.00001f&&Quaternion.Angle(camera.transform.rotation,rotation)<.001f&&canvas.transform.position==hudPose,"Camera render restores exact follow pose and HUD position");
        Rota5PatlamaGorseli.Patladi-=observe;Destroy(floor);
        // Exercise the real independent V binding, not a simulated method call.
        var focusPolicy=InputSystem.settings.editorInputBehaviorInPlayMode;
        var backgroundPolicy=InputSystem.settings.backgroundBehavior;bool runBackground=Application.runInBackground;
        // Same Editor-only policy used by Unity's InputTestFixture: batch has no focused Game view.
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;Application.runInBackground=true;
        var keyboard=InputSystem.AddDevice<Keyboard>("PiPTestKeyboard");
        try
        {
        var toggle=(InputAction)typeof(Rota5BombaKamerasi).GetField("toggle",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(pip);
        File.AppendAllText(Dir+"play.txt",$"INPUT DEBUG: enabled={toggle.enabled}; controls={toggle.controls.Count}; component={pip.enabled}; active={pip.gameObject.activeInHierarchy}; binding={pip.acmaKapamaBinding}\n");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.V));InputSystem.Update();yield return null;
        File.AppendAllText(Dir+"play.txt",$"INPUT DEBUG: pressed={keyboard.vKey.isPressed}; callbacks={pip.AcmaKapamaSayisi}; value={toggle.ReadValue<float>()}; acik={pip.acik}\n");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();yield return null;
        Check(pip.acik,"V action turns optional bomb feed back on");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.V));InputSystem.Update();yield return null;
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();yield return null;
        Check(!pip.acik&&!pip.kamera.enabled,"V toggles off without consuming flight input");
        }
        finally{InputSystem.RemoveDevice(keyboard);InputSystem.settings.editorInputBehaviorInPlayMode=focusPolicy;InputSystem.settings.backgroundBehavior=backgroundPolicy;Application.runInBackground=runBackground;}
        fly=false;
        SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
        pip=FindFirstObjectByType<Rota5BombaKamerasi>();
        Check(pip.acik&&!pip.kamera.enabled&&pip.HedefDoku==null&&pip.IzlemeSayisi==0,"Scene reload resets inset, toggle, RT and subscriptions");
        Directory.CreateDirectory("Rota5Checks/Phase5");string done="Rota5Checks/Phase5/play-done.txt";if(File.Exists(done))File.Delete(done);
        new GameObject("PiP mission regression fixtures").AddComponent<Rota5GorevKontrolu>();
        float end=Time.realtimeSinceStartup+70;while(!File.Exists(done)&&Time.realtimeSinceStartup<end)yield return null;
        Check(File.Exists(done)&&File.ReadAllText(done).Contains("failures=0"),"Existing damage/score/depots/racks/resupply/restart Play regressions pass");
    }
    static void Snapshot(Camera camera,Canvas canvas,Rota5BombaKamerasi pip,string path)
    {
        var rt=new RenderTexture(1280,720,24);var target=camera.targetTexture;var active=RenderTexture.active;
        var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
        bool worldOnly=Path.GetFileName(path).StartsWith("05_")||Path.GetFileName(path).StartsWith("06_");
        var shake=camera.GetComponent<Rota5PatlamaSarsintisi>();bool shakeShown=shake.sarsintiAcik;
        try
        {
            if(pip.kamera.enabled)pip.kamera.Render();
            if(worldOnly)canvas.enabled=false;
            else
            {
                // Camera.Render cannot capture Overlay in batch. For HUD previews only,
                // use camera-space UI with main shake omitted; live game stays Overlay.
                shake.sarsintiAcik=false;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            }
            camera.targetTexture=rt;Canvas.ForceUpdateCanvases();pip.YerlesimYenile();Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());Destroy(image);
        }
        finally{shake.sarsintiAcik=shakeShown;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;canvas.enabled=true;camera.targetTexture=target;Canvas.ForceUpdateCanvases();RenderTexture.active=active;rt.Release();Destroy(rt);}
    }
}
#endif
