using UnityEngine;
[RequireComponent(typeof(Bomba))]public sealed class Rota7SuSicrama:MonoBehaviour {
 Bomba bomba;void OnEnable(){bomba=GetComponent<Bomba>();bomba.Carpisti+=Hit;}void OnDisable(){if(bomba!=null)bomba.Carpisti-=Hit;}
 void Hit(RaycastHit h){if(h.collider.name=="NightRiver"){var fx=FindFirstObjectByType<Rota7SanatEfekt>();if(fx!=null)fx.Emit(h.point,true);}}
}
