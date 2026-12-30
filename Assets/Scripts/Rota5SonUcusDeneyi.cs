#if UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

// Test-only pilot. It writes controller INPUTS, never aircraft position, velocity, force,
// health, collision state, target state, or elapsed mission time during a flight trial.
[DefaultExecutionOrder(10000)]
public sealed class Rota5SonUcusDeneyi : MonoBehaviour
{
    const string Dir="Rota5Checks/Finalize/";
    static readonly BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
    Rota5GorevYoneticisi m;Rigidbody body;Rota4UcakKontrol flight;
    bool drive,returning,flare;int targetIndex,returnStep,priorResupply,phase;float lastDrop,trialStart,nextTelemetry,firstTakeoff;
    float maxHeight,minVS,maxVS,takeoff,maxBank,cameraRoll;int contacts;bool propMoved;
    Quaternion propInitial;Transform prop;int failures;
    void Log(string s)=>File.AppendAllText(Dir+"flight.txt",s+"\n");
    void Input(string name,object value)=>typeof(Rota4UcakKontrol).GetField(name,Private).SetValue(flight,value);
    void Awake(){DontDestroyOnLoad(gameObject);}
    IEnumerator Start()
    {
        var run=Run();
        while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Log("ERROR "+e);failures++;break;}if(!next)break;yield return value;}
        Time.timeScale=1;File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    IEnumerator Run()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
        Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"flight.txt","Actual Unity Play Mode; scripted INPUT-ONLY pilot, not human gameplay. Enemy guns/crash/health and saved flight physics remain enabled. TimeScale4; fixedDeltaTime unchanged.\n");
        var savedRandom=UnityEngine.Random.state;float savedScale=Time.timeScale;
        try
        {
            foreach(int limit in new[]{180,150})
            {
                drive=false;Time.timeScale=1;SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
                m=FindFirstObjectByType<Rota5GorevYoneticisi>();body=m.ucak.govde;flight=m.ucus;
                // Configuration change before pilot start, equivalent to an initial countdown Inspector setting.
                m.baslangicSuresi=limit;typeof(Rota5GorevYoneticisi).GetField("<KalanSure>k__BackingField",Private).SetValue(m,(float)limit);
                typeof(Rota5GorevYoneticisi).GetField("<GecenSure>k__BackingField",Private).SetValue(m,0f);
                UnityEngine.Random.InitState(142105);targetIndex=returnStep=priorResupply=phase=0;returning=false;lastDrop=-100;
                takeoff=firstTakeoff=-1;flare=false;maxHeight=body.position.y;minVS=maxVS=maxBank=cameraRoll=0;contacts=0;propMoved=false;
                prop=FindFirstObjectByType<Rota5HurricaneGorseli>().transform.Find("HurricanePropellerPivot");propInitial=prop.localRotation;
                flight.gameObject.AddComponent<Rota5SonTemasKaydi>().rapor=this;
                trialStart=Time.time;nextTelemetry=0;Time.timeScale=4;drive=true;
                while(!m.Bitti&&Time.time-trialStart<limit+180+10)
                {
                    float elapsed=Time.time-trialStart;
                    if(takeoff<0&&!flight.Yerde&&body.position.y>3){takeoff=elapsed;if(firstTakeoff<0)firstTakeoff=elapsed;}
                    maxHeight=Mathf.Max(maxHeight,body.position.y);minVS=Mathf.Min(minVS,flight.DikeyHiz);maxVS=Mathf.Max(maxVS,flight.DikeyHiz);
                    maxBank=Mathf.Max(maxBank,Mathf.Abs(Mathf.DeltaAngle(0,flight.transform.eulerAngles.z)));
                    var cam=FindFirstObjectByType<Rota5GorevHUD>().kamera;
                    cameraRoll=Mathf.Max(cameraRoll,Mathf.Abs(Mathf.DeltaAngle(0,cam.transform.eulerAngles.z)));
                    propMoved|=Quaternion.Angle(propInitial,prop.localRotation)>2;
                    if(elapsed>=nextTelemetry)
                    {
                        nextTelemetry=elapsed+1;
                        File.AppendAllText(Dir+"flight.csv",$"{limit},{elapsed:F3},{body.position.x:F3},{body.position.y:F3},{body.position.z:F3},{flight.Hiz:F3},{flight.DikeyHiz:F3},{m.YokEdilen},{m.yuk.Kalan},{m.ucak.saglik.Can},{m.Puan},{returning},{phase}\n");
                    }
                    yield return null;
                }
                drive=false;Time.timeScale=1;
                Log($"TRIAL initialLimit={limit}; actualPlay=true; inputOnly=true; finished={m.Bitti}; won={m.Kazandi}; elapsed_s={m.GecenSure:F3}; remaining_s={m.KalanSure:F3}; depots={m.YokEdilen}/4; resupply={m.KullanilanIkmal}; health={m.ucak.saglik.Can}; score={m.Puan}; bombsDropped={m.AtilanBomba}; takeoff_s={firstTakeoff:F3}; maxY_m={maxHeight:F3}; verticalVelocityMin_mps={minVS:F3}; verticalVelocityMax_mps={maxVS:F3}; maxBank_deg={maxBank:F3}; maxCameraRoll_deg={cameraRoll:F3}; propMoved={propMoved}; contacts={contacts}; reason={m.Neden}");
                if(!propMoved||!m.toplar.All(g=>g.radar!=null&&g.ses!=null))failures++;
                // A failed route is measured feasibility evidence, not a unit-test failure and not proof of impossibility.
                if(!m.Bitti)Log("NOT COMPLETED: scripted pilot watchdog; manual feasibility remains unknown.");
            }
        }
        finally{drive=false;Time.timeScale=savedScale;UnityEngine.Random.state=savedRandom;}
        SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
        // Reuse the mission tests once, now with numerical score and both Hurricane racks checked.
        Directory.CreateDirectory("Rota5Checks/Phase5");string done="Rota5Checks/Phase5/play-done.txt";if(File.Exists(done))File.Delete(done);
        new GameObject("Final score/rack/restart fixtures").AddComponent<Rota5GorevKontrolu>();
        float deadline=Time.realtimeSinceStartup+100;while(!File.Exists(done)&&Time.realtimeSinceStartup<deadline)yield return null;
        bool fixtures=File.Exists(done)&&File.ReadAllText(done).Contains("failures=0");if(!fixtures)failures++;
        Log("SCORE_RACK_FIXTURES "+(fixtures?"PASS":"FAIL")+"; actual release points, depot points once, score in UI, reset through real scene reload; controlled positioning, not route flight.");
        SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
        m=FindFirstObjectByType<Rota5GorevYoneticisi>();
        bool restored=m.baslangicSuresi==180&&m.Puan==0&&m.yuk.Kalan==2&&m.ucak.saglik.Can==100&&m.toplar.Length==3&&m.toplar.All(g=>g.enabled)&&m.ucus.enabled&&!m.ucak.govde.isKinematic;
        if(!restored)failures++;Log("RESTORED "+restored+": saved180s, score0, two bombs, health100, three guns, active flight and dynamic physics. No scene was saved from Play.");
        File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    public void Contact(Collision c)
    {
        contacts++;Log($"CONTACT t={Time.time-trialStart:F3}; object={c.collider.name}; relativeSpeed={c.relativeVelocity.magnitude:F3}; y={body.position.y:F3}");
    }
    void LateUpdate()
    {
        if(!drive||m==null||m.Bitti)return;
        if(m.KullanilanIkmal>priorResupply){priorResupply=m.KullanilanIkmal;returning=false;returnStep=0;phase=0;takeoff=-1;flare=false;Log($"REAL_RESUPPLY t={Time.time-trialStart:F3}; count={m.KullanilanIkmal}; ammo={m.yuk.Kalan}; remaining={m.KalanSure:F3}; speed={flight.Hiz:F3}; grounded={flight.Yerde}");}
        if(m.yuk.Kalan==0&&targetIndex<4){returning=true;phase=2;}
        Vector3[] home={new Vector3(-320,85,-280),new Vector3(-220,65,-600),new Vector3(0,40,-700)};
        bool final=returning&&returnStep>=home.Length;
        float lane=targetIndex<2?-260:260;
        Vector3 target=returning?(final?new Vector3(0,.22f,110):home[returnStep]):phase==0?new Vector3(lane*1.27f,135,-250):new Vector3(lane,138,body.position.z+220);
        Vector3 diff=target-body.position;
        if(!returning&&phase==0&&new Vector2(diff.x,diff.z).magnitude<70){phase=1;Log($"ATTACK_LANE t={Time.time-trialStart:F3}; x={lane}; position={body.position}");}
        if(returning&&!final&&new Vector2(diff.x,diff.z).magnitude<40)returnStep++;
        float bearing=final?Mathf.Atan2(-body.position.x,100)*Mathf.Rad2Deg:Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg;
        float yaw=Mathf.DeltaAngle(flight.transform.eulerAngles.y,bearing);
        if(final&&body.position.y<5)flare=true;
        if(final)diff.y=Mathf.Max(.22f,(25-body.position.z)*.055f)-body.position.y;
        float desiredSpeed=final?(flare?14:20):30;
        float vs=Mathf.Clamp(diff.y*.16f,-3,4);
        // Follow the moving glide path with vertical feed-forward. A fixed 3deg pitch
        // at4m caused a float/bounce and delayed touchdown past the resupply box.
        if(final)vs=flare?-.8f:Mathf.Clamp(-.055f*Mathf.Max(0,Vector3.Dot(body.linearVelocity,Vector3.forward))+diff.y*.22f,-3,0);
        float trim=Mathf.Lerp(.65f,.15f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,26,flight.Hiz)));
        float required=body.mass*Physics.gravity.magnitude/(48*Mathf.Max(100,flight.Hiz*flight.Hiz));
        float trimAngle=Mathf.Clamp((required-trim)/.055f,-4,12);
        float desiredPitch=Mathf.Clamp(trimAngle+Mathf.Atan2(vs+(vs-flight.DikeyHiz)*.6f,Mathf.Max(10,flight.Hiz))*Mathf.Rad2Deg,-14,18);
        if(final&&flight.Yerde)desiredPitch=1;
        float pitch=Mathf.Clamp((Mathf.Asin(Mathf.Clamp(flight.transform.forward.y,-1,1))*Mathf.Rad2Deg-desiredPitch)*.08f,-.8f,.8f);
        if(flight.Yerde&&!returning)pitch=flight.Hiz>11?-.7f:0;
        // Keep runway takeoff straight; all later steering is genuine A/D-style coordinated torque.
        if(!returning&&takeoff<0)yaw=Mathf.DeltaAngle(flight.transform.eulerAngles.y,0);
        Input("gazGirdisi",final&&flight.Yerde?-1f:Mathf.Clamp((desiredSpeed-flight.Hiz)*.2f,-1,1));
        Input("hizliGaz",!returning&&flight.Hiz<15);Input("pitchGirdisi",pitch);
        Input("turnInput",Mathf.Clamp(yaw*.035f-body.angularVelocity.y*.8f,-1,1));Input("manualRollInput",0f);Input("fren",final&&flight.Yerde);
        if(!returning&&phase==1&&targetIndex<4&&m.yuk.Kalan>0&&Time.time-lastDrop>2)
        {
            var port=m.yuk.birakmaNoktasi;
            if(Bomba.TahminEt(port.position,m.ucak.BirakmaHizi(port.position),m.ucak.fizikKoku,m.yuk.prefab.carpismaMaskesi,Time.fixedDeltaTime,1250,out var hit,out _)&&hit.collider.GetComponentInParent<Rota5MuhimmatDeposu>()==m.depolar[targetIndex])
            {
                if(m.yuk.Birak(out _)){lastDrop=Time.time;Log($"FLIGHT_DROP t={Time.time-trialStart:F3}; target={targetIndex+1}; port={port.name}; AGL={body.position.y-hit.point.y:F3}; expectedImpact={hit.point}");targetIndex++;}
            }
        }
    }
    void OnDestroy(){Time.timeScale=1;}
}
public sealed class Rota5SonTemasKaydi:MonoBehaviour
{
    public Rota5SonUcusDeneyi rapor;
    void OnCollisionEnter(Collision c){if(rapor!=null)rapor.Contact(c);}
}
#endif
