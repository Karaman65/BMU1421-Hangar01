using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Rota6GriKutuKurucu {
 public const string Path6="Assets/Generated/Rota6/Bolum3_GriKutu.unity";const string Folder="Assets/Generated/Rota6";
 [Serializable]public class Cell{public string name;public int x,z;public float yaw;}
 [Serializable]public class Map{public string version,customRule;public int gridWidth,gridHeight,bridgeRow,rootX;public float cell;public int[] riverColumns,bridgeColumns;public Cell[] hills,lights,aa,clouds,coveredRoute,openRoute;public Cell listener;}
 static Map map;static GameObject root;static int terrainLayer;
 public static Vector3 CellPoint(Cell c)=>new Vector3((c.x+.5f-6)*200,0,(c.z+.5f-4.5f)*200);
 [MenuItem("Hangar 01/Rota6/Kagit Haritasindan Gri Kutu Kur")]
 public static void Apply(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit Play first");
 var active=SceneManager.GetActiveScene();if(active.isDirty)throw new Exception("Save current scene changes first");
 if(!File.Exists(Path6)){if(!AssetDatabase.CopyAsset(HangarAnaMenu.Level2,Path6))throw new Exception("Rota5 copy failed");}
 var scene=SceneManager.GetSceneByPath(Path6);if(scene.isLoaded&&scene.isDirty)throw new Exception("Save greybox changes first");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(Path6);
 map=JsonUtility.FromJson<Map>(AssetDatabase.LoadAssetAtPath<TextAsset>(Folder+"/Harita_v01.json").text.TrimStart('\uFEFF'));
 var mission=All<Rota5GorevYoneticisi>(scene).Single();var plane=mission.ucak.fizikKoku;var camera=All<Rota5GorevHUD>(scene).Single().kamera;
 float clearance=plane.position.y-plane.GetComponentsInChildren<Collider>(true).Where(c=>c.enabled&&!c.isTrigger&&c.gameObject.activeInHierarchy).Min(c=>c.bounds.min.y);
 foreach(var obj in scene.GetRootGameObjects())if(obj.name!="GriKutu")obj.SetActive(obj==plane.root.gameObject||obj==camera.transform.root.gameObject||obj.GetComponent<Light>()!=null);
 foreach(var b in plane.GetComponentsInChildren<MonoBehaviour>(true))b.enabled=b==mission.ucus||b is PervaneDondur;
 foreach(var b in camera.GetComponents<MonoBehaviour>())b.enabled=b is UcakTakipKamerasi;
 camera.transform.SetParent(null,true);camera.farClipPlane=4500;camera.fieldOfView=65;
 root=scene.GetRootGameObjects().SingleOrDefault(g=>g.name=="GriKutu");if(root==null){root=new GameObject("GriKutu");Undo.RegisterCreatedObjectUndo(root,"H6 root");}Undo.RecordObject(root.transform,"Greybox location");root.transform.position=new Vector3(3000,0,0);
 terrainLayer=LayerMask.NameToLayer("Arazi");if(terrainLayer<0){var asset=AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];var so=new SerializedObject(asset);var layers=so.FindProperty("layers");for(int i=8;i<32;i++)if(string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue)){layers.GetArrayElementAtIndex(i).stringValue="Arazi";terrainLayer=i;so.ApplyModifiedProperties();EditorUtility.SetDirty(asset);break;}if(terrainLayer<0)throw new Exception("No free layer");}
 var ground=Primitive("Zemin",PrimitiveType.Plane,Vector3.zero,new Vector3(240,1,180),Color.gray,true);
 foreach(int x in map.riverColumns)for(int z=0;z<9;z++)Primitive($"Nehir_{x}_{z}",PrimitiveType.Cube,CellPoint(new Cell{x=x,z=z})+Vector3.up, new Vector3(200,2,200),new Color(.2f,.48f,.7f),false,false);
 foreach(int x in map.bridgeColumns)Primitive("Kopru_"+x,PrimitiveType.Cube,CellPoint(new Cell{x=x,z=map.bridgeRow})+Vector3.up*25,new Vector3(200,20,60),Color.yellow,true);
 foreach(var c in map.hills)Primitive(c.name,PrimitiveType.Cube,CellPoint(c)+Vector3.up*60,new Vector3(200,120,200),new Color(.4f,.4f,.4f),true);
 var runway=Primitive("Pist",PrimitiveType.Cube,CellPoint(new Cell{x=2,z=1})+Vector3.up,new Vector3(600,2,60),new Color(.15f,.35f,.85f),true);
 foreach(var c in map.lights){var go=Primitive(c.name,PrimitiveType.Cylinder,CellPoint(c)+Vector3.up*6,new Vector3(12,6,12),Color.white,false);go.transform.localRotation=Quaternion.Euler(0,c.yaw,0);var direction=Quaternion.Euler(0,c.yaw,0)*Vector3.forward;var beam=Primitive(c.name+"_Isin",PrimitiveType.Cube,CellPoint(c)+Vector3.up*8+direction*600,new Vector3(8,8,1200),new Color(1,1,1,.16f),false,false);beam.transform.localRotation=Quaternion.Euler(0,c.yaw,0);}
 foreach(var c in map.aa){Primitive(c.name,PrimitiveType.Cylinder,CellPoint(c)+Vector3.up*5,new Vector3(12,5,12),Color.red,false);Primitive(c.name+"_Menzil",PrimitiveType.Cylinder,CellPoint(c)+Vector3.up*.2f,new Vector3(1600,.1f,1600),new Color(1,0,0,.08f),false,false);}
 Primitive(map.listener.name,PrimitiveType.Cylinder,CellPoint(map.listener)+Vector3.up*5,new Vector3(12,5,12),new Color(.6f,.2f,.8f),false);Ring("Ses_Menzili",CellPoint(map.listener),1000,new Color(.6f,.2f,.8f));
 foreach(var c in map.clouds)Primitive($"Bulut_{c.x}_{c.z}",PrimitiveType.Cube,CellPoint(c)+Vector3.up*350,new Vector3(200,12,200),new Color(1,1,1,.12f),false,false);
 Route("Rota_Ortu",map.coveredRoute,Color.blue);Route("Rota_Acik",map.openRoute,Color.cyan);
 var zone=Primitive("Ikmal_Bolge",PrimitiveType.Cube,runway.transform.localPosition+new Vector3(-200,.3f,0),new Vector3(70,.2f,70),new Color(.1f,.9f,.25f,.35f),false,false);
 Vector3 spawn=root.transform.TransformPoint(CellPoint(new Cell{x=1,z=1}));var collider=runway.GetComponent<Collider>();Physics.SyncTransforms();if(!collider.Raycast(new Ray(spawn+Vector3.up*500,Vector3.down),out var hit,1000))throw new Exception("Runway spawn ground not found");plane.SetPositionAndRotation(hit.point+Vector3.up*(clearance+.03f),Quaternion.Euler(0,90,0));
 var serialized=new SerializedObject(mission.ucus);serialized.FindProperty("zeminMaskesi").intValue=~(1<<2);serialized.ApplyModifiedProperties();
 camera.transform.position=plane.position-plane.forward*13+Vector3.up*4.5f;camera.transform.LookAt(plane.position+Vector3.up);
 var measure=root.GetComponent<Rota6GriKutuOlcum>();if(measure==null)measure=Undo.AddComponent<Rota6GriKutuOlcum>(root);measure.ucak=mission.ucus;measure.pist=runway.transform;measure.kopru=root.transform.Find("Kopru_6");EditorUtility.SetDirty(measure);
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.00015f;RenderSettings.ambientLight=new Color(.6f,.63f,.65f);EditorSnapSettings.move=Vector3.one*50;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
 static GameObject Primitive(string name,PrimitiveType type,Vector3 p,Vector3 scale,Color color,bool terrain,bool solid=true){var t=root.transform.Find(name);var go=t!=null?t.gameObject:GameObject.CreatePrimitive(type);if(t==null){go.name=name;go.transform.SetParent(root.transform,false);Undo.RegisterCreatedObjectUndo(go,"Greybox primitive");}Undo.RecordObject(go.transform,"Greybox metric");go.transform.localPosition=p;go.transform.localScale=scale;go.layer=terrain?terrainLayer:0;var c=go.GetComponent<Collider>();if(c!=null)c.enabled=solid;
 string id=ColorUtility.ToHtmlStringRGBA(color);string path=Folder+"/Mat_"+id+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.color=color;if(color.a<1){mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",10);mat.SetFloat("_ZWrite",0);mat.renderQueue=3000;mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");}AssetDatabase.CreateAsset(mat,path);}go.GetComponent<Renderer>().sharedMaterial=mat;return go;}
 static void Ring(string name,Vector3 p,float radius,Color color){var t=root.transform.Find(name);var go=t!=null?t.gameObject:new GameObject(name);if(t==null)go.transform.SetParent(root.transform,false);go.transform.localPosition=p+Vector3.up*.3f;var l=go.GetComponent<LineRenderer>();if(l==null)l=go.AddComponent<LineRenderer>();l.useWorldSpace=false;l.loop=true;l.positionCount=96;l.startWidth=l.endWidth=3;l.sharedMaterial=root.transform.Find("Ses_Dinleyici").GetComponent<Renderer>().sharedMaterial;for(int i=0;i<96;i++)l.SetPosition(i,new Vector3(Mathf.Cos(i*Mathf.PI*2/96)*radius,0,Mathf.Sin(i*Mathf.PI*2/96)*radius));}
 static void Route(string name,Cell[] cells,Color color){var t=root.transform.Find(name);var go=t!=null?t.gameObject:new GameObject(name);if(t==null)go.transform.SetParent(root.transform,false);var l=go.GetComponent<LineRenderer>();if(l==null)l=go.AddComponent<LineRenderer>();l.useWorldSpace=false;l.positionCount=cells.Length;l.startWidth=l.endWidth=2;string path=Folder+"/Mat_"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.color=color;AssetDatabase.CreateAsset(mat,path);}l.sharedMaterial=mat;for(int i=0;i<cells.Length;i++)l.SetPosition(i,CellPoint(cells[i])+Vector3.up*.4f);}
 static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 public static void FinalizeScene(){try{Apply();EditorApplication.Exit(0);}catch(Exception e){File.WriteAllText("H6Checks/final-error.txt",e.ToString());EditorApplication.Exit(1);}}
 public static void Batch(){Directory.CreateDirectory("H6Checks");EditorSceneManager.OpenScene(HangarAnaMenu.Level2);Apply();Apply();File.Delete("H6Checks/done.txt");SessionState.SetBool("R6Check",true);EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Init(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("R6Check",false)){SessionState.SetBool("R6Check",false);new GameObject("H6 validation").AddComponent<Rota6Dogrulama>();EditorApplication.update+=Watch;}};}
 static void Watch(){if(!File.Exists("H6Checks/done.txt"))return;EditorApplication.update-=Watch;EditorApplication.Exit(File.ReadAllText("H6Checks/done.txt").Contains("failures=0")?0:1);}
}
