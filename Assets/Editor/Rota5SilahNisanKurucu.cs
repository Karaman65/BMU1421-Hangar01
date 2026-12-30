using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
public static class Rota5SilahNisanKurucu {
 [MenuItem("Hangar 01/Rota5/Silah Nisan ve Isabet Geri Bildirimini Kur")]
 public static void Apply(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit Play first");var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(HangarAnaMenu.Level2);if(scene.isLoaded&&scene.isDirty)throw new Exception("Save or revert current Rota5 edits first");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(HangarAnaMenu.Level2);var gun=UnityEngine.Object.FindFirstObjectByType<Rota5KanatSilahlari>();var hud=UnityEngine.Object.FindFirstObjectByType<Rota5GorevHUD>();
 gun.yakinsamaMesafesi=200;
 var path=AssetDatabase.GetAssetPath(gun.prefab);var root=PrefabUtility.LoadPrefabContents(path);try{var b=root.GetComponent<Rota5OyuncuMermisi>();b.izGenisligi=.14f;b.izUzunlugu=12;b.izOmru=.8f;b.duman=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Rota5/VFX/SmokeAlpha.mat");var l=root.GetComponent<LineRenderer>();l.startWidth=.14f;l.endWidth=.025f;l.numCapVertices=2;l.alignment=LineAlignment.View;l.sharedMaterial.SetColor("_BaseColor",new Color(3,1.7f,.12f));EditorUtility.SetDirty(l.sharedMaterial);PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
 var fb=hud.GetComponent<Rota5SilahGeriBildirim>();if(fb==null)fb=Undo.AddComponent<Rota5SilahGeriBildirim>(hud.gameObject);Undo.RecordObject(fb,"Gun feedback");fb.silah=gun;fb.kamera=hud.kamera;fb.nisan=(RectTransform)hud.transform.Find("GunReticle");fb.isabet=Label(hud.transform,"GunHitMarker","×",38,new Color(1,.8f,.2f));fb.can=Label(hud.transform,"GunEnemyHealth","",19,new Color(1,.88f,.62f));
 EditorUtility.SetDirty(gun);EditorUtility.SetDirty(fb);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
 if(scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Rota5SilahGeriBildirim>(true)).Count()!=1)throw new Exception("Duplicate feedback");}
 static Text Label(Transform parent,string name,string value,int font,Color color){var child=parent.Find(name);var go=child!=null?child.gameObject:new GameObject(name,typeof(RectTransform));if(child==null){go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Gun feedback label");}var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.sizeDelta=new Vector2(330,46);var t=go.GetComponent<Text>();if(t==null)t=Undo.AddComponent<Text>(go);t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=font;t.alignment=TextAnchor.MiddleCenter;t.text=value;t.color=color;t.raycastTarget=false;go.SetActive(false);return t;}
 public static void Batch(){Directory.CreateDirectory("GunAimChecks");Apply();Apply();File.Delete("GunAimChecks/done.txt");SessionState.SetBool("GunAim",true);EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Init(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("GunAim",false)){SessionState.SetBool("GunAim",false);new GameObject("Aim check").AddComponent<Rota5SilahNisanKontrolu>();EditorApplication.update+=Watch;}};}
 static void Watch(){if(!File.Exists("GunAimChecks/done.txt"))return;EditorApplication.update-=Watch;EditorApplication.Exit(File.ReadAllText("GunAimChecks/done.txt").Contains("failures=0")?0:1);}
}
