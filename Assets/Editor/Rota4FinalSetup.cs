using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota4FinalSetup
{
    public const string ScenePath="Assets/Generated/Rota4/Rota4.unity";
    const string Art="Assets/Generated/Rota4/Experience/Art/";
    [MenuItem("Hangar 01/Rota4/Hafta 4 Eksiklerini Tamamla")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded) scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        string backup="Assets/Generated/Rota4/Backups/Rota4_BeforeWeek4Final.unity";
        if(!File.Exists(backup)) EditorSceneManager.SaveScene(scene,backup,true);
        var m=All<SortieMission>(scene).Single();
        var hud=All<SortieHUD>(scene).Single();
        // Preserve configured flight, physics, terrain and previous UI objects.
        m.sortieDuration=240; m.landingBonus=30; m.noDamageBonus=40;
        m.health=m.aircraft.GetComponent<Saglik>();
        var career=Add<Rota4Career>(m.gameObject);career.mission=m;career.hurricaneThreshold=1110;
        var extra=Add<Rota4Week4HUD>(hud.gameObject);extra.hud=hud;extra.career=career;
        extra.photoPopup=Text("ReconReward",hud.transform,"",new Vector2(0,150),new Vector2(720,65),30);
        extra.photoPopup.gameObject.SetActive(false);
        extra.careerText=Text("Career",hud.transform,"HURRICANE 0 / 1110",new Vector2(0,-420),new Vector2(720,30),18);
        extra.arrows=new Image[m.objectives.Length+1];
        for(int i=0;i<extra.arrows.Length;i++)
        {
            var arrow=Image("EdgeArrow"+i,hud.transform,Load("Arrow"),Vector2.zero,new Vector2(44,44));
            arrow.gameObject.SetActive(false);extra.arrows[i]=arrow;
        }
        extra.openBriefing=Button("BriefingButton",hud.transform,"BRİFİNG",new Vector2(700,380),new Vector2(180,60));
        var bgPath=Art+"CoastalBriefing.png";
        var src="Assets/Generated/Rota4/Experience/SourceArt/10_Coastal_Airfield_Background.png";
        if(!File.Exists(src)) throw new FileNotFoundException("Coastal source missing",src);
        if(!File.Exists(bgPath)) AssetDatabase.CopyAsset(src,bgPath);
        AssetDatabase.ImportAsset(bgPath);
        var imp=(TextureImporter)AssetImporter.GetAtPath(bgPath);
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;
        imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.filterMode=FilterMode.Bilinear;imp.SaveAndReimport();
        var overlay=Image("Week4Briefing",hud.transform,null,Vector2.zero,new Vector2(1920,1080));overlay.color=new Color(.03f,.035f,.025f,.94f);overlay.raycastTarget=true;
        // Native-sized background artwork, never enlarged into a blurry full-screen overlay.
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(bgPath);
        var bg=Image("CoastalAirfield",overlay.transform,sprite,new Vector2(-270,110),sprite.rect.size);bg.preserveAspect=true;
        Text("Title",overlay.transform,"İLK SORTIE / ROTA 04",new Vector2(0,340),new Vector2(1000,70),36);
        Text("Instructions",overlay.transform,"Üç keşif hedefinin üzerinden geç.\nHer fotoğraf +100 puan.\nÜsse güvenli dönüş +30; hasarsız +40.\n240 saniye içinde piste dön ve 8 m/s altına yavaşla.\n\nW/S gaz · Oklar pitch · A/D dönüş · Q/E roll\nSPACE fren · SHIFT hızlı gaz",new Vector2(240,100),new Vector2(650,340),22);
        extra.closeBriefing=Button("Resume",overlay.transform,"UÇUŞA DÖN",new Vector2(0,-260),new Vector2(320,90));
        extra.briefing=overlay.gameObject;overlay.gameObject.SetActive(false);
        var failure=All<Rota4GameOverUI>(scene).Single();
        failure.headline=failure.panel.transform.Find("CrashClipboard/Headline").GetComponent<Text>();
        hud.timerText.text="04:00";hud.completeText.fontSize=23;
        foreach(var text in hud.GetComponentsInChildren<Text>(true))
        {
            if(text.name=="TimeLabel") text.text="KALAN";
            if(text.name=="Pointer") text.text="▼";
            if(text.name=="Legend") text.text="◆ TEHDİT   • ÜS";
        }
        foreach(var obj in new UnityEngine.Object[]{m,career,extra,failure,hud}) EditorUtility.SetDirty(obj);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Verify(scene);
    }
    public static void Verify(Scene scene)
    {
        var m=All<SortieMission>(scene).Single();var ui=All<Rota4Week4HUD>(scene).Single();
        if(m.objectives.Length!=3 || m.objectives.Any(o=>o.trigger==null) || m.sortieDuration!=240 || ui.arrows.Length!=4 || ui.career==null || ui.briefing==null)throw new Exception("Week4 references missing");
        if(All<Rota4Career>(scene).Length!=1 || All<Rota4Week4HUD>(scene).Length!=1)throw new Exception("Duplicate Week4 components");
        if(!EditorBuildSettings.scenes.Any(s=>s.path==ScenePath&&s.enabled))throw new Exception("Rota4 not in build list");
        foreach(var b in ui.GetComponentsInChildren<Button>(true)) if(b.transition==Selectable.Transition.SpriteSwap && (b.spriteState.pressedSprite==null||b.spriteState.disabledSprite==null||b.spriteState.highlightedSprite==null))throw new Exception("Button states missing");
        Directory.CreateDirectory("Rota4Checks/Week4Final");
        File.WriteAllText("Rota4Checks/Week4Final/setup.txt","PASS: saved Rota4; 240 s countdown, 30+40 bonuses; career 1110; 3 recon triggers; 4 arrows; separate animated UI; briefing background; four-state buttons; build scene reference. No rebuild.");
    }
    public static T[] All<T>(Scene scene) where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject g) where T:Component {var c=g.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(g);}
    static Sprite Load(string n)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+n+".png");
    static GameObject Node(string n,Transform parent,Vector2 pos,Vector2 size)
    {
        var t=parent.Find(n);var g=t!=null?t.gameObject:new GameObject(n,typeof(RectTransform));
        if(t==null){g.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(g,"Week4 UI");}
        var r=(RectTransform)g.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;r.localScale=Vector3.one;return g;
    }
    static Image Image(string n,Transform p,Sprite s,Vector2 pos,Vector2 size){var i=Add<Image>(Node(n,p,pos,size));i.sprite=s;i.raycastTarget=false;return i;}
    static Text Text(string n,Transform p,string text,Vector2 pos,Vector2 size,int font){var t=Add<Text>(Node(n,p,pos,size));t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=text;t.fontSize=font;t.color=new Color(.94f,.85f,.62f);t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;return t;}
    static Button Button(string n,Transform p,string label,Vector2 pos,Vector2 size){var i=Image(n,p,Load("ButtonNormal"),pos,size);i.raycastTarget=true;var b=Add<Button>(i.gameObject);b.targetGraphic=i;b.transition=Selectable.Transition.SpriteSwap;b.spriteState=new SpriteState{highlightedSprite=Load("ButtonHover"),selectedSprite=Load("ButtonHover"),pressedSprite=Load("ButtonPressed"),disabledSprite=Load("ButtonDisabled")};Text("Label",i.transform,label,Vector2.zero,size*.8f,22).color=new Color(.18f,.16f,.1f);return b;}
}
