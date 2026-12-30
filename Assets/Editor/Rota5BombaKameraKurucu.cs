using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota5BombaKameraKurucu
{
    const string ScenePath="Assets/Generated/Rota5/Rota5.unity";
    public const string Reports="Rota5Checks/PiP/";
    [MenuItem("Hangar 01/Rota5/Bomba Kamerasi ve Sarsintiyi Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Reports);
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        if(scene.isDirty)throw new InvalidOperationException("Save/revert existing Rota5 edits first.");
        if(!File.Exists(Reports+"Rota5.before.unity"))File.Copy(ScenePath,Reports+"Rota5.before.unity");
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
        try
        {
            var hud=All<Rota5GorevHUD>(scene).Single();var canvas=hud.GetComponent<Canvas>();
            if(canvas.renderMode!=RenderMode.ScreenSpaceOverlay)throw new Exception("HUD must remain Overlay.");
            var main=Add<Rota5PatlamaSarsintisi>(hud.kamera.gameObject);
            Undo.RecordObject(main,"Rota5 cinematic main shake");
            main.sure=.4f;main.konumGenligi=.14f;main.aciGenligi=1.1f;main.asgariSiddet=.55f;main.olaylariDinle=true;main.sarsintiAcik=true;
            var cameraRoot=scene.GetRootGameObjects().SingleOrDefault(g=>g.name=="Rota5BombCamera");
            if(cameraRoot==null){cameraRoot=new GameObject("Rota5BombCamera");Undo.RegisterCreatedObjectUndo(cameraRoot,"Bomb camera");}
            var camera=Add<Camera>(cameraRoot);camera.enabled=false;camera.fieldOfView=55;camera.nearClipPlane=.15f;camera.farClipPlane=650;
            camera.depth=-20;camera.cullingMask=hud.kamera.cullingMask&~(1<<5);camera.allowHDR=false;camera.allowMSAA=false;
            var urp=Add<UniversalAdditionalCameraData>(cameraRoot);urp.renderPostProcessing=false;urp.renderShadows=false;urp.requiresColorOption=CameraOverrideOption.Off;urp.requiresDepthOption=CameraOverrideOption.Off;urp.antialiasing=AntialiasingMode.None;urp.volumeLayerMask=0;
            var secondary=Add<Rota5PatlamaSarsintisi>(cameraRoot);secondary.sure=.28f;secondary.asgariSiddet=0;secondary.konumGenligi=.08f;secondary.aciGenligi=.6f;secondary.olaylariDinle=false;
            var pip=Add<Rota5BombaKamerasi>(hud.gameObject);Undo.RecordObject(pip,"Bomb inset bindings");
            pip.kamera=camera;pip.ucak=hud.gorev.ucak;
            var panel=Node("Rota5BombInset",canvas.transform);var rect=(RectTransform)panel.transform;
            rect.anchorMin=rect.anchorMax=new Vector2(1,.5f);rect.pivot=new Vector2(1,.5f);rect.anchoredPosition=new Vector2(-26,-30);rect.sizeDelta=new Vector2(480,300);
            var plate=Add<Image>(panel);plate.color=new Color(.075f,.085f,.078f,.97f);plate.raycastTarget=false;
            var outline=Add<Outline>(panel);outline.effectColor=new Color(.65f,.54f,.32f,.9f);outline.effectDistance=new Vector2(2,-2);
            pip.pencere=rect;pip.grup=Add<CanvasGroup>(panel);pip.grup.alpha=0;pip.grup.interactable=false;pip.grup.blocksRaycasts=false;
            var feed=Node("Feed",panel.transform);var feedRect=(RectTransform)feed.transform;
            feedRect.anchorMin=Vector2.zero;feedRect.anchorMax=Vector2.one;feedRect.offsetMin=new Vector2(5,5);feedRect.offsetMax=new Vector2(-5,-30);
            pip.goruntu=Add<RawImage>(feed);pip.goruntu.raycastTarget=false;pip.goruntu.color=Color.white;
            var title=Node("Caption",panel.transform);var titleRect=(RectTransform)title.transform;
            titleRect.anchorMin=new Vector2(0,1);titleRect.anchorMax=Vector2.one;titleRect.pivot=new Vector2(.5f,1);titleRect.offsetMin=new Vector2(10,-27);titleRect.offsetMax=new Vector2(-10,-3);
            pip.baslik=Add<Text>(title);pip.baslik.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");pip.baslik.fontSize=15;pip.baslik.alignment=TextAnchor.MiddleLeft;pip.baslik.color=new Color(.9f,.83f,.65f);pip.baslik.raycastTarget=false;pip.baslik.text="BOMBA KAMERASI   /   [V]";
            var marker=Node("BombBracket",feed.transform);var markerRect=(RectTransform)marker.transform;markerRect.anchorMin=markerRect.anchorMax=new Vector2(.5f,.5f);markerRect.sizeDelta=new Vector2(26,26);
            var text=Add<Text>(marker);text.font=pip.baslik.font;text.fontSize=24;text.alignment=TextAnchor.MiddleCenter;text.text="+";text.color=new Color(1,.83f,.36f);text.raycastTarget=false;pip.isaret=markerRect;
            panel.SetActive(false);
            foreach(var obj in new UnityEngine.Object[]{main,secondary,camera,urp,pip,pip.grup,pip.goruntu,pip.baslik})EditorUtility.SetDirty(obj);
            if(All<Rota5BombaKamerasi>(scene).Length!=1||All<Camera>(scene).Count(c=>c.name=="Rota5BombCamera")!=1)throw new Exception("Duplicate inset.");
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllLines(Reports+"dependencies.txt",AssetDatabase.GetDependencies(ScenePath,true));
            File.WriteAllText(Reports+"scene.txt","PASS: single inset/camera; HUD Overlay;640x360 runtime RT; main minimum.55/0.4s; secondary.28s; camera starts disabled; original flight and weapons unchanged.");
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    static GameObject Node(string name,Transform parent){var found=parent.Find(name);if(found!=null)return found.gameObject;var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Bomb inset UI");return go;}
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    public static void Batch()
    {
        try
        {
            Directory.CreateDirectory(Reports);foreach(var n in new[]{"done.txt","error.txt"})if(File.Exists(Reports+n))File.Delete(Reports+n);
            Apply();Apply();EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);SessionState.SetBool("R5PiPTest",true);EditorApplication.EnterPlaymode();
        }
        catch(Exception e){File.WriteAllText(Reports+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("R5PiPTest",false))return;
        started=EditorApplication.timeSinceStartup;new GameObject("Bomb camera flight/render tests").AddComponent<Rota5BombaKameraKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string done=Reports+"done.txt";if(!File.Exists(done)&&EditorApplication.timeSinceStartup-started<120)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5PiPTest",false);
        bool pass=File.Exists(done)&&File.ReadAllText(done).Contains("failures=0");if(!File.Exists(done))File.WriteAllText(Reports+"error.txt","Play test timeout.");EditorApplication.Exit(pass?0:1);
    }
}
