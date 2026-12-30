#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Globalization;
using UnityEngine;
[DefaultExecutionOrder(9000)]public sealed class Rota7TamUcus:MonoBehaviour {
 const string D="H7ArtChecks/";Rota7Gorev m;Rigidbody rb;int phase;bool drive,flare;float lastDrop=-100,start,next;int bombs;
 void Input(string n,object value)=>typeof(Rota4UcakKontrol).GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m.ucus,value);
 IEnumerator Start(){m=FindFirstObjectByType<Rota7Gorev>();rb=m.ucak.govde;start=Time.time;Time.timeScale=4;drive=true;File.WriteAllText(D+"natural-flight.csv","t,x,y,z,speed,health,bridge,bombs,phase\n");while(!m.Bitti&&Time.time-start<280){if(Time.time>=next){next=Time.time+1;File.AppendAllText(D+"natural-flight.csv",string.Join(",",new[]{(Time.time-start).ToString("F3",CultureInfo.InvariantCulture),rb.position.x.ToString("F2",CultureInfo.InvariantCulture),rb.position.y.ToString("F2",CultureInfo.InvariantCulture),rb.position.z.ToString("F2",CultureInfo.InvariantCulture),m.ucus.Hiz.ToString("F2",CultureInfo.InvariantCulture),m.ucak.saglik.Can.ToString(),m.kopru.Isabet.ToString(),m.yuk.Kalan.ToString(),phase.ToString()})+"\n");}yield return null;}drive=false;Time.timeScale=1;var result=new Result{won=m.Kazandi,finished=m.Bitti,reason=m.Neden,elapsed=m.Sure,health=m.ucak.saglik.Can,bridgeHits=m.kopru.Isabet,bombs=bombs,phase=phase};File.WriteAllText(D+"natural-flight.json",JsonUtility.ToJson(result,true));File.WriteAllText(D+"flight-done.txt","executed");}
 void LateUpdate(){if(!drive||m.Bitti)return;var f=m.ucus;var bridge=m.kopru.transform.position;Vector3 target;bool final=phase>=4;
 if(phase==0)target=new Vector3(bridge.x+600,165,bridge.z);else if(phase==1)target=new Vector3(rb.position.x-220,165,bridge.z);else if(phase==2)target=new Vector3(2000,180,-350);else if(phase==3)target=new Vector3(1550,70,-600);else target=new Vector3(rb.position.x+200,3,-600);
 var diff=target-rb.position;float distance=new Vector2(diff.x,diff.z).magnitude;if(phase==0&&distance<100)phase=1;else if(phase==2&&distance<90)phase=3;else if(phase==3&&distance<90)phase=4;
 float bearing=Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg;float yaw=Mathf.DeltaAngle(f.transform.eulerAngles.y,bearing);float desiredSpeed=final?(flare?14:20):30;float vs=Mathf.Clamp(diff.y*.16f,-5,6);
 if(final){float error=Mathf.Max(2.52f,(2100-rb.position.x)*.055f+2.52f)-rb.position.y;if(rb.position.y<7)flare=true;vs=flare?-.8f:Mathf.Clamp(-.055f*Mathf.Max(0,Vector3.Dot(rb.linearVelocity,Vector3.right))+error*.22f,-5,0);}
 float trim=Mathf.Lerp(.65f,.15f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,26,f.Hiz)));float required=rb.mass*Physics.gravity.magnitude/(48*Mathf.Max(100,f.Hiz*f.Hiz));float trimAngle=Mathf.Clamp((required-trim)/.055f,-4,12);float desiredPitch=Mathf.Clamp(trimAngle+Mathf.Atan2(vs+(vs-f.DikeyHiz)*.6f,Mathf.Max(10,f.Hiz))*Mathf.Rad2Deg,-14,18);// Level-bombing route verifies real physics/landing; manual dive handling remains separate.
 if(final&&f.Yerde)desiredPitch=1;float pitch=Mathf.Clamp((Mathf.Asin(Mathf.Clamp(f.transform.forward.y,-1,1))*Mathf.Rad2Deg-desiredPitch)*.08f,-.85f,.85f);if(f.Yerde&&!final){pitch=f.Hiz>11?-.7f:0;yaw=Mathf.DeltaAngle(f.transform.eulerAngles.y,90);}
 Input("gazGirdisi",final&&f.Yerde?-1f:Mathf.Clamp((desiredSpeed-f.Hiz)*.2f,-1,1));Input("hizliGaz",f.Hiz<15&&!final);Input("pitchGirdisi",pitch);Input("turnInput",Mathf.Clamp(yaw*.035f-rb.angularVelocity.y*.8f,-1,1));Input("manualRollInput",0f);Input("fren",final&&f.Yerde);
 if(phase==1&&Time.time-lastDrop>.3f&&m.yuk.Kalan>0){var port=m.yuk.birakmaNoktasi;if(Bomba.TahminEt(port.position,m.ucak.BirakmaHizi(port.position),m.ucak.fizikKoku,m.yuk.prefab.carpismaMaskesi,.02f,1250,out var hit,out _)&&hit.collider.GetComponentInParent<Rota7Kopru>()==m.kopru&&m.ucak.Agl(out float agl)&&agl>=120){if(m.yuk.Birak(out _)){lastDrop=Time.time;bombs++;}}}if(phase==1&&m.yuk.Kalan==0)phase=2;
 }
 [Serializable]class Result{public bool won,finished;public string reason;public float elapsed;public int health,bridgeHits,bombs,phase;}
 void OnDestroy(){Time.timeScale=1;}
}
#endif
