using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public static class Rota5KanatSilahKurucu {
 const string Folder="Assets/Generated/Rota5/Guns";const string ScenePath=HangarAnaMenu.Level2;
 [MenuItem("Hangar 01/Rota5/Kanat Makineli Tufeklerini Kur")]
 public static void Apply(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit Play first");
 var scene=SceneManager.GetSceneByPath(ScenePath);if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);if(scene.isDirty)throw new Exception("Save existing scene edits first");
 var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
 try {
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Generated/Rota5","Guns");
 var mission=All<Rota5GorevYoneticisi>(scene).Single();var plane=mission.ucak.fizikKoku;
 var gun=Add<Rota5KanatSilahlari>(plane.gameObject);Undo.RecordObject(gun,"Wing gun references");gun.ucak=mission.ucak;gun.gorev=mission;
 var mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Tracer.mat");if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(1,.7f,.18f));AssetDatabase.CreateAsset(mat,Folder+"/Tracer.mat");}
 var fx=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Rota5/VFX/FireAdditive.mat");
 var prefab=AssetDatabase.LoadAssetAtPath<Rota5OyuncuMermisi>(Folder+"/PlayerBullet.prefab");
 if(prefab==null){var temp=new GameObject("Rota5PlayerTracer");var b=temp.AddComponent<Rota5OyuncuMermisi>();b.efekt=fx;
 var line=temp.AddComponent<LineRenderer>();line.sharedMaterial=mat;line.positionCount=2;line.startWidth=.055f;line.endWidth=.018f;line.useWorldSpace=true;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;line.receiveShadows=false;line.SetPositions(new[]{Vector3.zero,Vector3.zero});
 prefab=PrefabUtility.SaveAsPrefabAsset(temp,Folder+"/PlayerBullet.prefab").GetComponent<Rota5OyuncuMermisi>();UnityEngine.Object.DestroyImmediate(temp);}
 gun.prefab=prefab;gun.namlular=new Transform[2];gun.parlamalar=new ParticleSystem[2];
 for(int i=0;i<2;i++){var muzzle=Node(i==0?"LeftGunMuzzle":"RightGunMuzzle",plane);muzzle.localPosition=new Vector3(i==0?-2.95f:2.95f,1.23f,1.44f);muzzle.localRotation=Quaternion.identity;gun.namlular[i]=muzzle;
 var ps=Add<ParticleSystem>(muzzle.gameObject);ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=ps.main;m.loop=false;m.playOnAwake=false;m.duration=.04f;m.startLifetime=.035f;m.startSpeed=3;m.startSize=.35f;m.maxParticles=3;m.startColor=new Color(2,1.3f,.4f);var e=ps.emission;e.rateOverTime=0;e.SetBursts(new[]{new ParticleSystem.Burst(0,3)});var sh=ps.shape;sh.shapeType=ParticleSystemShapeType.Cone;sh.angle=12;sh.radius=.025f;ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=fx;gun.parlamalar[i]=ps;}
 gun.ses=Add<AudioSource>(Node("WingGunAudio",plane).gameObject);gun.ses.playOnAwake=false;gun.ses.spatialBlend=.5f;gun.ses.volume=.55f;gun.ses.minDistance=10;gun.ses.maxDistance=200;gun.ses.dopplerLevel=0;
 foreach(var aa in mission.toplar){var hp=Add<Rota5TopHasari>(aa.gameObject);hp.top=aa;hp.gorev=mission;EditorUtility.SetDirty(hp);}
 var canvas=All<Rota5GorevHUD>(scene).Single().transform;
 Label("GunReticle",canvas,"+",new Vector2(0,0),new Vector2(42,42),30);
 Label("GunHint",canvas,"F - ATES",new Vector2(0,-45),new Vector2(170,25),17);
 EditorUtility.SetDirty(gun);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 if(All<Rota5KanatSilahlari>(scene).Length!=1||All<Rota5TopHasari>(scene).Length!=3)throw new Exception("Gun setup duplication");
 var menu=SceneManager.GetSceneByPath(HangarAnaMenu.MenuScene);if(!menu.isLoaded)menu=EditorSceneManager.OpenScene(HangarAnaMenu.MenuScene,OpenSceneMode.Additive);foreach(var t in All<Text>(menu))if(t.text.Contains("B   Bomba")&&!t.text.Contains("F   Makineli")){Undo.RecordObject(t,"Gun controls hint");t.text=t.text.Replace("B   Bomba","F   Makineli tufekler (basili tut)\nB   Bomba");EditorUtility.SetDirty(t);}EditorSceneManager.MarkSceneDirty(menu);EditorSceneManager.SaveScene(menu);
 }finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}}
 static void Label(string n,Transform parent,string value,Vector2 p,Vector2 size,int font){var t=parent.Find(n);GameObject go=t!=null?t.gameObject:new GameObject(n,typeof(RectTransform));if(t==null){go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Gun HUD");}var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=p;r.sizeDelta=size;var text=Add<Text>(go);text.text=value;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=font;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.95f,.86f,.6f,.8f);text.raycastTarget=false;}
 static Transform Node(string n,Transform parent){var t=parent.Find(n);if(t!=null)return t;var go=new GameObject(n);go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Wing gun node");return go.transform;}
 static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
 static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
 public static void Batch(){try{Directory.CreateDirectory("GunChecks");EditorSceneManager.OpenScene(ScenePath);Apply();Apply();EditorSceneManager.OpenScene(ScenePath);File.Delete("GunChecks/done.txt");SessionState.SetBool("R5GunTest",true);EditorApplication.EnterPlaymode();}catch(Exception e){File.WriteAllText("GunChecks/error.txt",e.ToString());EditorApplication.Exit(1);}}
 [InitializeOnLoadMethod]static void Init(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("R5GunTest",false)){SessionState.SetBool("R5GunTest",false);new GameObject("Gun verification").AddComponent<Rota5KanatSilahKontrolu>();EditorApplication.update+=Watch;}};}
 static void Watch(){if(!File.Exists("GunChecks/done.txt"))return;EditorApplication.update-=Watch;EditorApplication.Exit(File.ReadAllText("GunChecks/done.txt").Contains("failures=0")?0:1);}
}
