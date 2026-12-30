using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota5BombaKurucu
{
    const string ScenePath="Assets/Generated/Rota5/Rota5.unity";
    const string Folder="Assets/Generated/Rota5/Weapons";
    const string Art="Assets/Generated/Rota4/Experience/Art/";
    const string Reports="Rota5Checks/Phase4/";
    [MenuItem("Hangar 01/Rota5/Bomba ve Dalis Gostergesini Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Reports);
        if(!File.Exists(Reports+"Rota5.before.unity"))File.Copy(ScenePath,Reports+"Rota5.before.unity");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
        try
        {
            var mission=All<SortieMission>(scene).Single();var plane=mission.aircraft.gameObject;
            var binding=Add<Rota5UcakReferansi>(plane);
            binding.fizikKoku=plane.transform;binding.gorselKok=plane.transform;
            binding.govde=plane.GetComponent<Rigidbody>();binding.kontrol=mission.aircraft;
            binding.saglik=plane.GetComponent<Saglik>();binding.zeminMaskesi=1;
            // Rota5 instance only. Existing scene defaults and all force formulae stay unchanged.
            var flight=new SerializedObject(mission.aircraft);
            flight.FindProperty("maxNoseDownAngle").floatValue=80;flight.ApplyModifiedProperties();
            var port=Node("BombaBirakmaNoktasi",plane.transform,false);
            port.layer=2;port.transform.localPosition=new Vector3(0,.35f,0);
            port.transform.localRotation=Quaternion.identity;
            var load=Add<BombaYuku>(plane);load.ucak=binding;load.gorev=mission;
            load.birakmaNoktasi=port.transform;load.prefab=Prefab();
            var terrain=All<Terrain>(scene).First(t=>t.isActiveAndEnabled);
            var target=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="BombaTestHedefi");
            if(target==null)
            {
                target=GameObject.CreatePrimitive(PrimitiveType.Cube);target.name="BombaTestHedefi";
                Undo.RegisterCreatedObjectUndo(target,"Bomb test target");
            }
            Vector3 forward=Vector3.ProjectOnPlane(mission.runway.forward,Vector3.up).normalized;
            Vector3 p=plane.transform.position+forward*650+Vector3.Cross(Vector3.up,forward)*220;
            p.y=terrain.SampleHeight(p)+terrain.transform.position.y+.25f;
            Undo.RecordObject(target.transform,"Bomb test target position");target.transform.position=p;
            target.transform.rotation=Quaternion.LookRotation(forward);target.transform.localScale=new Vector3(12,.5f,12);
            target.layer=0;Add<Rota5BombaTestHedefi>(target);
            target.GetComponent<Renderer>().sharedMaterial=Material("BombaTestHedefi",new Color(.9f,.35f,.12f));
            var canvas=All<Canvas>(scene).Single(c=>c.name=="Week4Cockpit");
            var hud=Add<DalisGostergesi>(canvas.gameObject);
            var panel=Node("Rota5DalisPanel",canvas.transform,true);
            Rect(panel,new Vector2(-480,10),new Vector2(320,130));
            hud.panel=Add<Image>(panel);hud.panel.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"Label.png");hud.panel.raycastTarget=false;
            hud.metin=Text("DalisMetni",panel.transform,Vector2.zero,new Vector2(300,115),17);
            hud.metin.color=new Color(.14f,.1f,.06f);
            var marker=Node("BombaCarpmaTahmini",canvas.transform,true);Rect(marker,Vector2.zero,new Vector2(44,44));
            hud.impact=Add<Image>(marker);hud.impact.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"Target.png");hud.impact.raycastTarget=false;
            hud.impactText=Text("TahminSuresi",marker.transform,new Vector2(0,-34),new Vector2(200,28),17);
            hud.ucak=binding;hud.yuk=load;hud.gorev=mission;hud.gorus=mission.view;
            foreach(var obj in new UnityEngine.Object[]{binding,load,hud,mission.aircraft})EditorUtility.SetDirty(obj);
            if(binding.govde==null||binding.saglik==null||load.prefab==null||hud.gorus==null||hud.panel.sprite==null||hud.impact.sprite==null)throw new Exception("Bomb references missing.");
            if(All<BombaYuku>(scene).Length!=1||All<DalisGostergesi>(scene).Length!=1||All<Rota5BombaTestHedefi>(scene).Length!=1||All<TopcuAtes>(scene).Length!=3||mission.objectives.Length!=3)throw new Exception("Duplicate/missing components or previous systems changed.");
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllText(Reports+"scene.txt","PASS: bomb prefab, 2x250lb load, clean aircraft binding, dive HUD, predicted impact marker, one test target; existing 3 objectives and 3 guns; no missing scripts. Rota5-only nose-down limit80deg. Target="+p);
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    static Bomba Prefab()
    {
        var asset=AssetDatabase.LoadAssetAtPath<Bomba>(Folder+"/Bomba.prefab");
        if(asset!=null)return asset;
        var root=new GameObject("Bomba");root.layer=2;root.AddComponent<Bomba>();
        var effect=root.AddComponent<Rota5BombaEtkisi>();effect.efektMalzemesi=Material("BombaEtkisi",new Color(1,.45f,.05f));
        var shell=GameObject.CreatePrimitive(PrimitiveType.Capsule);shell.name="Govde";shell.layer=2;
        shell.transform.SetParent(root.transform,false);shell.transform.localRotation=Quaternion.Euler(90,0,0);shell.transform.localScale=new Vector3(.18f,.55f,.18f);
        UnityEngine.Object.DestroyImmediate(shell.GetComponent<Collider>());shell.GetComponent<Renderer>().sharedMaterial=Material("Bomba",new Color(.21f,.25f,.17f));
        PrefabUtility.SaveAsPrefabAsset(root,Folder+"/Bomba.prefab");UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<Bomba>(Folder+"/Bomba.prefab");
    }
    static Material Material(string name,Color color)
    {
        string path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
        m=new Material(Shader.Find("Universal Render Pipeline/Unlit"));m.SetColor("_BaseColor",color);AssetDatabase.CreateAsset(m,path);return m;
    }
    static GameObject Node(string name,Transform parent,bool ui)
    {
        var child=parent.Find(name);if(child!=null)return child.gameObject;
        var go=ui?new GameObject(name,typeof(RectTransform)):new GameObject(name);
        go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Rota5 bomb setup");return go;
    }
    static void Rect(GameObject go,Vector2 position,Vector2 size)
    {
        var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=position;r.sizeDelta=size;
    }
    static Text Text(string name,Transform parent,Vector2 p,Vector2 size,int font)
    {
        var go=Node(name,parent,true);Rect(go,p,size);var t=Add<Text>(go);t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=font;
        t.color=new Color(.95f,.85f,.65f);t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;return t;
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
    public static void Batch()
    {
        try{Apply();Apply();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);SessionState.SetBool("R5Phase4",true);EditorApplication.EnterPlaymode();}
        catch(Exception e){File.WriteAllText(Reports+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Phase4",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;new GameObject("Rota5 Phase4 verification").AddComponent<Rota5BombaKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string path=Reports+"play-done.txt";
        if(!File.Exists(path)&&EditorApplication.timeSinceStartup-started<120)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Phase4",false);
        bool pass=File.Exists(path)&&File.ReadAllText(path).Contains("failures=0");
        if(!File.Exists(path))File.WriteAllText(Reports+"error.txt","Play verification timeout.");
        EditorApplication.Exit(pass?0:1);
    }
}
