using UnityEngine;
public sealed class Rota7Gok:MonoBehaviour {
 public Rota7Gorev gorev;public Renderer[] cisimler;MaterialPropertyBlock block;
 void Awake(){block=new MaterialPropertyBlock();}
 void LateUpdate(){float v=1-gorev.SafakT;foreach(var r in cisimler){r.enabled=v>.01f;block.SetColor("_BaseColor",new Color(2*v,2.1f*v,2.4f*v,1));r.SetPropertyBlock(block);}}
}
