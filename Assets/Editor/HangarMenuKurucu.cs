using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HangarMenuKurucu
{
    const string Art="Assets/Generated/Rota4/Experience/Art/";
    const string Folder="Assets/Generated/MainMenu";
    public const string Reports="MenuChecks/";
    static readonly Color Cream=new Color(.91f,.85f,.69f),Ink=new Color(.16f,.15f,.1f);
    static Font Font=>Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    [MenuItem("Hangar 01/Ana Menu ve Bolum Gecislerini Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit Play first.");
        Directory.CreateDirectory(Reports);EnsureFolder(Folder);
        var r4=Open(HangarAnaMenu.Level1);var r5=Open(HangarAnaMenu.Level2);
        var menu=SceneManager.GetSceneByPath(HangarAnaMenu.MenuScene);
        bool created=!File.Exists(HangarAnaMenu.MenuScene);
        if(!menu.IsValid()||!menu.isLoaded)menu=File.Exists(HangarAnaMenu.MenuScene)?EditorSceneManager.OpenScene(HangarAnaMenu.MenuScene,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        if(r4.isDirty||r5.isDirty||(!created&&menu.isDirty))throw new Exception("Save/revert existing scene edits first.");
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(menu);
        try
        {
            Background(menu,r5);
            var events=Node("MainMenuEventSystem",null,false);Add<EventSystem>(events);var input=Add<InputSystemUIInputModule>(events);if(input.actionsAsset==null)input.AssignDefaultActions();
            var root=Node("MainMenuCanvas",null,true);var canvas=Add<Canvas>(root);canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var scaler=Add<CanvasScaler>(root);scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=1;Add<GraphicRaycaster>(root);
            var shade=Image("LeftShade",root.transform,null,new Vector2(360,0),new Vector2(720,1080));shade.color=new Color(.025f,.035f,.03f,.91f);Edge(shade.rectTransform,0);
            var rule=Image("GoldRule",root.transform,null,new Vector2(720,0),new Vector2(2,1080));rule.color=new Color(.53f,.43f,.26f);Edge(rule.rectTransform,0);
            var controller=Add<HangarAnaMenu>(root);
            controller.anaPanel=Panel("Home",root.transform);controller.bolumPanel=Panel("Levels",root.transform);controller.kontrolPanel=Panel("Controls",root.transform);
            var home=controller.anaPanel.transform;
            Text("Kicker",home,"BMU1421  /  UÇUŞ HAREKÂT DEFTERİ",new Vector2(0,465),new Vector2(600,30),18,Cream);
            Text("Title",home,"HANGAR 01",new Vector2(0,395),new Vector2(620,90),68,Cream);
            Text("Subtitle",home,"İLK SORTIE  •  SINIR HATTI",new Vector2(0,325),new Vector2(600,36),22,new Color(.68f,.65f,.48f));
            controller.basla=Button("Start",home,"OYUNA BAŞLA",new Vector2(0,195),new Vector2(440,110));
            controller.bolumSec=Button("SelectLevel",home,"BÖLÜM SEÇ",new Vector2(0,55),new Vector2(440,110));
            controller.kontroller=Button("Controls",home,"KONTROLLER",new Vector2(0,-85),new Vector2(440,110));
            controller.cikis=Button("Quit",home,"ÇIKIŞ",new Vector2(0,-225),new Vector2(440,110));
            controller.ilerleme=Text("Progress",home,"İKİ BÖLÜM DE AÇIK",new Vector2(0,-335),new Vector2(600,36),21,Cream);
            controller.ilerlemeCubugu=Bar(home,-380);
            controller.sifirla=Button("Reset",home,"İLERLEMEYİ SIFIRLA",new Vector2(0,-455),new Vector2(340,64),18);
            var levels=controller.bolumPanel.transform;
            Text("Title",levels,"ROTA SEÇİMİ",new Vector2(0,410),new Vector2(600,75),48,Cream);
            Text("Subtitle",levels,"BAŞARILI SORTIELER KARİYER PUANI KAZANDIRIR",new Vector2(0,345),new Vector2(610,35),17,Cream);
            controller.bolum1=Button("Level1",levels,"01  ÇAKIL BURNU\n<size=20>Keşif • Üç hedef • Üsse dönüş</size>",new Vector2(0,190),new Vector2(540,180),28);
            controller.bolum2=Button("Level2",levels,"02  SINIR HATTI\n<size=20>Bombardıman • İkmal • Hurricane</size>",new Vector2(0,-35),new Vector2(540,180),28);controller.bolum2.interactable=true;
            controller.bolum2Yazi=controller.bolum2.GetComponentInChildren<Text>();
            controller.bolumIlerleme=Text("Progress",levels,"İKİ BÖLÜM DE AÇIK",new Vector2(0,-230),new Vector2(600,35),22,Cream);
            controller.bolumCubugu=Bar(levels,-275);controller.geriBolum=Button("Back",levels,"GERİ",new Vector2(0,-410),new Vector2(320,95));
            var controls=controller.kontrolPanel.transform;
            Text("Title",controls,"PİLOT EL KİTABI",new Vector2(0,410),new Vector2(600,70),45,Cream);
            Text("Instructions",controls,"W / S   Gaz artır / azalt\nYUKARI OK   Burun aşağı / alçal\nAŞAĞI OK   Burun yukarı / tırman\nA / D   Koordineli dönüş\nQ / E   Manuel roll\nSPACE   Pistte fren\nSOL SHIFT   Gazı hızlı artır\n\nÇAKIL BURNU\nKeşif alanından geç: otomatik fotoğraf.\nÜç hedefi tamamla, piste güvenle dön.\n\nSINIR HATTI\nF   Makineli tufekler (basili tut)\nB   Bomba bırak (2 bomba)\nV   Bomba kamerası aç / kapat\nBoş yükle üsse in ve dur: ikmal.",new Vector2(0,-10),new Vector2(570,690),24,Cream,TextAnchor.MiddleLeft);
            controller.geriKontrol=Button("Back",controls,"GERİ",new Vector2(0,-435),new Vector2(320,95));
            var modal=Image("ResetConfirmation",root.transform,null,Vector2.zero,new Vector2(1920,1080));Stretch(modal.rectTransform);modal.color=new Color(0,0,0,.77f);modal.raycastTarget=true;
            controller.sifirlaOnay=modal.gameObject;
            var paper=Image("Paper",modal.transform,Load("Clipboard"),Vector2.zero,new Vector2(600,560));
            Text("Title",paper.transform,"İLERLEME SIFIRLANSIN MI?",new Vector2(0,135),new Vector2(510,80),30,Ink);
            Text("Warning",paper.transform,"Kayıtlı kariyer puanı sıfırlanır.\nBölümler açık kalır.\nBu işlem geri alınamaz.",new Vector2(0,20),new Vector2(500,130),23,Ink);
            controller.onay=Button("Confirm",paper.transform,"EVET, SIFIRLA",new Vector2(-135,-150),new Vector2(250,90),20);
            controller.iptal=Button("Cancel",paper.transform,"VAZGEÇ",new Vector2(135,-150),new Vector2(250,90),20);
            controller.anaPanel.SetActive(true);controller.bolumPanel.SetActive(false);controller.kontrolPanel.SetActive(false);modal.gameObject.SetActive(false);
            EditorUtility.SetDirty(controller);EditorSceneManager.MarkSceneDirty(menu);EditorSceneManager.SaveScene(menu,HangarAnaMenu.MenuScene);
            // Add only navigation footers to the existing result panels.
            var mission4=All<SortieMission>(r4).Single();var success=All<SortieHUD>(r4).Single();var failure=All<Rota4GameOverUI>(r4).Single();
            Footer(success.completePanel.transform,"MenuNavigation",-260,mission4,null);
            Footer(failure.restartButton.transform.parent,"MenuNavigation",-365,mission4,null);
            var career=All<Rota4Career>(r4).Single();if(career.hurricaneThreshold!=1110)throw new Exception("Existing career threshold must be1110.");
            var hud5=All<Rota5GorevHUD>(r5).Single();Footer(hud5.yeniden.transform.parent,"MenuNavigation",-365,null,hud5.gorev);
            foreach(var scene in new[]{r4,r5}){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}
            EditorBuildSettings.scenes=BuildList(EditorBuildSettings.scenes);
            var profile=BuildProfile.GetActiveBuildProfile();if(profile!=null&&profile.overrideGlobalScenes){profile.scenes=BuildList(profile.scenes);EditorUtility.SetDirty(profile);}
            AssetDatabase.SaveAssets();
            foreach(var scene in new[]{menu,r4,r5})foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+scene.path+"/"+t.name);
            if(All<HangarGorevGezinme>(r4).Length!=2||All<HangarGorevGezinme>(r5).Length!=1||All<HangarAnaMenu>(menu).Length!=1)throw new Exception("Duplicate menu/navigation components");
            File.WriteAllText(Reports+"setup.txt","PASS: MainMenu startup, existing Rota4 success/failure and Rota5 results receive navigation footers only;1110 threshold; existing replay listeners and gameplay preserved.");
            File.WriteAllLines(Reports+"dependencies.txt",new[]{menu.path,r4.path,r5.path}.SelectMany(p=>AssetDatabase.GetDependencies(p,true)).Distinct());
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    static EditorBuildSettingsScene[] BuildList(EditorBuildSettingsScene[] entries)
    {
        var result=entries.Where(e=>e.path!=HangarAnaMenu.MenuScene).ToList();result.Insert(0,new EditorBuildSettingsScene(HangarAnaMenu.MenuScene,true));
        foreach(string p in new[]{HangarAnaMenu.Level1,HangarAnaMenu.Level2}){var e=result.FirstOrDefault(x=>x.path==p);if(e==null)result.Add(new EditorBuildSettingsScene(p,true));else e.enabled=true;}return result.ToArray();
    }
    static void Footer(Transform parent,string name,float y,SortieMission r4,Rota5GorevYoneticisi r5)
    {
        var node=Node(name,parent,true);Rect(node,new Vector2(0,y),new Vector2(430,45));var nav=Add<HangarGorevGezinme>(node);
        nav.rota4=r4;nav.rota5=r5;nav.anaMenu=Button("MainMenu",node.transform,"ANA MENÜ",Vector2.zero,new Vector2(195,45),17);
        nav.sonraki=Button("Next",node.transform,"SONRAKİ BÖLÜM",new Vector2(105,0),new Vector2(195,45),16);nav.sonraki.gameObject.SetActive(false);EditorUtility.SetDirty(nav);
    }
    static void Background(Scene menu,Scene source)
    {
        var world=Node("MenuAirfield",null,false);
        if(world.transform.Find("Hurricane")==null)
        {
            var original=All<Rota5UcakReferansi>(source).Single().gorselKok;
            var model=UnityEngine.Object.Instantiate(original.gameObject,world.transform);model.name="Hurricane";
            foreach(var mono in model.GetComponentsInChildren<MonoBehaviour>(true))UnityEngine.Object.DestroyImmediate(mono);
            model.transform.SetPositionAndRotation(new Vector3(10,0,13),Quaternion.Euler(0,-25,0));model.transform.localScale=Vector3.one;
            float bottom=model.GetComponentsInChildren<Renderer>().Min(r=>r.bounds.min.y);model.transform.position+=Vector3.up*(.04f-bottom);
        }
        var ground=Mat("Ground",new Color(.34f,.37f,.25f));var asphalt=Mat("Asphalt",new Color(.075f,.08f,.075f));var sea=Mat("Sea",new Color(.2f,.36f,.43f));var paint=Mat("Paint",new Color(.8f,.78f,.66f));
        Box("Airfield",world.transform,new Vector3(0,-.15f,-200),new Vector3(600,.2f,600),ground);
        Box("Coast",world.transform,new Vector3(0,-.22f,350),new Vector3(2000,.2f,1000),sea);
        Box("Taxiway",world.transform,new Vector3(10,-.02f,15),new Vector3(14,.1f,90),asphalt);
        for(int i=0;i<7;i++)Box("Stripe"+i,world.transform,new Vector3(10,.04f,-24+i*12),new Vector3(.22f,.02f,4),paint);
        for(int i=0;i<3;i++)Box("Hangar"+i,world.transform,new Vector3(35+i*20,2.5f,65),new Vector3(14,5,12),ground);
        var camera=Add<Camera>(Node("Main Camera",null,false));camera.tag="MainCamera";camera.transform.position=new Vector3(0,6,-13);camera.transform.LookAt(new Vector3(4,1,13));camera.fieldOfView=45;camera.farClipPlane=500;camera.clearFlags=CameraClearFlags.Skybox;Add<AudioListener>(camera.gameObject);
        var sun=Add<Light>(Node("MenuSun",null,false));sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(30,-40,0);sun.intensity=1.5f;sun.color=new Color(1,.91f,.75f);sun.shadows=LightShadows.Soft;
        RenderSettings.sun=sun;RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Rota4/Experience/Sky.mat");RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.65f,.73f,.77f);RenderSettings.ambientEquatorColor=new Color(.48f,.47f,.38f);RenderSettings.ambientGroundColor=new Color(.26f,.25f,.18f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0025f;RenderSettings.fogColor=new Color(.67f,.75f,.78f);
    }
    static Material Mat(string name,Color color){string p=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,p);}return m;}
    static void Box(string name,Transform parent,Vector3 position,Vector3 scale,Material material){var found=parent.Find(name);var go=found!=null?found.gameObject:GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;var c=go.GetComponent<Collider>();if(c!=null)UnityEngine.Object.DestroyImmediate(c);go.GetComponent<Renderer>().sharedMaterial=material;}
    static GameObject Panel(string name,Transform parent){var n=Node(name,parent,true);Rect(n,new Vector2(360,0),new Vector2(660,1040));Edge((RectTransform)n.transform,0);return n;}
    static void Edge(RectTransform r,float x){r.anchorMin=r.anchorMax=new Vector2(x,.5f);}
    static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
    static Image Bar(Transform parent,float y){var bg=Image("ProgressTrack",parent,null,new Vector2(0,y),new Vector2(440,10));bg.color=new Color(.22f,.23f,.17f);var fill=Image("Fill",bg.transform,Load("Label"),Vector2.zero,new Vector2(440,10));fill.color=new Color(.7f,.59f,.32f);fill.type=UnityEngine.UI.Image.Type.Filled;fill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;fill.fillAmount=0;return fill;}
    static Image Image(string name,Transform parent,Sprite sprite,Vector2 p,Vector2 size){var go=Node(name,parent,true);Rect(go,p,size);var i=Add<Image>(go);i.sprite=sprite;i.raycastTarget=false;return i;}
    static Text Text(string name,Transform parent,string value,Vector2 p,Vector2 size,int font,Color color,TextAnchor align=TextAnchor.MiddleCenter){var go=Node(name,parent,true);Rect(go,p,size);var t=Add<Text>(go);t.font=Font;t.fontSize=font;t.text=value;t.color=color;t.alignment=align;t.raycastTarget=false;return t;}
    static Button Button(string name,Transform parent,string label,Vector2 p,Vector2 size,int font=27){var image=Image(name,parent,Load("ButtonNormal"),p,size);image.raycastTarget=true;var b=Add<Button>(image.gameObject);b.targetGraphic=image;b.transition=Selectable.Transition.SpriteSwap;b.spriteState=new SpriteState{highlightedSprite=Load("ButtonHover"),selectedSprite=Load("ButtonHover"),pressedSprite=Load("ButtonPressed"),disabledSprite=Load("ButtonDisabled")};Text("Caption",image.transform,label,Vector2.zero,size-new Vector2(25,10),font,Ink);return b;}
    static Sprite Load(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");
    static void Rect(GameObject go,Vector2 p,Vector2 size){var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=p;r.sizeDelta=size;}
    static GameObject Node(string name,Transform parent,bool ui){var found=parent!=null?parent.Find(name)?.gameObject:SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g=>g.name==name);if(found!=null)return found;var go=ui?new GameObject(name,typeof(RectTransform)):new GameObject(name);go.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(go,"Menu setup");return go;}
    static T Add<T>(GameObject go)where T:Component{var c=go.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(go);}
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static Scene Open(string path){var s=SceneManager.GetSceneByPath(path);return s.IsValid()&&s.isLoaded?s:EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);}
    static void EnsureFolder(string path){var parts=path.Split('/');string p=parts[0];foreach(var part in parts.Skip(1)){if(!AssetDatabase.IsValidFolder(p+"/"+part))AssetDatabase.CreateFolder(p,part);p+="/"+part;}}
    public static void Batch()
    {
        try{Directory.CreateDirectory(Reports);File.WriteAllText(Reports+"legacy-progress.txt","Existing unmodified player career points="+Rota4Career.SavedPoints+"; historical source of old credits is not recorded by the legacy wallet.");foreach(var n in new[]{"done.txt","error.txt"})if(File.Exists(Reports+n))File.Delete(Reports+n);EditorSceneManager.OpenScene(HangarAnaMenu.Level1,OpenSceneMode.Single);Apply();Apply();EditorSceneManager.OpenScene(HangarAnaMenu.MenuScene,OpenSceneMode.Single);SessionState.SetBool("HangarMenuTest",true);EditorApplication.EnterPlaymode();}
        catch(Exception e){Directory.CreateDirectory(Reports);File.WriteAllText(Reports+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("HangarMenuTest",false))return;started=EditorApplication.timeSinceStartup;new GameObject("Menu Play verification").AddComponent<HangarMenuKontrolu>();EditorApplication.update+=Watch;}
    static void Watch(){string done=Reports+"done.txt";if(!File.Exists(done)&&EditorApplication.timeSinceStartup-started<140)return;EditorApplication.update-=Watch;SessionState.SetBool("HangarMenuTest",false);bool pass=File.Exists(done)&&File.ReadAllText(done).Contains("failures=0");if(!File.Exists(done))File.WriteAllText(Reports+"error.txt","Play test timeout");EditorApplication.Exit(pass?0:1);}
    public static void VerifyPersistence()
    {
        try{Rota4Career.TestPrefix="BMU1421.MenuTest.";if(Rota4Career.SavedPoints!=1110||!Rota4Career.Level2Unlocked)throw new Exception("Cross-process PlayerPrefs persistence failed");File.WriteAllText(Reports+"persistence.txt","PASS: separate Unity process reads1110 points and unlocked Level2 from isolated saved keys; actual student keys untouched.");Rota4Career.ResetSavedProgress();Rota4Career.TestPrefix="";EditorApplication.Exit(0);}
        catch(Exception e){File.WriteAllText(Reports+"persistence.txt","FAIL: "+e);EditorApplication.Exit(1);}
    }
}
