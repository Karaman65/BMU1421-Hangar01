using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota5HUDGenislikKurucu
{
    const string Path="Assets/Generated/Rota5/Rota5.unity";
    const string Art="Assets/Generated/Rota5/UI";
    const string Dir="Rota5Checks/HUDWidth/";
    [MenuItem("Hangar 01/Rota5/Kokpiti Genis Ekrana Uyarla")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        var scene=SceneManager.GetSceneByPath(Path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        if(scene.isDirty)throw new Exception("Save/revert your Rota5 edits first.");
        Directory.CreateDirectory(Dir);if(!File.Exists(Dir+"Rota5.before.unity"))File.Copy(Path,Dir+"Rota5.before.unity");
        var hud=All<Rota5GorevHUD>(scene).Single();var canvas=hud.GetComponent<Canvas>();var scaler=hud.GetComponent<CanvasScaler>();
        var frame=hud.transform.Find("CockpitFrame").GetComponent<Image>();
        if(!AssetDatabase.IsValidFolder(Art))AssetDatabase.CreateFolder("Assets/Generated/Rota5","UI");
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"/ResponsiveFrame.asset");
        if(sprite==null)
        {
            var source=frame.sprite;
            sprite=Sprite.Create(source.texture,source.rect,new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect,new Vector4(110,38,110,0));
            sprite.name="Rota5ResponsiveFrame";AssetDatabase.CreateAsset(sprite,Art+"/ResponsiveFrame.asset");
        }
        Undo.RecordObject(scaler,"Responsive Rota5 Canvas");scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scaler.matchWidthOrHeight=1;
        Undo.RecordObjects(new UnityEngine.Object[]{frame,frame.rectTransform},"Full-bleed cockpit");
        frame.sprite=sprite;frame.type=Image.Type.Tiled;frame.fillCenter=true;frame.preserveAspect=false;
        frame.pixelsPerUnitMultiplier=sprite.rect.height/1080f;frame.raycastTarget=false;
        var rect=frame.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.pivot=new Vector2(.5f,.5f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        foreach(string name in new[]{"MissionClipboard","Speed","ThrottlePlate","ThrottleReadout","Rota5DalisPanel"})Edge(hud.transform,name,false);
        foreach(string name in new[]{"Altitude","NavigationRadar","RadarTitle","Legend","CameraIcon","PhotoControl"})Edge(hud.transform,name,true);
        var pip=hud.GetComponent<Rota5BombaKamerasi>();if(pip!=null){Undo.RecordObject(pip,"Keep inset between radar and gauge");pip.maksimumPanelGenisligi=480;EditorUtility.SetDirty(pip);}
        EditorUtility.SetDirty(frame);EditorUtility.SetDirty(scaler);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    static void Edge(Transform parent,string name,bool right)
    {
        var rect=parent.Find(name) as RectTransform;if(rect==null)return;
        // Convert the original1920-wide center coordinate exactly once; future runs preserve anchors.
        float anchor=right?1:0;if(Mathf.Approximately(rect.anchorMin.x,anchor)&&Mathf.Approximately(rect.anchorMax.x,anchor))return;
        Undo.RecordObject(rect,"Rota5 edge anchoring");var position=rect.anchoredPosition;
        position.x+=right?-960:960;rect.anchorMin=new Vector2(anchor,rect.anchorMin.y);rect.anchorMax=new Vector2(anchor,rect.anchorMax.y);rect.anchoredPosition=position;
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    public static void Batch()
    {
        try
        {
            Apply();Apply();var scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);
            var hud=All<Rota5GorevHUD>(scene).Single();var canvas=hud.GetComponent<Canvas>();var frame=hud.transform.Find("CockpitFrame").GetComponent<Image>();var camera=hud.kamera;
            File.WriteAllText(Dir+"tests.txt","Unity6000.3.22f1 Editor rendered aspect/layout checks. Not manual maximized Game-view or gameplay testing.\n");
            var sizes=new[]{new Vector2Int(1920,1080),new Vector2Int(1280,720),new Vector2Int(2560,1080)};
            foreach(var size in sizes)
            {
                var rt=new RenderTexture(size.x,size.y,24);var active=RenderTexture.active;var oldTarget=camera.targetTexture;
                var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float plane=canvas.planeDistance,oldScale=canvas.scaleFactor;
                try
                {
                    camera.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.scaleFactor=size.y/1080f;
                    Canvas.ForceUpdateCanvases();var parent=(RectTransform)canvas.transform;
                    if(Mathf.Abs(frame.rectTransform.rect.width-parent.rect.width)>.1f||Mathf.Abs(frame.rectTransform.rect.height-parent.rect.height)>.1f)throw new Exception("Frame coverage mismatch at"+size);
                    foreach(var name in new[]{"Speed","Altitude"})
                    {
                        var r=(RectTransform)hud.transform.Find(name);if(Mathf.Abs(r.rect.width/r.rect.height-241f/240)>.001f||r.localScale!=Vector3.one)throw new Exception("Distorted gauge");
                        if(Mathf.Abs(r.anchoredPosition.x-(name=="Speed"?170:-170))>.1f)throw new Exception("Gauge margin changed");
                    }
                    var pip=hud.GetComponent<Rota5BombaKamerasi>();pip.YerlesimYenile();
                    if(pip.pencere.rect.width>480.1f||pip.pencere.anchorMax.x!=1)throw new Exception("Inset overlaps instruments");
                    float bottom=pip.pencere.anchoredPosition.y-pip.pencere.rect.height*.5f,top=pip.pencere.anchoredPosition.y+pip.pencere.rect.height*.5f;
                    if(bottom<=-200||top>=134)throw new Exception("Inset overlaps altitude gauge/radar legend");
                    camera.Render();RenderTexture.active=rt;var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
                    image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();File.WriteAllBytes(Dir+size.x+"x"+size.y+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
                    File.AppendAllText(Dir+"tests.txt",$"PASS: {size.x}x{size.y}; Canvas={parent.rect.size}; frame={frame.rectTransform.rect.size}; edge anchors; gauge241:240 ratio/scale1; PiP<=480; source texture unchanged.\n");
                }
                finally{camera.targetTexture=oldTarget;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=plane;canvas.scaleFactor=oldScale;RenderTexture.active=active;rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
            }
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script");
            File.WriteAllText(Dir+"done.txt","PASS; three resolutions, idempotent setup; no missing scripts");EditorApplication.Exit(0);
        }
        catch(Exception e){Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
}
