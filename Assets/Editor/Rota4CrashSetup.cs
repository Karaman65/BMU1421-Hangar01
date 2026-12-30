using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class Rota4CrashSetup
{
    const string Path="Assets/Generated/Rota4/Rota4.unity";
    const string Art="Assets/Generated/Rota4/Experience/Art/";
    [MenuItem("Hangar 01/Rota4/Cakilma ve Gorev Sonu Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        var scene=SceneManager.GetSceneByPath(Path);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        string backup="Assets/Generated/Rota4/Backups/Rota4_BeforeCrashSystem.unity";
        if(!File.Exists(backup))EditorSceneManager.SaveScene(scene,backup,true);
        var mission=All<SortieMission>(scene).Single();Configure(scene,mission);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene,Path);AssetDatabase.SaveAssets();
        Verify(scene);
    }
    public static void Configure(Scene scene,SortieMission mission)
    {
        if(scene.path!=Path)throw new InvalidOperationException("Rota4 only.");
        var detector=Add<Rota4CrashDetector>(mission.aircraft.gameObject);
        detector.flight=mission.aircraft;detector.runway=mission.runway;
        detector.waterSurface=All<Renderer>(scene).Single(r=>r.name=="Sea");detector.enabled=true;
        Undo.RecordObject(mission,"Crash event reference");mission.crashDetector=detector;
        var hud=All<SortieHUD>(scene).Single();var canvas=hud.GetComponent<Canvas>();
        Add<GraphicRaycaster>(canvas.gameObject);
        var ui=Add<Rota4GameOverUI>(canvas.gameObject);ui.mission=mission;
        var shade=Image("CrashOverlay",canvas.transform,null,Vector2.zero,new Vector2(1920,1080));
        shade.color=new Color(.035f,.025f,.015f,.78f);shade.raycastTarget=true;
        var paper=Image("CrashClipboard",shade.transform,Load("Clipboard"),Vector2.zero,new Vector2(630,830));
        Text("Headline",paper.transform,"ÇAKILDIN!",new Vector2(0,245),new Vector2(510,70),46,new Color(.48f,.09f,.06f));
        Text("Failure",paper.transform,"GÖREV BAŞARISIZ",new Vector2(0,180),new Vector2(510,44),27,new Color(.2f,.2f,.14f));
        ui.statistics=Text("Statistics",paper.transform,"",new Vector2(0,-18),new Vector2(480,340),23,new Color(.16f,.18f,.13f));
        var buttonImage=Image("Restart",paper.transform,Load("ButtonNormal"),new Vector2(0,-285),new Vector2(320,90));buttonImage.raycastTarget=true;
        var button=Add<Button>(buttonImage.gameObject);button.targetGraphic=buttonImage;button.interactable=true;button.transition=Selectable.Transition.SpriteSwap;
        button.spriteState=new SpriteState{highlightedSprite=Load("ButtonHover"),selectedSprite=Load("ButtonHover"),pressedSprite=Load("ButtonPressed"),disabledSprite=Load("ButtonDisabled")};
        Text("Label",button.transform,"YENİ SORTIE",Vector2.zero,new Vector2(290,50),26,new Color(.2f,.18f,.12f));
        ui.panel=shade.gameObject;ui.restartButton=button;shade.transform.SetAsLastSibling();shade.gameObject.SetActive(false);
        var events=All<EventSystem>(scene).FirstOrDefault(e=>e.gameObject.activeInHierarchy);
        if(events==null){var g=new GameObject("Rota4EventSystem");SceneManager.MoveGameObjectToScene(g,scene);Undo.RegisterCreatedObjectUndo(g,"Crash UI input");events=Add<EventSystem>(g);}
        var input=Add<InputSystemUIInputModule>(events.gameObject);input.enabled=true;if(input.actionsAsset==null)input.AssignDefaultActions();
        foreach(var other in events.GetComponents<BaseInputModule>())if(other!=input)other.enabled=false;
        var list=EditorBuildSettings.scenes.ToList();if(!list.Any(s=>s.path==Path))list.Add(new EditorBuildSettingsScene(Path,true));foreach(var entry in list.Where(s=>s.path==Path))entry.enabled=true;EditorBuildSettings.scenes=list.ToArray();
        var profile=BuildProfile.GetActiveBuildProfile();
        if(profile!=null&&profile.overrideGlobalScenes){list=profile.scenes.ToList();if(!list.Any(s=>s.path==Path))list.Add(new EditorBuildSettingsScene(Path,true));foreach(var entry in list.Where(s=>s.path==Path))entry.enabled=true;profile.scenes=list.ToArray();EditorUtility.SetDirty(profile);}
        EditorUtility.SetDirty(detector);EditorUtility.SetDirty(ui);
    }
    static void Verify(Scene scene)
    {
        var mission=All<SortieMission>(scene).Single();var detector=All<Rota4CrashDetector>(scene).Single();var ui=All<Rota4GameOverUI>(scene).Single();
        if(mission.crashDetector!=detector||detector.flight!=mission.aircraft||detector.waterSurface==null||detector.runway!=mission.runway||ui.mission!=mission||ui.restartButton==null||!ui.restartButton.interactable||!ui.restartButton.targetGraphic.raycastTarget||ui.panel.activeSelf)throw new Exception("Crash references/UI invalid.");
        if(All<EventSystem>(scene).Count(e=>e.isActiveAndEnabled)!=1||!All<InputSystemUIInputModule>(scene).Any(e=>e.isActiveAndEnabled))throw new Exception("UI input module invalid.");
        if(!EditorBuildSettings.scenes.Any(s=>s.path==Path&&s.enabled))throw new Exception("Restart scene missing.");
        Directory.CreateDirectory("Rota4Checks");File.WriteAllText("Rota4Checks/crash-scene.txt","PASS: single crash detector/UI; event references, water, runway, clickable Graphic/Button, EventSystem/InputSystemUIInputModule and build scene entry checked; failure overlay initially hidden.");
    }
    [MenuItem("Hangar 01/Rota4/Cakilma Mantigini Dogrula")]
    public static void Test()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Editor-only tests.");
        var scene=EditorSceneManager.OpenPreviewScene(Path);
        SortieMission mission=null;Rota4GameOverUI ui=null;
        try
        {
            mission=All<SortieMission>(scene).Single();var detector=All<Rota4CrashDetector>(scene).Single();ui=All<Rota4GameOverUI>(scene).Single();
            if(detector.EvaluateImpact(true,true,2,20,2,6,4)!=null)throw new Exception("Gentle landing classified crash.");
            if(detector.EvaluateImpact(true,false,0,42,0,0,0)!=null)throw new Exception("Rollout classified crash.");
            if(detector.EvaluateImpact(true,true,6,20,6,0,0)==null||detector.EvaluateImpact(true,true,0,40,0,0,0)==null||detector.EvaluateImpact(true,true,1,20,1,25,0)==null||detector.EvaluateImpact(true,true,1,20,1,0,25)==null||detector.EvaluateImpact(false,true,0,20,5,0,0)==null)throw new Exception("Dangerous impact missed.");
            Call(mission,"Awake");Call(mission,"OnEnable");Call(detector,"Awake");Call(ui,"OnEnable");
            int count=0;mission.GameOver+=()=>count++;
            Call(detector,"Crash","Initial contact");if(detector.HasCrashed||mission.Finished)throw new Exception("Unarmed spawn crash.");
            mission.RegisterPhoto(mission.objectives[0]);float time=mission.Elapsed;
            typeof(Rota4CrashDetector).GetField("armed",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(detector,true);
            Call(detector,"Crash","Test: sert iniş");Call(detector,"Crash","Duplicate");
            Call(mission,"Update");Call(mission,"CompleteSortie");
            if(!mission.Failed||!mission.Finished||count!=1||mission.Score!=100||mission.Completed!=1||mission.Elapsed!=time||mission.RegisterPhoto(mission.objectives[1])||mission.aircraft.enabled||!mission.aircraft.GetComponent<Rigidbody>().isKinematic)throw new Exception("Failure freeze/score guard failed.");
            if(!ui.panel.activeSelf||!ui.statistics.text.Contains("100")||!ui.statistics.text.Contains("1 / 3"))throw new Exception("Real statistics UI failed.");
            RenderTestPanel(ui);
        }
        finally{if(ui!=null)Call(ui,"OnDisable");if(mission!=null){Call(mission,"OnDisable");}EditorSceneManager.ClosePreviewScene(scene);}
        // Fresh scene verifies restart serialization and retained successful completion.
        scene=EditorSceneManager.OpenPreviewScene(Path);
        try
        {
            var m=All<SortieMission>(scene).Single();if(m.Failed||m.Finished||m.Score!=0||m.Completed!=0||m.Elapsed!=0||m.objectives.Any(t=>t.photographed))throw new Exception("Fresh scene did not reset.");
            foreach(var t in m.objectives)m.RegisterPhoto(t);Call(m,"CompleteSortie");Call(m,"CompleteSortie");
            if(!m.Finished||m.Failed||m.Score!=300+m.landingBonus+m.noDamageBonus)throw new Exception("Success flow broken.");
        }finally{EditorSceneManager.ClosePreviewScene(scene);}
        File.WriteAllText("Rota4Checks/crash-tests.txt","PASS: safe touchdown/rollout; hard/fast/tilted/obstacle impact classification; unarmed spawn ignored; one failure event; retained 100 photo points; no further score/timer/photography/landing bonus; rigidbody frozen; actual stats UI; fresh scene reset; success score 300 + configured landing/no-damage bonuses once. Editor method tests only, NOT crash/landing/restart Play tests.");
    }
    static void Call(object o,string name,params object[] args)=>o.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,args);
    static void RenderTestPanel(Rota4GameOverUI ui)
    {
        var display=All<Rota4GameOverUI>(SceneManager.GetSceneByPath(Path)).Single();
        string originalText=display.statistics.text;bool shown=display.panel.activeSelf;
        display.statistics.text=ui.statistics.text;display.panel.SetActive(true);
        var camera=display.mission.view;var canvas=display.GetComponent<Canvas>();
        var target=camera.targetTexture;var active=RenderTexture.active;var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
        var rt=new RenderTexture(1920,1080,24);var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        try
        {
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            camera.targetTexture=rt;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();
            File.WriteAllBytes("Rota4Checks/CrashPanel_EditorTest.png",image.EncodeToPNG());
        }
        finally{display.statistics.text=originalText;display.panel.SetActive(shown);camera.targetTexture=target;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;RenderTexture.active=active;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }
    static T[] All<T>(Scene scene) where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject g)where T:Component{var c=g.GetComponent<T>();if(c==null)c=Undo.AddComponent<T>(g);return c;}
    static Sprite Load(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");
    static GameObject Node(string name,Transform parent,Vector2 pos,Vector2 size){var found=parent.Find(name);GameObject g=found!=null?found.gameObject:new GameObject(name,typeof(RectTransform));if(found==null){g.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(g,"Crash panel");}var r=(RectTransform)g.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;r.localScale=Vector3.one;return g;}
    static Image Image(string name,Transform parent,Sprite sprite,Vector2 pos,Vector2 size){var i=Add<Image>(Node(name,parent,pos,size));i.sprite=sprite;i.raycastTarget=false;return i;}
    static Text Text(string name,Transform parent,string content,Vector2 pos,Vector2 size,int fontSize,Color color){var t=Add<Text>(Node(name,parent,pos,size));t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=content;t.fontSize=fontSize;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;return t;}

}


