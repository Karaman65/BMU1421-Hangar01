#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

// Controlled Play fixtures: explicit aircraft positioning/sensor injection is NOT a pilot flight test.
public sealed class Rota5GorevKontrolu : MonoBehaviour
{
    const string Reports="Rota5Checks/Phase5/";
    int failures;
    void Check(bool ok,string name){File.AppendAllText(Reports+"play.txt",(ok?"PASS: ":"FAIL: ")+name+"\n");if(!ok)failures++;}
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);File.WriteAllText(Reports+"play.txt","Actual Unity Play Mode controlled fixtures, NOT manual takeoff/landing/combat testing.\n");
        var tests=Run();while(true){bool next;object value=null;try{next=tests.MoveNext();if(next)value=tests.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}
        File.WriteAllText(Reports+"play-done.txt","Play fixtures executed; failures="+failures);
    }
    static Rota5GorevYoneticisi Mission()=>FindFirstObjectByType<Rota5GorevYoneticisi>();
    static void Ground(Rota5GorevYoneticisi m,bool value)=>typeof(Rota4UcakKontrol).GetField("<Yerde>k__BackingField",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(m.ucus,value);
    static void Place(Rota5GorevYoneticisi m,Vector3 point){m.ucak.govde.position=point;m.ucak.fizikKoku.position=point;m.ucak.fizikKoku.rotation=Quaternion.identity;Physics.SyncTransforms();}
    static void Fixture(Rota5GorevYoneticisi m)
    {
        m.ucus.enabled=false;m.kaza.enabled=false;m.ucak.kontrol=null;
        m.ucak.govde.linearVelocity=Vector3.zero;m.ucak.govde.angularVelocity=Vector3.zero;m.ucak.govde.isKinematic=true;
        foreach(var gun in m.toplar)gun.enabled=false;
    }
    static void DepartReturn(Rota5GorevYoneticisi m,Vector3 spawn)
    {
        Place(m,m.pist.position+m.pist.forward*500+Vector3.up*200);Ground(m,false);m.Guncelle(0);
        Place(m,spawn);Ground(m,true);
    }
    void Fresh(Rota5GorevYoneticisi m,string label)
    {
        Check(m!=null&&!m.Bitti&&m.Puan==0&&m.YokEdilen==0&&m.yuk.Kalan==2&&m.KalanSure>175&&m.ucak.saglik.Can==100&&m.KullanilanIkmal==0&&m.AtilanBomba==0&&m.depolar.All(d=>d.Can==d.enCokCan&&d.GetComponent<Collider>().enabled)&&m.toplar.All(g=>g.enabled)&&m.ucus.enabled&&!m.ucak.govde.isKinematic,label+"; score reset0");
    }
    void ClickRestart(Rota5GorevYoneticisi m)
    {
        var hud=FindFirstObjectByType<Rota5GorevHUD>();hud.Yenile();
        Check(hud.sonucPaneli.activeInHierarchy&&hud.yeniden.interactable&&hud.yeniden.targetGraphic.raycastTarget&&EventSystem.current!=null,"Result panel has active clickable restart and actual statistics");
        Check(hud.istatistik.text.Contains(m.YokEdilen+"/4")&&hud.istatistik.text.Contains(m.AtilanBomba.ToString())&&hud.istatistik.text.Contains("Toplam puan: "+m.Puan),"Debrief statistics and numerical score use mission state");
        var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left};
        ExecuteEvents.Execute(hud.yeniden.gameObject,pointer,ExecuteEvents.pointerClickHandler);
    }
    IEnumerator Run()
    {
        yield return null;
        var m=Mission();Fresh(m,"Initial 180 seconds, 2 bombs, 4 intact depots, health100 and three active guns");
        Check(Application.CanStreamedLevelBeLoaded(m.gameObject.scene.path),"Rota5 is loadable in active Build scene list");
        Check(m.toplar.All(g=>g.radar!=null&&g.ses!=null&&g.rota5Gorev==m&&g.hedefSaglik==m.ucak.saglik),"All three guns retain visual/acoustic sensors and aircraft health references");
        Vector3 spawn=m.ucak.fizikKoku.position;Fixture(m);Ground(m,true);m.Guncelle(4);
        Check(m.KullanilanIkmal==0&&m.yuk.Kalan==2&&Mathf.Abs(m.KalanSure-176)<.1f,"Initial runway contact cannot grant resupply/time");
        int endEvents=0;m.GorevBitti+=()=>endEvents++;
        for(int i=0;i<4;i++)
        {
            if(i==2)
            {
                DepartReturn(m,spawn);float before=m.KalanSure;m.Guncelle(1);Check(m.yuk.Kalan==0,"Resupply requires dwell time");m.Guncelle(2.01f);
                Check(m.yuk.Kalan==2&&m.KullanilanIkmal==1&&Mathf.Abs(m.KalanSure-(before-3.01f+90))<.02f,"Safe base stop restores2 bombs and adds exactly90 seconds");
                m.Guncelle(4);Check(m.KullanilanIkmal==1&&m.yuk.Kalan==2,"Standing in base does not repeat resupply");
            }
            var d=m.depolar[i];Place(m,d.transform.position+Vector3.up*15);Ground(m,false);
            var visual=FindFirstObjectByType<Rota5HurricaneGorseli>();
            var port=m.yuk.birakmaNoktasi;
            Check(m.yuk.Birak(out var bomb),"Release mission bomb "+(i+1));
            Check(visual!=null&&port==(i%2==0?visual.sol:visual.sag)&&bomb!=null&&Vector3.Distance(bomb.transform.position,port.position)<.001f,"Actual bomb spawns at alternating Hurricane left/right rack");
            float deadline=Time.time+4;while(!d.YokEdildi&&Time.time<deadline){yield return new WaitForFixedUpdate();yield return null;}
            Check(d.YokEdildi&&m.YokEdilen==i+1&&m.Puan==(i+1)*m.depoPuani,"Actual Euler/swept bomb explosion destroys depot and awards configured points "+(i+1));
            d.Vur(100);Check(m.YokEdilen==i+1&&m.Puan==(i+1)*m.depoPuani,"Destroyed depot cannot count/score twice");
        }
        Check(m.Bitti&&m.Kazandi&&m.AtilanBomba==4&&m.KullanilanIkmal==1&&endEvents==1&&!m.yuk.enabled&&m.toplar.All(g=>!g.enabled),"Four destroyed depots win exactly once; controls, guns and bombing stop");
        float clock=m.KalanSure;m.Guncelle(20);Check(m.KalanSure==clock,"Finished mission clock is frozen");
        ClickRestart(m);yield return null;yield return new WaitForFixedUpdate();yield return null;
        m=Mission();Fresh(m,"Success button reload resets depots/ammo/timer/health/enemies/physics");spawn=m.ucak.fizikKoku.position;Fixture(m);
        for(int pass=0;pass<3;pass++)
        {
            Place(m,m.pist.position+Vector3.up*100);Ground(m,false);
            for(int n=0;n<2;n++){Check(m.yuk.Birak(out var b),"Fixture expends ammunition before resupply attempt");if(b!=null){b.enabled=false;Destroy(b.gameObject);}}
            if(pass==0){Place(m,spawn);Ground(m,true);m.Guncelle(3.1f);Check(m.KullanilanIkmal==0,"Empty load at spawn still requires a qualifying departure");}
            DepartReturn(m,spawn);float before=m.KalanSure;m.Guncelle(3.1f);
            if(pass<2)Check(m.KullanilanIkmal==pass+1&&m.yuk.Kalan==2,"Resupply allowance "+(pass+1)+" accepted after departure and empty load");
            else Check(m.KullanilanIkmal==2&&m.yuk.Kalan==0&&Mathf.Abs(m.KalanSure-(before-3.1f))<.01f,"Third resupply denied: finite limit prevents unlimited ammunition/time");
        }
        m.Guncelle(m.KalanSure+1);Check(m.Bitti&&!m.Kazandi&&m.Neden=="SÜRE DOLDU","Countdown zero fails mission");
        int count=m.YokEdilen;m.depolar[0].Vur(999);Check(m.YokEdilen==count&&!m.depolar[0].YokEdildi,"Post-failure depot damage/progression blocked");
        ClickRestart(m);yield return null;yield return new WaitForFixedUpdate();yield return null;
        m=Mission();Fresh(m,"Timeout restart resets complete state");
        m.ucak.saglik.Vur(100);Check(m.Bitti&&!m.Kazandi&&m.Neden=="UÇAK VURULDU"&&!m.ucus.enabled,"Existing Saglik death event fails/stops mission");
        ClickRestart(m);yield return null;yield return new WaitForFixedUpdate();yield return null;
        m=Mission();Fresh(m,"Health failure restart resets complete state");
        typeof(Rota4CrashDetector).GetField("armed",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(m.kaza,true);
        typeof(Rota4CrashDetector).GetMethod("Crash",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(m.kaza,new object[]{"Controlled event integration test"});
        Check(m.Bitti&&!m.Kazandi&&m.Neden.StartsWith("ÇAKILDIN"),"Existing crash event reaches Rota5 failure handler");
        ClickRestart(m);yield return null;yield return new WaitForFixedUpdate();yield return null;
        m=Mission();Fresh(m,"Crash restart resets complete state");
        // Configurable health and multi-collider blast deduplication in an isolated real physics fixture.
        Vector3 o=new Vector3(10000,10000,10000);var fixture=GameObject.CreatePrimitive(PrimitiveType.Cube);fixture.SetActive(false);fixture.transform.position=o;
        fixture.transform.localScale=new Vector3(10,1,10);fixture.AddComponent<SphereCollider>();var depot=fixture.AddComponent<Rota5MuhimmatDeposu>();depot.enCokCan=200;int depotEvents=0;depot.YokOldu+=d=>depotEvents++;fixture.SetActive(true);
        var projectile=Instantiate(m.yuk.prefab,o+Vector3.up*3,Quaternion.identity);projectile.Baslat(null,Vector3.down*260);
        yield return new WaitForFixedUpdate();yield return null;
        Check(depot.Can==0&&depot.YokEdildi&&depotEvents==1,"Configurable200HP depot is instantly destroyed by bomb exactly once across multiple colliders");
        Destroy(fixture);
    }
}
#endif
