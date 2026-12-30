#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;

// Explicit automated Play fixtures, never attached to the saved scene or included in a build.
public sealed class Rota5BombaKontrolu : MonoBehaviour
{
    const string Reports="Rota5Checks/Phase4/";
    int failures;
    void Check(bool ok,string message){File.AppendAllText(Reports+"play.txt",(ok?"PASS: ":"FAIL: ")+message+"\n");if(!ok)failures++;}
    IEnumerator Start()
    {
        File.WriteAllText(Reports+"play.txt","Actual Unity Play Mode controlled fixtures, NOT manual flight/dive testing.\n");
        var tests=Run();
        while(true)
        {
            bool next;object value=null;
            try{next=tests.MoveNext();if(next)value=tests.Current;}catch(Exception e){Check(false,e.ToString());break;}
            if(!next)break;yield return value;
        }
        File.WriteAllText(Reports+"play-done.txt","Play fixtures executed; failures="+failures);
    }
    IEnumerator Run()
    {
        var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<Bomba>("Assets/Generated/Rota5/Weapons/Bomba.prefab");
        Check(prefab!=null&&prefab.GetComponentsInChildren<Collider>().Length==0&&prefab.GetComponent<Rigidbody>()==null,"Prefab uses only one integrator; no Rigidbody or collider double simulation");
        Vector3 p=Vector3.zero,v=new Vector3(20,-10,0);Bomba.Euler(ref p,ref v,Physics.gravity,.02f);
        Check(Vector3.Distance(v,new Vector3(20,-10,0)+Physics.gravity*.02f)<.00001f&&Vector3.Distance(p,v*.02f)<.00001f,"Semi-implicit Euler updates velocity BEFORE position");
        Vector3 o=new Vector3(10000,10000,10000);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.name="BombFixtureGround";ground.transform.position=o-Vector3.up*.5f;ground.transform.localScale=new Vector3(2000,1,2000);
        var target=ground.AddComponent<Rota5BombaTestHedefi>();var health=ground.GetComponent<Saglik>();
        var extra=new GameObject("SecondTargetCollider");extra.transform.SetParent(ground.transform,false);extra.transform.localPosition=new Vector3(0,-.1f,0);extra.AddComponent<BoxCollider>();
        var plane=new GameObject("BombCarrierFixture");plane.layer=2;plane.transform.position=o+Vector3.up*200;
        var rb=plane.AddComponent<Rigidbody>();rb.useGravity=false;
        var own=new GameObject("OwnCollider");own.transform.SetParent(plane.transform,false);own.transform.localPosition=Vector3.down*.8f;own.layer=2;own.AddComponent<BoxCollider>().size=Vector3.one*.1f;
        var reference=plane.AddComponent<Rota5UcakReferansi>();reference.fizikKoku=plane.transform;reference.govde=rb;
        var load=plane.AddComponent<BombaYuku>();load.ucak=reference;load.prefab=prefab;load.birakmaNoktasi=plane.transform;
        var hud=FindFirstObjectByType<DalisGostergesi>();var originalReference=hud.ucak;var originalLoad=hud.yuk;
        hud.ucak=reference;hud.yuk=load;
        plane.transform.rotation=Quaternion.Euler(60,0,0);Physics.SyncTransforms();hud.Yenile(true);
        Check(hud.PencereUygun&&Mathf.Abs(hud.DalisAcisi-60)<.01f&&Mathf.Abs(hud.AGL-200)<.01f&&hud.NoktaVar,"HUD reads actual60deg/200m AGL and predicts impact");
        plane.transform.rotation=Quaternion.Euler(30,0,0);Physics.SyncTransforms();hud.Yenile(true);Check(!hud.PencereUygun,"30deg dive is outside release window");
        plane.transform.position=o+Vector3.up*119;plane.transform.rotation=Quaternion.Euler(60,0,0);Physics.SyncTransforms();hud.Yenile(true);Check(!hud.PencereUygun,"119m AGL is outside release window");
        plane.transform.position=o+Vector3.up*120;plane.transform.rotation=Quaternion.Euler(45,0,0);Physics.SyncTransforms();hud.Yenile(true);Check(hud.PencereUygun,"45deg /120m boundary accepted");
        plane.transform.position=o+Vector3.up*260;plane.transform.rotation=Quaternion.Euler(70,0,0);Physics.SyncTransforms();hud.Yenile(true);Check(hud.PencereUygun,"70deg /260m boundary accepted");
        plane.transform.position=o+Vector3.up*10;plane.transform.rotation=Quaternion.identity;rb.linearVelocity=new Vector3(20,-10,0);Physics.SyncTransforms();
        Vector3 initial=plane.transform.position,initialVelocity=reference.BirakmaHizi(initial);
        bool predicted=Bomba.TahminEt(initial,initialVelocity,plane.transform,~0,Time.fixedDeltaTime,1250,out var predictedHit,out _);
        Check(load.Birak(out var bomb)&&load.Kalan==1&&bomb.Hiz==initialVelocity,"Release inherits aircraft point velocity and consumes exactly one bomb");
        int hits=0;Vector3 actualHit=Vector3.zero;bomb.Carpisti+=h=>{hits++;actualHit=h.point;};
        yield return new WaitForFixedUpdate();yield return null;
        if(bomb!=null)
        {
            float n=bomb.AdimSayisi,dt=Time.fixedDeltaTime;
            var expected=initial+initialVelocity*n*dt+Physics.gravity*dt*dt*(n*(n+1)*.5f);
            Check(n>0&&Vector3.Distance(bomb.transform.position,expected)<.04f&&Vector3.Distance(bomb.Hiz,initialVelocity+Physics.gravity*n*dt)<.001f,"Actual FixedUpdate trajectory matches discrete Euler closed form");
        }
        else Check(false,"Bomb should not hit ground in first step");
        float deadline=Time.time+3;while(hits==0&&Time.time<deadline){yield return new WaitForFixedUpdate();yield return null;}
        Check(predicted&&hits==1&&Vector3.Distance(actualHit,predictedHit.point)<.04f,"Actual impact agrees with same-physics prediction and fires once");
        Check(health.Can==0&&target.IsabetSayisi==1,"Isolated explosion damages test target once despite multiple colliders");
        plane.transform.position=o+Vector3.up*10;Physics.SyncTransforms();
        Check(load.Birak(out var second)&&load.Kalan==0&&!load.Birak(out _),"Capacity2 depletes; third release denied");
        if(second!=null)Destroy(second.gameObject);
        var fast=new GameObject("FastSweepFixture").AddComponent<Bomba>();fast.transform.position=o+new Vector3(100,2.6f,0);fast.Baslat(null,Vector3.down*260);bool swept=false;fast.Carpisti+=h=>swept=true;
        yield return new WaitForFixedUpdate();yield return null;
        Check(swept&&fast==null,"260m/s bomb sweeps full >5.2m step and hits thin ground without tunneling");
        hud.Yenile(true);Check(hud.metin.text.Contains("0/2")&&hud.metin.text.Contains("TÜKENDİ"),"HUD immediately shows depleted ammunition");
        hud.ucak=originalReference;hud.yuk=originalLoad;hud.Yenile(true);
        Destroy(plane);Destroy(ground);
    }
}
#endif
