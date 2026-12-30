#if UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
[DefaultExecutionOrder(9000)]public sealed class Rota6Dogrulama:MonoBehaviour {
 const string D="H6Checks/";int failures;bool drive;Rota6GriKutuOlcum measure;Rigidbody body;float nextLog;
 void Check(bool ok,string s){File.AppendAllText(D+"play.txt",(ok?"PASS: ":"FAIL: ")+s+"\n");if(!ok)failures++;}
 IEnumerator Start(){Directory.CreateDirectory(D);File.WriteAllText(D+"play.txt","Automated Unity Play Mode greybox geometry/physics and input-driven flight. Not peer or manual test.\n");var it=Run();while(true){bool n;object v=null;try{n=it.MoveNext();if(n)v=it.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!n)break;yield return v;}drive=false;Time.timeScale=1;File.WriteAllText(D+"done.txt","failures="+failures);}
 void Input(string key,object value)=>typeof(Rota4UcakKontrol).GetField(key,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(measure.ucak,value);
 void LateUpdate(){if(!drive)return;var f=measure.ucak;Vector3 target=measure.KopruyeUlasti?measure.pist.position:measure.kopru.position;Vector3 d=target-body.position;d.y=0;float heading=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;float yaw=Mathf.DeltaAngle(f.transform.eulerAngles.y,heading);
 float vs=Mathf.Clamp((200-body.position.y)*.15f,-7,7);float desiredPitch=Mathf.Clamp(4+Mathf.Atan2(vs+(vs-f.DikeyHiz)*.6f,Mathf.Max(10,f.Hiz))*Mathf.Rad2Deg,-12,18);float pitch=Mathf.Clamp((Mathf.Asin(Mathf.Clamp(f.transform.forward.y,-1,1))*Mathf.Rad2Deg-desiredPitch)*.08f,-.8f,.8f);
 if(f.Yerde){pitch=f.Hiz>11?-.7f:0;yaw=Mathf.DeltaAngle(f.transform.eulerAngles.y,90);}
 Input("gazGirdisi",Mathf.Clamp((30-f.Hiz)*.2f,-1,1));Input("hizliGaz",f.Hiz<15);Input("pitchGirdisi",pitch);Input("turnInput",Mathf.Clamp(yaw*.035f-body.angularVelocity.y*.8f,-1,1));Input("manualRollInput",0f);Input("fren",false);
 }
 IEnumerator Run(){yield return null;measure=FindFirstObjectByType<Rota6GriKutuOlcum>();body=measure.ucak.GetComponent<Rigidbody>();var root=measure.transform;
 Check(root.name=="GriKutu"&&root.position==new Vector3(3000,0,0),"Greybox root (3000,0,0)");Check(root.Find("Zemin").localScale==new Vector3(240,1,180),"2400x1800m plane");Check(root.Cast<Transform>().Count(t=>t.name.StartsWith("Kopru_"))==3,"Three200m bridge spans");Check(root.Cast<Transform>().Count(t=>t.name.EndsWith("_Isin")&&t.localScale.z==1200)==3,"Three1200m static beams, no night AI");Check(measure.ucak.enabled&&FindObjectsByType<Rota5GorevYoneticisi>(FindObjectsSortMode.None).Length==0,"Flight active; copied Rota5 mission/environment inactive");
 int mask=1<<LayerMask.NameToLayer("Arazi");var hill=root.Find("Tepe_A");Physics.SyncTransforms();bool low=Physics.Raycast(hill.position+new Vector3(-300,-30,0),Vector3.right,600,mask,QueryTriggerInteraction.Ignore);bool high=Physics.Raycast(hill.position+new Vector3(-300,140,0),Vector3.right,600,mask,QueryTriggerInteraction.Ignore);Check(low&&!high,"120m cube blocks30m ray but clears200m ray");
 foreach(var t in root.GetComponentsInChildren<Transform>())Check(UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"No missing script: "+t.name);
 Screenshot("top.png",true);drive=true;float started=Time.time,takeoff=-1,max=0;Time.timeScale=4;File.WriteAllText(D+"flight.csv","t,x,y,z,speed,bridge,returned\n");
 while(!measure.Tamamlandi&&Time.time-started<230){max=Mathf.Max(max,measure.ucak.Hiz);if(takeoff<0&&!measure.ucak.Yerde&&body.position.y>6)takeoff=Time.time-started;if(Time.time>=nextLog){nextLog=Time.time+1;File.AppendAllText(D+"flight.csv",string.Join(",",new[]{(Time.time-started).ToString("F3",CultureInfo.InvariantCulture),body.position.x.ToString("F2",CultureInfo.InvariantCulture),body.position.y.ToString("F2",CultureInfo.InvariantCulture),body.position.z.ToString("F2",CultureInfo.InvariantCulture),measure.ucak.Hiz.ToString("F3",CultureInfo.InvariantCulture),measure.KopruyeUlasti.ToString(),measure.Tamamlandi.ToString()})+"\n");}yield return null;}
 drive=false;Time.timeScale=1;File.WriteAllText(D+"flight-result.json",UnityEngine.JsonUtility.ToJson(new Result{completed=measure.Tamamlandi,bridge=measure.KopruyeUlasti,elapsed=measure.Sure,takeoff=takeoff,distance=measure.Yol,maxSpeed=max},true));Check(takeoff>0,"Actual input-driven takeoff");Check(measure.Tamamlandi,"Actual input-driven bridge visit and runway return, no teleport");Screenshot("flight.png",false);
 }
 [Serializable]class Result{public bool completed,bridge;public float elapsed,takeoff,distance,maxSpeed;}
 void Screenshot(string name,bool top){var go=new GameObject("H6Preview");var c=go.AddComponent<Camera>();c.enabled=false;c.farClipPlane=5000;var m=Camera.main;if(top){c.orthographic=true;c.orthographicSize=1050;c.transform.SetPositionAndRotation(new Vector3(3000,2500,0),Quaternion.Euler(90,0,0));}else{c.CopyFrom(m);c.enabled=false;c.transform.SetPositionAndRotation(m.transform.position,m.transform.rotation);}var rt=new RenderTexture(1600,1200,24);c.targetTexture=rt;var old=RenderTexture.active;c.Render();RenderTexture.active=rt;var tex=new Texture2D(1600,1200,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1600,1200),0,0);tex.Apply();File.WriteAllBytes(D+name,tex.EncodeToPNG());RenderTexture.active=old;Destroy(tex);rt.Release();Destroy(rt);Destroy(go);}
}
#endif
