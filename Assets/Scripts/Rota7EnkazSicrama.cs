using UnityEngine;
public sealed class Rota7EnkazSicrama:MonoBehaviour {
 public Rota7SanatEfekt sanat;bool used;
 void OnCollisionEnter(Collision c){if(used||c.collider.name!="NightRiver"||sanat==null)return;used=true;sanat.Emit(c.GetContact(0).point,true);}
}
