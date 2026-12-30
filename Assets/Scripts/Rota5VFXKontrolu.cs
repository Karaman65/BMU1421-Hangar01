#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Controlled actual Play Mode regression and rendered snapshots; not human gameplay.
public sealed class Rota5VFXKontrolu:MonoBehaviour
{
    const string Dir="Rota5Checks/VFX/";int failures;
    void Check(bool value,string message){File.AppendAllText(Dir+"play.txt",(value?"PASS: ":"FAIL: ")+message+"\n");if(!value)failures++;}
    IEnumerator Start()
    {
        Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"play.txt","Actual Unity6000.3.22f1 Play Mode controlled VFX fixtures and camera-render snapshots; NOT manual flight.\n");
        DontDestroyOnLoad(gameObject);
        var run=Run();while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}
        File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    IEnumerator Run()
    {
        var mission=FindFirstObjectByType<Rota5GorevYoneticisi>();
        var prefab=mission.yuk.prefab;var visual=prefab.GetComponent<Rota5BombaGorseli>();
        Check(visual!=null&&visual.gorselOlcegi==2&&visual.gorselKok.localScale==Vector3.one*2&&prefab.transform.localScale==Vector3.one,"Only visual mesh scaled2x; physics root scale1");
        var old=UnityEditor.AssetDatabase.LoadAssetAtPath<Bomba>("Assets/Generated/Rota5/Weapons/BombaGorev.prefab");
        Check(prefab.maksOmur==old.maksOmur&&prefab.carpismaMaskesi==old.carpismaMaskesi&&prefab.GetComponent<Rota5DepoHasari>().yaricap==old.GetComponent<Rota5DepoHasari>().yaricap&&prefab.GetComponent<Rota5DepoHasari>().hasar==old.GetComponent<Rota5DepoHasari>().hasar,"Original life, mask, damage/radius retained");
        Check(prefab.GetComponents<Bomba>().Length==1&&prefab.GetComponents<Rota5DepoHasari>().Length==1&&prefab.GetComponentsInChildren<Collider>().Length==0&&prefab.GetComponent<Rigidbody>()==null&&!prefab.GetComponent<Rota5BombaEtkisi>().gorsel,"One integrator/damage subscriber; no collider or obsolete sphere");
        var adapter=mission.ucak.gorselKok.GetComponent<Rota5HurricaneGorseli>();
        Check(adapter.sol!=null&&adapter.sag!=null&&adapter.sol!=adapter.sag,"Both Hurricane bomb mounts retained");
        var realCamera=FindFirstObjectByType<Rota5GorevHUD>().kamera;var shake=realCamera.GetComponent<Rota5PatlamaSarsintisi>();
        Check(shake.sure>=.35f&&shake.sure<=.45f&&realCamera.GetComponent<UcakTakipKamerasi>().enabled,"Short shake layers onto active unmodified follow camera");
        var canvas=FindFirstObjectByType<Rota5GorevHUD>().GetComponent<Canvas>();
        Check(canvas.renderMode==RenderMode.ScreenSpaceOverlay,"Cockpit HUD remains screen-space overlay, independent of shake");
        Vector3 origin=new Vector3(10000,10000,10000);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.name="VFXFixtureGround";ground.transform.position=origin+Vector3.down*.5f;ground.transform.localScale=new Vector3(150,1,150);
        var depot=GameObject.CreatePrimitive(PrimitiveType.Cube);depot.SetActive(false);depot.name="VFXDamageFixture";
        depot.transform.position=origin+new Vector3(0,1,0);depot.transform.localScale=new Vector3(8,2,8);
        var health=depot.AddComponent<Rota5MuhimmatDeposu>();health.enCokCan=200;depot.SetActive(true);
        var cameraObject=new GameObject("VFXSnapshotCamera",typeof(Camera));var camera=cameraObject.GetComponent<Camera>();camera.fieldOfView=52;camera.farClipPlane=120;
        cameraObject.transform.position=origin+new Vector3(22,13,-28);cameraObject.transform.LookAt(origin+Vector3.up*4);
        var nearShake=cameraObject.AddComponent<Rota5PatlamaSarsintisi>();
        var bomb=Instantiate(prefab,origin+Vector3.up*12,Quaternion.identity);bomb.Baslat(null,new Vector3(0,-5,0));
        var reference=new GameObject("EulerReference").AddComponent<Bomba>();reference.transform.position=bomb.transform.position;reference.Baslat(null,bomb.Hiz);
        Physics.SyncTransforms();Bomba.TahminEt(bomb.transform.position,bomb.Hiz,null,bomb.carpismaMaskesi,Time.fixedDeltaTime,1250,out var expected,out _);
        int impacts=0,visualEvents=0;Vector3 actual=Vector3.zero;
        Action<Scene,Vector3> observe=(scene,point)=>{visualEvents++;};Rota5PatlamaGorseli.Patladi+=observe;
        bomb.Carpisti+=hit=>{impacts++;actual=hit.point;};
        for(int i=0;i<4;i++){yield return new WaitForFixedUpdate();yield return null;}
        Check(Vector3.Distance(bomb.transform.position,reference.transform.position)<.00001f&&Vector3.Distance(bomb.Hiz,reference.Hiz)<.00001f,"2x visual bomb matches unchanged Euler position/velocity after real physics steps");
        Destroy(reference.gameObject);Snapshot(camera,Dir+"falling-bomb.png");
        float deadline=Time.time+3;while(impacts==0&&Time.time<deadline)yield return null;
        Rota5PatlamaGorseli.Patladi-=observe;
        Check(impacts==1&&visualEvents==1&&Vector3.Distance(actual,expected.point)<.001f,"Actual swept impact matches prediction; exactly one VFX event");
        Check(nearShake.SonSiddet>0,"Actual nearby bomb event reaches camera shake subscriber");
        Check(health.Can==100,"Actual explosion inflicts100 damage exactly once, not twice");
        var fx=GameObject.Find("Rota5_PatlamaVFX");
        Check(fx!=null&&Vector3.Distance(fx.transform.position,actual+expected.normal*.12f)<.001f&&Vector3.Dot(fx.transform.up,expected.normal)>.999f,"VFX uses actual impact point and surface normal");
        Check(fx.GetComponentsInChildren<ParticleSystem>().Length==6&&fx.GetComponentsInChildren<Collider>().Length==0,"Six bounded particle layers; no physics colliders");
        Check(fx.GetComponentsInChildren<ParticleSystemRenderer>().All(r=>r.sharedMaterial.shader.name=="Universal Render Pipeline/Particles/Unlit"),"All VFX materials use URP particle shader");
        yield return new WaitForSeconds(.06f);Snapshot(camera,Dir+"explosion-flash.png");
        yield return new WaitForSeconds(.35f);Snapshot(camera,Dir+"explosion-fire.png");
        yield return new WaitForSeconds(1.8f);Snapshot(camera,Dir+"explosion-smoke.png");
        var particles=fx.GetComponentsInChildren<ParticleSystem>();
        Check(particles.Sum(p=>p.particleCount)>0&&particles.All(p=>!p.main.loop&&p.main.maxParticles<=30),"Smoke remains at2.2s; all effects bounded bursts, <=30 particles/layer");
        // Actual render callback test: shake must be applied transiently then restore exact pose.
        var follow=realCamera.GetComponent<UcakTakipKamerasi>();follow.enabled=false;
        var pose=realCamera.transform.position;var rotation=realCamera.transform.rotation;var hudPose=canvas.transform.position;
        shake.Salla(pose+Vector3.forward*5);float near=shake.SonSiddet;
        shake.Salla(pose+Vector3.forward*90);float mid=shake.SonSiddet;
        shake.Salla(pose+Vector3.forward*500);float far=shake.SonSiddet;
        Check(near>mid&&mid>=far&&Mathf.Abs(far-shake.asgariSiddet)<.001f,"Shake distance falloff retains configurable distant minimum");
        bool observedOffset=false;
        Action<ScriptableRenderContext,Camera> sample=(context,c)=>{if(c==realCamera)observedOffset|=Vector3.Distance(pose,c.transform.position)>.00001f;};
        RenderPipelineManager.beginCameraRendering+=sample;
        yield return null;
        for(int i=0;i<5;i++){Snapshot(realCamera,Dir+"shake-check.png");yield return null;}
        RenderPipelineManager.beginCameraRendering-=sample;
        Check(observedOffset,"Actual URP render callback applies short camera offset");
        Check(Vector3.Distance(realCamera.transform.position,pose)<.000001f&&Quaternion.Angle(realCamera.transform.rotation,rotation)<.001f&&canvas.transform.position==hudPose,"Render-end restores exact camera pose; HUD never moved");
        yield return new WaitForSeconds(.4f);
        Check(Vector3.Distance(realCamera.transform.position,pose)<.000001f,"No permanent shake offset after duration");
        // Sloped normal: presentation itself must work away from horizontal ground.
        var source=prefab.GetComponent<Rota5PatlamaGorseli>();var sloped=source.Olustur(origin+Vector3.right*35,new Vector3(.6f,.8f,0),gameObject.scene);
        Check(Vector3.Dot(sloped.transform.up,new Vector3(.6f,.8f,0))>.999f,"Sloped-surface VFX orientation supported");
        Destroy(sloped);follow.enabled=true;Destroy(cameraObject);Destroy(ground);Destroy(depot);
        float cleanup=Time.time+9;while(fx!=null&&Time.time<cleanup)yield return null;
        Check(fx==null,"Explosion self-cleans without persistent objects/material allocations");
        SceneManager.LoadScene("Assets/Generated/Rota5/Rota5.unity");yield return null;yield return null;
        Directory.CreateDirectory("Rota5Checks/Phase5");string done="Rota5Checks/Phase5/play-done.txt";if(File.Exists(done))File.Delete(done);
        new GameObject("VFX mission regressions").AddComponent<Rota5GorevKontrolu>();
        float end=Time.realtimeSinceStartup+70;while(!File.Exists(done)&&Time.realtimeSinceStartup<end)yield return null;
        Check(File.Exists(done)&&File.ReadAllText(done).Contains("failures=0"),"Existing mission/racks/damage/scoring/resupply/restart Play fixtures remain green");
    }
    static void Snapshot(Camera camera,string path)
    {
        var rt=new RenderTexture(1280,720,24);var previous=camera.targetTexture;var active=RenderTexture.active;
        try
        {
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());Destroy(image);
        }
        finally{camera.targetTexture=previous;RenderTexture.active=active;rt.Release();Destroy(rt);}
    }
}
#endif
