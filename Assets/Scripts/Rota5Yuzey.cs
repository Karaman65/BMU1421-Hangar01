using UnityEngine;
// Optional explicit surface classification; no physics/material/layer changes.
public sealed class Rota5Yuzey:MonoBehaviour {
 public enum Tur {Toprak,Kaya,Metal,Su}
 public Tur yuzey;
 public static Tur Bul(Collider c){var explicitType=c.GetComponentInParent<Rota5Yuzey>();if(explicitType!=null)return explicitType.yuzey;
 if(c.GetComponentInParent<Rota5TopHasari>()!=null||c.GetComponentInParent<Rota5MuhimmatDeposu>()!=null)return Tur.Metal;
 return c is TerrainCollider?Tur.Toprak:Tur.Kaya;}
}
