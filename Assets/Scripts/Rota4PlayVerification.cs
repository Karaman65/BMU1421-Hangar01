#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Explicit batch-test driver only. Never attached to the submitted scene or player build.
[DefaultExecutionOrder(10000)]
public sealed class Rota4PlayVerification : MonoBehaviour
{
    const string Path="Assets/Generated/Rota4/Rota4.unity";
    const string Output="Rota4Checks/Week4Final/";
    SortieMission m;Rota4UcakKontrol f;Rigidbody body;
    bool drive;int waypoint;float trialStart;Vector3 spawn;Vector3[] waypoints;
    int savedPoints,savedUnlock;bool hadPoints,hadUnlock;int failures;
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    void Log(string s){File.AppendAllText(Output+"play.txt",s+"\n");Debug.Log("WEEK4 TEST: "+s);}
    void Check(bool ok,string s){Log((ok?"PASS: ":"FAIL: ")+s);if(!ok)failures++;}
    void Bind(){m=FindFirstObjectByType<SortieMission>();f=m.aircraft;body=f.GetComponent<Rigidbody>();if(f.GetComponent<Rota4ImpactProbe>()==null)f.gameObject.AddComponent<Rota4ImpactProbe>();}
    void Set(string key,object value){typeof(Rota4UcakKontrol).GetField(key,Private).SetValue(f,value);}
    void Awake(){DontDestroyOnLoad(gameObject);}
    IEnumerator Start()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        Application.runInBackground=true;
        File.WriteAllText(Output+"play.txt","REAL Unity Editor Play Mode, scripted pilot and controlled physics fixtures. Not a human playtest.\n");
        hadPoints=PlayerPrefs.HasKey(Rota4Career.PointsKey);hadUnlock=PlayerPrefs.HasKey(Rota4Career.UnlockKey);
        savedPoints=PlayerPrefs.GetInt(Rota4Career.PointsKey);savedUnlock=PlayerPrefs.GetInt(Rota4Career.UnlockKey);
        PlayerPrefs.DeleteKey(Rota4Career.PointsKey);PlayerPrefs.DeleteKey(Rota4Career.UnlockKey);
        yield return Reload();
        spawn=body.position;
        Check(!m.radar.Goruyor,"Spawn outside radar detection");
        Check(m.Score==0 && m.Completed==0 && m.Remaining>m.sortieDuration-.5f,"Fresh score, targets and configured countdown");
        // Attempt a complete sortie with real Rigidbody forces and controller inputs.
        // Extended test deadline prevents the new countdown hiding flight diagnostics.
        waypoints=m.objectives.Select(o=>o.landmark.position+Vector3.up*85).Concat(new[]{new Vector3(-300,85,-300),new Vector3(-200,65,-600),new Vector3(0,45,-700),new Vector3(0,30,-400),new Vector3(0,.2f,110)}).ToArray();
        drive=true;waypoint=0;trialStart=Time.time;Time.timeScale=3;
        float maxY=spawn.y,minVS=0,maxVS=0;bool lifted=false;float takeoff=-1;
        while(Time.time-trialStart<300 && !m.Finished)
        {
            if(!f.Yerde && body.position.y>spawn.y+2 && !lifted){lifted=true;takeoff=Time.time-trialStart;}
            maxY=Mathf.Max(maxY,body.position.y);minVS=Mathf.Min(minVS,f.DikeyHiz);maxVS=Mathf.Max(maxVS,f.DikeyHiz);
            if(Time.frameCount%60==0)File.AppendAllText(Output+"flight.csv",$"{Time.time-trialStart:F2},{body.position.x:F2},{body.position.y:F2},{body.position.z:F2},{f.Hiz:F2},{f.DikeyHiz:F2},{waypoint},{m.Completed}\n");
            yield return null;
        }
        drive=false;Time.timeScale=1;
        Log($"FLIGHT ATTEMPT: elapsed={m.Elapsed:F2}s, score={m.Score}, objectives={m.Completed}/3, success={m.Finished&&!m.Failed}, reason={m.CrashReason}, takeoff={takeoff:F2}s, maxAltitude={maxY:F2}m, verticalVelocity=[{minVS:F2},{maxVS:F2}]m/s. Pilot is scripted; uses saved scene countdown.");
        Check(lifted,"Real controller/physics takeoff under scripted input");
        if(m.Finished&&!m.Failed) {File.WriteAllText(Output+"completed-flight.txt",$"elapsed={m.Elapsed:F3};score={m.Score};scripted physics pilot, not human observation");yield return Screenshot("flight-success.png");}
        // Reset after flight attempt; controlled fixtures below test event and UI plumbing,
        // not route timing or approach skill.
        PlayerPrefs.DeleteKey(Rota4Career.PointsKey);PlayerPrefs.DeleteKey(Rota4Career.UnlockKey);
        yield return Reload();
        for(int sortie=0;sortie<3;sortie++)
        {
            if(sortie>0)yield return RestartSuccess();
            Bind();spawn=body.position;body.constraints=RigidbodyConstraints.FreezeAll;
            int unlockEvents=0;var career=FindFirstObjectByType<Rota4Career>();career.UcakAcildi+=()=>unlockEvents++;
            for(int i=0;i<3;i++)
            {
                body.position=m.objectives[i].landmark.position+Vector3.up*80;Physics.SyncTransforms();
                yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();yield return null;
                Check(m.Score==(i+1)*100 && m.Completed==i+1,$"Sortie {sortie+1} actual trigger {i+1}: once-only +100");
                var pos=body.position;body.position+=Vector3.up*250;Physics.SyncTransforms();yield return new WaitForFixedUpdate();
                body.position=pos;Physics.SyncTransforms();yield return new WaitForFixedUpdate();yield return null;
                Check(m.Score==(i+1)*100,"Duplicate overlap cannot award twice");
            }
            Check(m.Returning,"All targets activate return-to-base");
            body.position=spawn;Physics.SyncTransforms();yield return new WaitForFixedUpdate();yield return new WaitForSeconds(1.8f);
            Check(m.Finished&&!m.Failed&&m.Score==370&&m.LandingScore==30&&m.NoDamageScore==40,"Controlled base fixture: 300+30+40=370 success");
            if(sortie==0)yield return Screenshot("success.png");
            Check(career.TotalPoints==(sortie+1)*370,"Career accumulates across real scene reloads");
            Check(career.HurricaneUnlocked==(sortie==2)&&unlockEvents==(sortie==2?1:0),"1110 threshold unlocks exactly once on third completed sortie");
            if(sortie==0)File.WriteAllText(Output+"scoring-fixture.txt",$"score={m.Score};elapsed={m.Elapsed:F3};IMPORTANT: controlled teleported trigger/base fixtures, NOT measured route flight duration; initial threshold 400; revised threshold {career.hurricaneThreshold}");
        }
        yield return RestartSuccess();
        Check(!m.Finished&&m.Score==0&&m.Completed==0&&m.Remaining>m.sortieDuration-.5f&&m.objectives.All(t=>!t.photographed)&&!body.isKinematic,"Success restart resets scene, score, targets, physics, timer");
        m.AdvanceClock(m.sortieDuration-9);yield return null;
        var hud=FindFirstObjectByType<SortieHUD>();
        Check(m.Remaining<=10&&hud.timerText.color.r>.7f&&hud.timerText.color.g<.1f,"Last ten seconds countdown red");
        m.AdvanceClock(20);yield return null;
        var over=FindFirstObjectByType<Rota4GameOverUI>();
        Check(m.Failed&&m.TimedOut&&over.panel.activeSelf&&over.headline.text=="SÜRE DOLDU"&&!f.enabled&&body.isKinematic,"Timeout panel and physics/mission stop");
        int score=m.Score;Check(!m.RegisterPhoto(m.objectives[0])&&m.Score==score,"No score after timeout");
        yield return Screenshot("timeout.png");
        Click(over.restartButton);yield return null;yield return new WaitForSeconds(.15f);Bind();
        Check(!m.Finished&&m.Score==0&&m.Elapsed<1,"Failure restart through UI click handler");
        m.sortieDuration=m.Elapsed+.2f;yield return new WaitForSeconds(.35f);
        Check(m.TimedOut&&m.Finished,"Actual Update clock expires without direct timer call");
        Click(FindFirstObjectByType<Rota4GameOverUI>().restartButton);yield return null;yield return new WaitForSeconds(.15f);Bind();
        // Actual physics hard-impact fixture: first arm in clear air, then fall.
        body.position=m.objectives[0].landmark.position+Vector3.up*80;Physics.SyncTransforms();yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();
        body.position=spawn+Vector3.up*20;body.linearVelocity=Vector3.forward*12;Physics.SyncTransforms();
        yield return new WaitForSeconds(.35f);
        Check(m.crashDetector.Armed,"Crash detector arms only after airborne clearance");
        body.position=spawn+Vector3.up*3;body.linearVelocity=Vector3.down*12;Physics.SyncTransforms();
        float deadline=Time.time+3;while(!m.Finished&&Time.time<deadline)yield return null;
        Check(m.Failed&&!m.TimedOut&&body.isKinematic&&m.Score==100&&m.LandingScore==0&&m.NoDamageScore==0,"Real physics hard impact retains photo points without success bonuses");
        yield return Screenshot("crash.png");
        over=FindFirstObjectByType<Rota4GameOverUI>();
        if(m.Finished){Click(over.restartButton);yield return null;yield return new WaitForSeconds(.15f);Bind();}
        Check(!m.Finished&&m.Score==0&&!m.crashDetector.Armed,"Crash restart resets detector and score");
        // Pure classifier is explicitly separate from physical contact tests.
        Check(m.crashDetector.EvaluateImpact(true,true,1.5f,18,1.5f,5,3)==null,"Gentle touchdown classifier accepts safe pitch/bank/sink");
        Check(m.crashDetector.EvaluateImpact(true,true,8,18,8,5,3)!=null,"Hard touchdown classifier rejects high sink");
        yield return Screenshot("cockpit.png");
        RestorePrefs();Time.timeScale=1;
        File.WriteAllText(Output+"play-done.txt",$"Executed Play Mode; assertion failures={failures}. Check play.txt; scripted flight and fixture results distinguished.");
    }
    IEnumerator Reload(){SceneManager.LoadScene(Path);yield return null;yield return new WaitForSeconds(.1f);Bind();}
    IEnumerator RestartSuccess(){var h=FindFirstObjectByType<SortieHUD>();Click(h.completePanel.GetComponentInChildren<Button>());yield return null;yield return new WaitForSeconds(.1f);Bind();}
    void Click(Button b)
    {
        Check(b!=null&&b.interactable&&b.gameObject.activeInHierarchy,"Restart button active/interactable");
        if(b==null)return;
        Canvas.ForceUpdateCanvases();
        var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,b.transform.position)};
        var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
        Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==b,"GraphicRaycaster reaches restart button, no blocking overlay");
        ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerClickHandler);
    }
    IEnumerator Screenshot(string name)
    {
        yield return null;
        var camera=m.view;var canvas=FindFirstObjectByType<SortieHUD>().GetComponent<Canvas>();
        var old=camera.targetTexture;var active=RenderTexture.active;var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
        var rt=new RenderTexture(1920,1080,24);var tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;camera.targetTexture=rt;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply();File.WriteAllBytes(Output+name,tex.EncodeToPNG());}
        finally{camera.targetTexture=old;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;RenderTexture.active=active;rt.Release();Destroy(rt);Destroy(tex);}
    }
    void LateUpdate()
    {
        if(!drive||f==null||m.Finished)return;
        var target=waypoints[Mathf.Min(waypoint,waypoints.Length-1)];
        Vector3 diff=target-body.position;
        if(new Vector2(diff.x,diff.z).magnitude<27 && waypoint<waypoints.Length-1)waypoint++;
        float currentPitch=Mathf.Asin(Mathf.Clamp(f.transform.forward.y,-1,1))*Mathf.Rad2Deg;
        bool approach=waypoint==waypoints.Length-1;
        // Line up well south of the runway. On final, follow the runway centerline
        // instead of turning back toward a passed waypoint near the hangars.
        float bearing=approach ? Mathf.Atan2(-body.position.x,100)*Mathf.Rad2Deg : Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg;
        float yawError=Mathf.DeltaAngle(f.transform.eulerAngles.y,bearing);
        float targetSpeed=approach?(body.position.y<5?11:17):27;
        if(approach)diff.y=Mathf.Max(.2f,(20-body.position.z)*.055f)-body.position.y;
        float vs=Mathf.Clamp(diff.y*.16f,-3,4);
        float trim=Mathf.Lerp(.65f,.15f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,26,f.Hiz)));
        float required=body.mass*Physics.gravity.magnitude/(48*Mathf.Max(100,f.Hiz*f.Hiz));
        float trimAngle=Mathf.Clamp((required-trim)/.055f,-4,12);
        float desiredPitch=Mathf.Clamp(trimAngle+Mathf.Atan2(vs+(vs-f.DikeyHiz)*.6f,Mathf.Max(10,f.Hiz))*Mathf.Rad2Deg,-14,18);
        if(approach&&body.position.y<4)desiredPitch=3;
        float pitch=Mathf.Clamp((currentPitch-desiredPitch)*.08f,-.8f,.8f);
        if(f.Yerde && m.Completed==0)pitch=f.Hiz>11?-.7f:0;
        Set("gazGirdisi",Mathf.Clamp((targetSpeed-f.Hiz)*.2f,-1,1));Set("hizliGaz",m.Completed==0&&waypoint==0&&f.Hiz<15);
        Set("pitchGirdisi",pitch);Set("turnInput",Mathf.Clamp(yawError*.035f-body.angularVelocity.y*.8f,-1,1));Set("manualRollInput",0f);Set("fren",approach&&f.Yerde);
        if(approach&&f.Yerde)Set("gazGirdisi",-1f);
    }
    void RestorePrefs(){if(hadPoints)PlayerPrefs.SetInt(Rota4Career.PointsKey,savedPoints);else PlayerPrefs.DeleteKey(Rota4Career.PointsKey);if(hadUnlock)PlayerPrefs.SetInt(Rota4Career.UnlockKey,savedUnlock);else PlayerPrefs.DeleteKey(Rota4Career.UnlockKey);PlayerPrefs.Save();}
    void OnDestroy(){RestorePrefs();Time.timeScale=1;}
}
public sealed class Rota4ImpactProbe:MonoBehaviour
{
    void OnCollisionEnter(Collision c)
    {
        string path=c.collider.name;var p=c.collider.transform.parent;while(p!=null){path=p.name+"/"+path;p=p.parent;}
        File.AppendAllText("Rota4Checks/Week4Final/contacts.txt",$"{Time.time:F2} aircraft={transform.position} object={path} bounds={c.collider.bounds} velocity={c.relativeVelocity}\n");
    }
}
#endif
