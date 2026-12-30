using System.Collections.Generic;
using UnityEngine;
public sealed class Rota7Kopru:MonoBehaviour {
 public Rota7Gorev gorev;public Transform[] parcalar;public int gerekenIsabet=1;public int Isabet{get;private set;}public bool Yikildi=>Isabet>=gerekenIsabet;
 readonly HashSet<int> bombalar=new HashSet<int>();
 public void Vur(Bomba bomba){if(bomba==null||Yikildi||gorev.Bitti||!bombalar.Add(bomba.GetInstanceID()))return;Isabet++;if(!Yikildi)return;
 foreach(var t in GetComponentsInChildren<Transform>())if(t.name.StartsWith("Pier_"))t.gameObject.SetActive(false);
 StartCoroutine(Cok());}
 public Rota7SanatEfekt sanat;
 System.Collections.IEnumerator Cok(){
 for(int part=0;part<parcalar.Length;part++){var p=parcalar[part];var renderer=p.GetComponent<Renderer>();var material=renderer.sharedMaterial;var mesh=p.GetComponent<MeshFilter>().sharedMesh;renderer.enabled=false;p.GetComponent<Collider>().enabled=false;
 if(sanat!=null)sanat.Emit(p.position,false);
 for(int i=0;i<3;i++){var chunk=GameObject.CreatePrimitive(PrimitiveType.Cube);chunk.name="BridgeCollapse";UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(chunk,gameObject.scene);chunk.transform.position=p.position+Vector3.right*((i-1)*65);chunk.transform.rotation=p.rotation;chunk.transform.localScale=new Vector3(64,12,58);chunk.GetComponent<Renderer>().sharedMaterial=material;var rb=chunk.AddComponent<Rigidbody>();rb.mass=500;if(i==1&&sanat!=null)chunk.AddComponent<Rota7EnkazSicrama>().sanat=sanat;rb.AddTorque(new Vector3(i-1,.2f,i)*3500);Destroy(chunk,14);}yield return new WaitForSeconds(.45f);}
 }
}
