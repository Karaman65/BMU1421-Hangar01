using UnityEngine;
// Rota5-only machine-gun damage receiver. Never awards mission points.
[DisallowMultipleComponent]
public sealed class Rota5TopHasari:MonoBehaviour {
 public int enCokCan=120;public TopcuAtes top;public Rota5GorevYoneticisi gorev;
 public Rota5IsabetEfektleri efekt;
 public int Can{get;private set;}public bool Imha=>Can<=0;
 void Awake(){Can=enCokCan;}
 public int Vur(int damage){if(Imha||damage<=0||(gorev!=null&&gorev.Bitti))return 0;int onceki=Can;Can=Mathf.Max(0,Can-damage);if(!Imha)return onceki-Can;
 if(top!=null){top.enabled=false;if(top.radar!=null)top.radar.enabled=false;if(top.ses!=null)top.ses.enabled=false;}
 if(efekt!=null)efekt.Imha(this);
 // Keep physical wreck colliders. Tint through per-renderer overrides, not shared materials.
 foreach(var r in GetComponentsInChildren<Renderer>()){var b=new MaterialPropertyBlock();r.GetPropertyBlock(b);b.SetColor("_BaseColor",new Color(.12f,.11f,.1f));r.SetPropertyBlock(b);}
 return onceki-Can;
 }
}
