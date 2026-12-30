#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;

// Explicit automated Play fixtures; never attached to the saved scene/player build.
public sealed class Rota5MermiKontrolu : MonoBehaviour
{
    int failures;
    void Check(bool ok,string message){File.AppendAllText("Rota5Checks/Phase3/play.txt",(ok?"PASS: ":"FAIL: ")+message+"\n");if(!ok)failures++;}
    IEnumerator Start()
    {
        File.WriteAllText("Rota5Checks/Phase3/play.txt","Actual Unity Play Mode; controlled fixtures, NOT player flight testing.\n");
        var tests=Run();
        while(true)
        {
            bool next;object value=null;
            try{next=tests.MoveNext();if(next)value=tests.Current;}
            catch(Exception e){Check(false,e.ToString());break;}
            if(!next)break;yield return value;
        }
        File.WriteAllText("Rota5Checks/Phase3/play-done.txt","Play fixtures executed; failures="+failures);
    }
    IEnumerator Run()
    {
        Vector3 o=new Vector3(10000,10000,10000);
        var shooter=new GameObject("ShooterFixture");shooter.transform.position=o;shooter.layer=2;
        var self=new GameObject("OwnCollider");self.transform.SetParent(shooter.transform,false);self.transform.localPosition=Vector3.forward*.1f;self.layer=2;self.AddComponent<BoxCollider>().size=new Vector3(.1f,.1f,.1f);
        var plane=new GameObject("AircraftFixture");plane.transform.position=o;plane.layer=2;var health=plane.AddComponent<Saglik>();
        var target=new GameObject("TargetCollider");target.transform.SetParent(plane.transform,false);target.transform.localPosition=Vector3.forward*2.6f;target.layer=2;var box=target.AddComponent<BoxCollider>();box.size=new Vector3(1,1,4.8f);
        var second=new GameObject("SecondAircraftCollider");second.transform.SetParent(plane.transform,false);second.transform.localPosition=Vector3.forward*3;second.layer=2;second.AddComponent<BoxCollider>();
        var trigger=new GameObject("IgnoredTrigger");trigger.transform.position=o+Vector3.forward*.17f;trigger.AddComponent<BoxCollider>().isTrigger=true;
        Physics.SyncTransforms();
        Check(Mathf.Abs(Mermi.Hiz*.02f-5.2f)<.00001f,"260 m/s x 0.02 s = 5.2 m");
        Check(!box.bounds.Contains(o)&&!box.bounds.Contains(o+Vector3.forward*5.2f),"Discrete endpoints skip a 4.8m target (0.2..5.0)");
        int events=0;health.CanDegisti+=(a,b)=>events++;
        var bullet=new GameObject("SweptBullet").AddComponent<Mermi>();bullet.transform.position=o;bullet.Baslat(shooter.transform,health,Vector3.forward);
        yield return new WaitForFixedUpdate();yield return null;
        Check(health.Can==75&&events==1&&bullet==null,"Actual FixedUpdate sweep ignores shooter/trigger, hits aircraft layer2, applies25 via Saglik, destroys projectile");
        yield return new WaitForFixedUpdate();Check(health.Can==75&&events==1,"Multiple aircraft colliders cannot produce repeat damage");
        // Sensor selection fixtures using the real Phase2 components.
        plane.transform.position=o+Vector3.forward*100;
        var flight=plane.AddComponent<Rota4UcakKontrol>();var rb=plane.GetComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.FreezeAll;rb.useGravity=false;
        typeof(Rota4UcakKontrol).GetField("throttle",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(flight,.8f);
        var radar=shooter.AddComponent<Rota5Radar>();radar.hedef=plane.transform;
        var history=plane.AddComponent<UcakSesGecmisi>();history.ucak=flight;
        var ears=shooter.AddComponent<SesDinleyici>();ears.gecmis=history;
        var fire=shooter.AddComponent<TopcuAtes>();fire.radar=radar;fire.ses=ears;
        Physics.SyncTransforms();radar.Yenile();
        Check(radar.Goruyor&&fire.HedefSec(out var direct)&&direct==plane.transform.position,"Visual target uses current aircraft position");
        var data=new TerrainData{heightmapResolution=33,size=new Vector3(20,30,40)};var heights=new float[33,33];
        for(int z=0;z<33;z++)for(int x=0;x<33;x++)heights[z,x]=.8f*Mathf.Sin(z/32f*Mathf.PI);data.SetHeights(0,0,heights);
        var hill=new GameObject("TerrainObstruction");hill.transform.position=o+new Vector3(-10,-10,30);hill.AddComponent<TerrainCollider>().terrainData=data;
        Physics.SyncTransforms();radar.Yenile();Check(!radar.Goruyor&&radar.Engelli,"Actual TerrainCollider prevents visual targeting");
        double now=Time.timeAsDouble;history.Temizle();
        for(int i=0;i<=20;i++){double t=now-2+i*.1;history.Kaydet(t,plane.transform.position-Vector3.right*(float)((now-t)*30),.8f);}
        ears.Algila(now);
        Check(ears.Duyuyor&&fire.HedefSec(out var delayed)&&delayed==ears.DuyulanKonum&&Vector3.Distance(delayed,plane.transform.position)>1,"Acoustic-only target is interpolated delayed position");
        ears.enabled=false;Check(!fire.HedefSec(out _),"No visual/acoustic detection means no firing target");
        Check(fire.Sacilma(14.99f)==6&&fire.Sacilma(15)==0&&fire.Sacilma(460)==0&&Mathf.Abs(fire.Sacilma(460.01f)-4.2f)<.0001f,"Instructor altitude bands, including 15/460 boundaries");
        Destroy(hill);Destroy(data);Destroy(trigger);Destroy(plane);Destroy(shooter);
    }
}
#endif
