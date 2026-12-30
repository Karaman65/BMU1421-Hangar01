#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only collision fixtures. No human flight result is inferred from these tests.
public sealed class Rota7TekBombaDeneyi : MonoBehaviour
{
    int failures;
    void Check(bool ok,string text) { File.AppendAllText("BridgeOneChecks/play.txt",(ok?"PASS: ":"FAIL: ")+text+"\n");if(!ok)failures++; }
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);Directory.CreateDirectory("BridgeOneChecks");
        File.WriteAllText("BridgeOneChecks/play.txt","Actual Unity Play: real bomb prefab and swept collisions; controlled positions, no manual flight.\n");
        Time.timeScale=3;var steps=Run();
        while(true){object item=null;bool more;try {more=steps.MoveNext();if(more)item=steps.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!more)break;yield return item;}
        Time.timeScale=1;File.WriteAllText("BridgeOneChecks/done.txt","failures="+failures);
    }
    IEnumerator Run()
    {
        for(int test=0;test<13;test++)
        {
            SceneManager.LoadScene(Rota7Menu.ScenePath);yield return null;yield return null;
            var m=FindFirstObjectByType<Rota7Gorev>();m.enabled=false;m.ucus.enabled=false;m.kaza.enabled=false;m.ucak.govde.isKinematic=true;
            foreach(var gun in m.toplar){gun.GetComponent<Rota7GeceGorusu>().enabled=false;gun.enabled=false;}
            Check(m.kopru.gerekenIsabet==1&&!m.kopru.Yikildi&&m.kopru.Isabet==0,"Fresh scene resets one-hit bridge, case "+test);
            Vector3 start,velocity;string label;
            if(test<6){int span=test/2;float side=test%2==0?-1:1;start=m.kopru.parcalar[span].position+new Vector3(side*95,40,side*27);velocity=Vector3.down*35;label="deck span "+span+" edge "+side;}
            else if(test<12){var piers=m.kopru.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("Pier_")).OrderBy(t=>t.name).ToArray();Check(piers.Length==6,"Exactly six connected piers");start=piers[test-6].position+Vector3.back*55;velocity=Vector3.forward*40;label=piers[test-6].name;}
            else{start=m.kopru.parcalar[1].position+new Vector3(0,40,-150);velocity=Vector3.down*35;label="river miss";}
            Physics.SyncTransforms();var bomb=Instantiate(m.yuk.prefab,start,Quaternion.identity);bomb.Baslat(m.ucak.fizikKoku,velocity);bool impact=false;string hitName="";
            bomb.Carpisti+=h=>{impact=true;hitName=h.collider.name;};
            float limit=Time.time+4;while(!impact&&Time.time<limit)yield return null;
            Check(impact,"Actual swept impact: "+label+" -> "+hitName);
            yield return new WaitForSeconds(1.4f);
            if(test<12){Check(m.kopru.Yikildi&&m.kopru.Isabet==1,"One bomb collapses whole bridge: "+label);Check(m.kopru.parcalar.All(p=>!p.GetComponent<Renderer>().enabled)&&FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Count(b=>b.name=="BridgeCollapse")==9,"All three spans collapse once");Check(FindFirstObjectByType<Rota7HUD>().kokpit.missionText.text.Contains("1/1"),"HUD displays1/1");}
            else Check(!m.kopru.Yikildi&&m.kopru.Isabet==0,"Miss away from bridge does not count");
        }
    }
}
#endif
