using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Bomba))]public sealed class Rota7BombaHasari:MonoBehaviour {
 Bomba bomba;bool done;public float yaricap=12;Rota7Gorev gorev;float releaseHeight;
 void OnEnable(){bomba=GetComponent<Bomba>();bomba.Carpisti+=Impact;}
 void Start(){gorev=FindFirstObjectByType<Rota7Gorev>();if(gorev!=null)gorev.ucak.Agl(out releaseHeight);}
 void OnDisable(){if(bomba!=null)bomba.Carpisti-=Impact;}
 void Impact(RaycastHit hit){if(done)return;done=true;if(gorev==null)gorev=FindFirstObjectByType<Rota7Gorev>();if(gorev==null||gorev.Bitti)return;var bridges=new HashSet<Rota7Kopru>();var direct=hit.collider.GetComponentInParent<Rota7Kopru>();if(direct!=null&&bridges.Add(direct))direct.Vur(bomba);foreach(var c in Physics.OverlapSphere(hit.point,yaricap,~0,QueryTriggerInteraction.Ignore)){var bridge=c.GetComponentInParent<Rota7Kopru>();if(bridge!=null&&bridges.Add(bridge))bridge.Vur(bomba);}if(releaseHeight>0&&releaseHeight<120&&Vector3.Distance(gorev.ucus.transform.position,hit.point)<35)gorev.ucak.saglik.Vur(1);}
}
