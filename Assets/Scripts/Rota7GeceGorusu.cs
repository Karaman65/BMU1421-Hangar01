using UnityEngine;
// Night firing permission only. Existing Rota5Radar and TopcuAtes own LOS/projectile logic.
[DefaultExecutionOrder(50)]public sealed class Rota7GeceGorusu:MonoBehaviour {
 public Rota7Gorev gorev;public TopcuAtes top;
 void LateUpdate(){if(top!=null)top.enabled=gorev!=null&&!gorev.Bitti&&(!gorev.Gece||gorev.Isikta);}
 void OnDisable(){if(top!=null)top.enabled=false;}
}
