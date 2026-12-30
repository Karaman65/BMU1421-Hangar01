using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Rota5HasarYuzeyKurucu {
 [MenuItem("Hangar 01/Rota5/Imha ve Yuzey Efektlerini Kur")]
 public static void Apply(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit Play first");var scene=SceneManager.GetSceneByPath(HangarAnaMenu.Level2);if(scene.isLoaded&&scene.isDirty)throw new Exception("Save existing Rota5 edits first");if(!scene.isLoaded)scene=EditorSceneManager.OpenScene(HangarAnaMenu.Level2);
 var mission=UnityEngine.Object.FindFirstObjectByType<Rota5GorevYoneticisi>();var fx=mission.GetComponent<Rota5IsabetEfektleri>();if(fx==null)fx=Undo.AddComponent<Rota5IsabetEfektleri>(mission.gameObject);Undo.RecordObject(fx,"Impact pool");fx.parlak=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Rota5/VFX/FireAdditive.mat");fx.toz=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Rota5/VFX/SmokeAlpha.mat");fx.patlama=mission.yuk.prefab.GetComponent<Rota5PatlamaGorseli>();
 const string path="Assets/Generated/Rota5/Guns/ImpactMark.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(.12f,.105f,.085f));AssetDatabase.CreateAsset(mat,path);}fx.izMat=mat;
 foreach(var depot in mission.depolar){Undo.RecordObject(depot,"Depot damage mode");depot.sadeceBomba=false;depot.mermiHasarCarpani=2f/3;depot.efekt=fx;EditorUtility.SetDirty(depot);}
 foreach(var aa in mission.toplar){var hp=aa.GetComponent<Rota5TopHasari>();Undo.RecordObject(hp,"AA explosion");hp.efekt=fx;EditorUtility.SetDirty(hp);}
 var runway=mission.pist.GetComponent<Rota5Yuzey>();if(runway==null)runway=Undo.AddComponent<Rota5Yuzey>(mission.pist.gameObject);runway.yuzey=Rota5Yuzey.Tur.Kaya;EditorUtility.SetDirty(runway);EditorUtility.SetDirty(fx);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
 public static void Batch(){Directory.CreateDirectory("DamageChecks");Apply();Apply();File.Delete("DamageChecks/done.txt");SessionState.SetBool("R5Damage",true);EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Init(){EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("R5Damage",false)){SessionState.SetBool("R5Damage",false);new GameObject("Damage checks").AddComponent<Rota5HasarYuzeyKontrolu>();EditorApplication.update+=Watch;}};}
 static void Watch(){if(!File.Exists("DamageChecks/done.txt"))return;EditorApplication.update-=Watch;EditorApplication.Exit(File.ReadAllText("DamageChecks/done.txt").Contains("failures=0")?0:1);}
}
