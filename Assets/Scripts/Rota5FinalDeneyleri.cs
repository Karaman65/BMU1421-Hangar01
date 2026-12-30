#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using Stopwatch=System.Diagnostics.Stopwatch;

// Explicit validation only. Never attached to saved gameplay; no scene/configuration is saved.
public sealed class Rota5FinalDeneyleri : MonoBehaviour
{
    const string Dir="Rota5Checks/Final/";
    int failures;string phase="Experiments";
    static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
    void Log(string text)=>File.AppendAllText(Dir+"measurements.txt",text+"\n");
    void Check(bool pass,string text){Log((pass?"PASS ":"FAIL ")+text);if(!pass)failures++;}
    static void Throttle(Rota4UcakKontrol c,float value)=>typeof(Rota4UcakKontrol).GetField("throttle",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(c,value);
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"measurements.txt","Unity Play Mode controlled experiments; NOT manual gameplay.\n");
        SceneManager.sceneLoaded+=Loaded;
        var run=Run();while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}
        SceneManager.sceneLoaded-=Loaded;
        File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    void Loaded(Scene scene,LoadSceneMode mode)
    {
        if(phase!="Phase5")return;
        var m=FindFirstObjectByType<Rota5GorevYoneticisi>();if(m!=null)Bind(m);
    }
    void Bind(Rota5GorevYoneticisi m)
    {
        double start=Time.realtimeSinceStartupAsDouble;
        m.GorevBitti+=()=>Log(string.Format(Inv,"MISSION controlled={0}; win={1}; missionClock_s={2:F3}; wallClock_s={3:F3}; resupplies={4}; health={5}; depots={6}/4; bombsDropped={7}; score=N/A(no Rota5 points API); reason={8}",phase,m.Kazandi,m.GecenSure,Time.realtimeSinceStartupAsDouble-start,m.KullanilanIkmal,m.ucak.saglik.Can,m.YokEdilen,m.AtilanBomba,m.Neden));
    }
    IEnumerator Run()
    {
        var mission=FindFirstObjectByType<Rota5GorevYoneticisi>();mission.enabled=false;
        foreach(var gun in mission.toplar)gun.enabled=false;
        Acoustic();Tunneling();Los();
        // Same actual bomb prefab, fixed step and inherited speed; flat isolated ground.
        Vector3 origin=new Vector3(10000,10000,10000);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.transform.position=origin-Vector3.up*.5f;ground.transform.localScale=new Vector3(2000,1,2000);
        var carrier=new GameObject("AngleFixture");carrier.layer=2;var body=carrier.AddComponent<Rigidbody>();body.useGravity=false;body.isKinematic=true;
        var reference=carrier.AddComponent<Rota5UcakReferansi>();reference.fizikKoku=carrier.transform;reference.govde=body;
        var load=carrier.AddComponent<BombaYuku>();load.ucak=reference;load.birakmaNoktasi=carrier.transform;load.prefab=mission.yuk.prefab;
        var hud=FindFirstObjectByType<DalisGostergesi>();var savedReference=hud.ucak;var savedLoad=hud.yuk;hud.ucak=reference;hud.yuk=load;
        foreach(float angle in new[]{30f,50f,80f})
        {
            carrier.transform.position=origin+Vector3.up*150;carrier.transform.rotation=Quaternion.Euler(angle,0,0);Physics.SyncTransforms();hud.Yenile(true);
            bool valid=hud.PencereUygun;Vector3 velocity=carrier.transform.forward*85;
            bool predicted=Bomba.TahminEt(carrier.transform.position,velocity,carrier.transform,~0,Time.fixedDeltaTime,1250,out var prediction,out var flightTime);
            var bomb=Instantiate(mission.yuk.prefab,carrier.transform.position,carrier.transform.rotation);bomb.Baslat(carrier.transform,velocity);
            bool hit=false;Vector3 impact=default;int steps=0;bomb.Carpisti+=h=>{hit=true;impact=h.point;steps=bomb.AdimSayisi;};
            float deadline=Time.time+10;while(!hit&&Time.time<deadline){yield return new WaitForFixedUpdate();yield return null;}
            float delta=hit?Vector3.Distance(impact,prediction.point):-1;
            Log(string.Format(Inv,"BOMB angle_deg={0}; AGL_m=150; speed_mps=85; predictedFlight_s={1:F4}; impactStep_s={2:F4}; range_m={3:F4}; predictionError_m={4:F6}; HUDvalid={5}",angle,flightTime,steps*Time.fixedDeltaTime,impact.z-origin.z,delta,valid));
            Check(hit&&predicted&&delta<.05f&&valid==(angle==50),"Angle fixture "+angle+"deg impact/prediction/HUD");
        }
        hud.ucak=savedReference;hud.yuk=savedLoad;Destroy(carrier);Destroy(ground);yield return null;
        var profile=Profile(mission);while(profile.MoveNext())yield return profile.Current;
        // Reload before each reused test group; tests mutate runtime fixtures only.
        foreach(int number in new[]{3,4,5})
        {
            phase="Phase"+number;string path="Rota5Checks/"+phase+"/play-done.txt";
            Directory.CreateDirectory("Rota5Checks/"+phase);if(File.Exists(path))File.Delete(path);
            SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
            var go=new GameObject("Reused "+phase+" checks");
            if(number==3)go.AddComponent<Rota5MermiKontrolu>();else if(number==4)go.AddComponent<Rota5BombaKontrolu>();else go.AddComponent<Rota5GorevKontrolu>();
            float deadline=Time.realtimeSinceStartup+100;while(!File.Exists(path)&&Time.realtimeSinceStartup<deadline)yield return null;
            Check(File.Exists(path)&&File.ReadAllText(path).Contains("failures=0"),"Reused "+phase+" Play tests");
            if(go!=null)Destroy(go);
        }
        phase="Restoration";SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
        mission=FindFirstObjectByType<Rota5GorevYoneticisi>();
        Check(mission.enabled&&mission.baslangicSuresi==180&&mission.toplar.Length==3&&mission.toplar.All(g=>g.enabled&&g.bandDisiSacilma==6)&&mission.yuk.Kalan==2&&mission.ucak.saglik.Can==100&&mission.depolar.All(d=>d.Can==100)&&mission.ucus.enabled,"Runtime restored by scene reload:180s/3guns/spread6/2bombs/health100/4intact depots/flight enabled");
        Log("FEASIBILITY 180vs150: NOT TESTED in unassisted full flight. Controlled completion clock includes explicit clock advancement and fixture positioning; cannot establish route feasibility. SCORE: NOT IMPLEMENTED in Rota5; do not substitute Rota4 photo score.");
    }
    void Acoustic()
    {
        Vector3 o=new Vector3(20000,10000,20000);var source=new GameObject("AcousticSource");source.layer=2;
        var flight=source.AddComponent<Rota4UcakKontrol>();var rb=source.GetComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.FreezeAll;rb.useGravity=false;Throttle(flight,.8f);
        var history=source.AddComponent<UcakSesGecmisi>();history.ucak=flight;
        var receiver=new GameObject("AcousticReceiver");receiver.transform.position=o;var listener=receiver.AddComponent<SesDinleyici>();listener.gecmis=history;
        foreach(float distance in new[]{343f,686f,1029f})foreach(float speed in new[]{0f,30f,60f})
        {
            source.transform.position=o+Vector3.forward*distance;history.Temizle();double now=100;
            for(int i=0;i<=501;i++){double t=now-10+i*.02;history.Kaydet(t,source.transform.position-Vector3.forward*(float)((now-t)*speed),.8f);}
            listener.Algila(now);float expectedDelay=distance/(343+speed),expectedError=speed*expectedDelay;
            Log(string.Format(Inv,"SOUND distance_m={0}; recedingSpeed_mps={1}; calculatedDelay_s={2:F6}; measuredDelay_s={3:F6}; positionError_m={4:F6}; calculatedPositionError_m={5:F6}",distance,speed,expectedDelay,listener.Gecikme,listener.Sapma,expectedError));
            Check(listener.Duyuyor&&Mathf.Abs(listener.Gecikme-expectedDelay)<.0001f&&Mathf.Abs(listener.Sapma-expectedError)<.01f,"343m/s interpolated retarded-time fixture");
        }
        source.transform.position=o+Vector3.forward*600;history.Temizle();
        for(int i=0;i<=501;i++){double t=90+i*.02;history.Kaydet(t,source.transform.position-Vector3.right*(float)((100-t)*85),.8f);}
        listener.Algila(100);float exact=600/Mathf.Sqrt(343*343-85*85);
        Log(string.Format(Inv,"SOUND lateral: distance_m=600; speed_mps=85; simpleDelay_s={0:F6}; simpleError_m={1:F6}; exactRetardedDelay_s={2:F6}; measuredDelay_s={3:F6}; measuredError_m={4:F6}; exactError_m={5:F6}",600f/343,85*600f/343,exact,listener.Gecikme,listener.Sapma,85*exact));
        Check(listener.Duyuyor&&Mathf.Abs(listener.Sapma-85*exact)<.02f,"Handout600m/85mps lateral fixture agrees with retarded position, not static-distance approximation");
        Throttle(flight,0);listener.Algila(100);Check(!listener.Duyuyor,"Acoustic throttle cutoff");Throttle(flight,.8f);listener.menzil=100;listener.Algila(100);Check(!listener.Duyuyor,"Acoustic range cutoff");
        Destroy(source);Destroy(receiver);
    }
    void Tunneling()
    {
        Vector3 o=new Vector3(15000,10000,15000);var aircraft=new GameObject("TunnelingTarget");aircraft.transform.position=o+Vector3.forward*2.6f;
        var box=aircraft.AddComponent<BoxCollider>();box.size=new Vector3(2,2,4.8f);var health=aircraft.AddComponent<Saglik>();Physics.SyncTransforms();
        bool discrete=box.bounds.Contains(o)||box.bounds.Contains(o+Vector3.forward*5.2f);
        var bullet=new GameObject("TunnelingBullet").AddComponent<Mermi>();bullet.transform.position=o;bullet.Baslat(null,health,Vector3.forward);bullet.Ilerle(.02f);
        Log(string.Format(Inv,"PROJECTILE speed=260m/s; dt=0.02s; measuredStep_m={0:F4}; targetDepth_m=4.8; discreteEndpointHit={1}; sweptHealth={2}/100",bullet.SonAdimMesafesi,discrete,health.Can));
        Check(!discrete&&Mathf.Abs(bullet.SonAdimMesafesi-5.2f)<.00001f&&health.Can==75,"5.2m swept hit vs4.8m endpoint miss");Destroy(aircraft);
    }
    void Los()
    {
        Vector3 o=new Vector3(24000,10000,24000);var sensor=new GameObject("LOS fixture");sensor.layer=2;sensor.transform.position=o;
        var target=new GameObject("LOS target");target.layer=2;target.transform.position=o+Vector3.forward*100;
        var radar=sensor.AddComponent<Rota5Radar>();radar.hedef=target.transform;radar.gozOffset=Vector3.zero;radar.hedefOffset=Vector3.zero;
        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=o+Vector3.forward*50;wall.transform.localScale=new Vector3(20,20,2);
        Physics.SyncTransforms();radar.Yenile();Check(!radar.Goruyor&&radar.Engelli,"Solid wall blocks actual LOS");
        int normalMismatch=0,slowMismatch=0,normalCalls=0,slowCalls=0;long normalTicks=0,slowTicks=0;bool slow=true;int firstNormal=-1,firstSlow=-1;
        for(int frame=0;frame<600;frame++)
        {
            bool blocked=frame>=7&&frame<55;wall.SetActive(blocked);Physics.SyncTransforms();
            long start=Stopwatch.GetTimestamp();radar.Yenile();normalTicks+=Stopwatch.GetTimestamp()-start;normalCalls++;
            bool current=radar.Goruyor;if(current==blocked)normalMismatch++;if(blocked&&!current&&firstNormal<0)firstNormal=frame;
            if(frame%12==0){start=Stopwatch.GetTimestamp();radar.Yenile();slowTicks+=Stopwatch.GetTimestamp()-start;slowCalls++;slow=radar.Goruyor;if(blocked&&!slow&&firstSlow<0)firstSlow=frame;}
            if(slow==blocked)slowMismatch++;
        }
        Log(string.Format(Inv,"LOS synthetic10s_at60Hz: normalCalls={0}; fiveHzCalls={1}; normalCpu_ms={2:F4}; fiveHzCpu_ms={3:F4}; normalStaleFrames={4}; fiveHzStaleFrames={5}; normalWallReaction_s={6:F4}; fiveHzWallReaction_s={7:F4}",normalCalls,slowCalls,normalTicks*1000.0/Stopwatch.Frequency,slowTicks*1000.0/Stopwatch.Frequency,normalMismatch,slowMismatch,(firstNormal-7)/60f,(firstSlow-7)/60f));
        Check(normalMismatch==0&&slowCalls==50&&slowMismatch>0,"5Hz scheduling reduces checks with measured stale visibility");Destroy(sensor);Destroy(target);Destroy(wall);
    }
    IEnumerator Profile(Rota5GorevYoneticisi mission)
    {
        bool previousProfiler=Profiler.enabled;Profiler.enabled=true;
        var recorder=Recorder.Get("Physics.Simulate");bool previousRecorder=recorder.enabled;recorder.enabled=true;
        var target=new GameObject("ProfilerAircraft");target.SetActive(false);target.layer=2;target.transform.position=new Vector3(30000,2000,30100);target.AddComponent<BoxCollider>().size=new Vector3(5,5,5);
        var health=target.AddComponent<Saglik>();typeof(Saglik).GetField("enCokCan",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(health,1000000);target.SetActive(true);
        try
        {
            foreach(int count in new[]{3,8})
            {
                var guns=new List<GameObject>();
                for(int i=0;i<count;i++)
                {
                    var gun=Instantiate(mission.toplar[0].gameObject,new Vector3(30000+i*3,2000,30000),Quaternion.identity);guns.Add(gun);
                    var radar=gun.GetComponent<Rota5Radar>();radar.hedef=target.transform;radar.enabled=true;
                    gun.GetComponent<SesDinleyici>().enabled=false;var fire=gun.GetComponent<TopcuAtes>();fire.rota5Gorev=null;fire.gorev=null;fire.ses=null;fire.hedefSaglik=health;fire.bandDisiSacilma=0;fire.enabled=true;
                }
                for(int f=0;f<20;f++)yield return new WaitForFixedUpdate();
                var samples=new List<double>();double wallStart=Time.realtimeSinceStartupAsDouble;long blocks=0;int healthBefore=health.Can;
                for(int f=0;f<100;f++){yield return new WaitForFixedUpdate();yield return null;if(recorder.isValid&&recorder.sampleBlockCount>0){samples.Add(recorder.elapsedNanoseconds/1000000.0);blocks+=recorder.sampleBlockCount;}}
                samples.Sort();Log(string.Format(Inv,"PROFILER guns={0}; marker=Physics.Simulate; valid={1}; sampledPhysicsSteps=100; nonzeroFrames={2}; sampleBlocks={3}; wall_s={4:F3}; mean_ms={5:F6}; median_ms={6:F6}; p95_ms={7:F6}; targetDamageDuringSample={8}; sameTerrain=true; spread0/acousticOff=TEMPORARY; no GPU/FPS claim",count,recorder.isValid,samples.Count,blocks,Time.realtimeSinceStartupAsDouble-wallStart,samples.Count>0?samples.Average():-1,samples.Count>0?samples[samples.Count/2]:-1,samples.Count>0?samples[Mathf.Min(samples.Count-1,(int)(samples.Count*.95))]:-1,healthBefore-health.Can));
                foreach(var gun in guns)Destroy(gun);foreach(var bullet in FindObjectsByType<Mermi>(FindObjectsSortMode.None))Destroy(bullet.gameObject);yield return null;
            }
        }
        finally{recorder.enabled=previousRecorder;Profiler.enabled=previousProfiler;Destroy(target);}
    }
}
#endif
