using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota4ReconClaritySetup
{
    const string ScenePath="Assets/Generated/Rota4/Rota4.unity";
    const string Folder="Assets/Generated/Rota4/Experience/Clarity";
    [MenuItem("Hangar 01/Rota4/Otomatik Kesif ve Netlik Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        string backup="Assets/Generated/Rota4/Backups/Rota4_BeforeAutoRecon.unity";
        if(!File.Exists(backup))EditorSceneManager.SaveScene(scene,backup,true);
        Configure(scene,All<SortieMission>(scene).Single());
        EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,ScenePath);
        Verify(scene);
    }
    public static void Configure(Scene scene,SortieMission mission)
    {
        if(scene.path!=ScenePath)throw new InvalidOperationException("Rota4 only.");
        Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
        foreach(var target in mission.objectives)
        {
            var child=target.landmark.Find("ReconVolume");
            GameObject g=child!=null?child.gameObject:new GameObject("ReconVolume");
            if(child==null){g.transform.SetParent(target.landmark,false);Undo.RegisterCreatedObjectUndo(g,"Recon volume");}
            var box=Add<BoxCollider>(g);box.isTrigger=true;box.size=new Vector3(60,180,60);box.center=new Vector3(0,90,0);box.enabled=true;
            var trigger=Add<Rota4KesifHedefi>(g);trigger.aircraft=mission.aircraft;target.trigger=trigger;
            if(Physics.GetIgnoreLayerCollision(g.layer,mission.aircraft.gameObject.layer))throw new Exception("Recon collision layers disabled.");
        }
        EditorUtility.SetDirty(mission);
        var hud=All<SortieHUD>(scene).Single();var canvas=hud.GetComponent<Canvas>();canvas.pixelPerfect=true;
        var scaler=hud.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scaler.matchWidthOrHeight=.5f;
        foreach(var text in hud.GetComponentsInChildren<Text>(true))
        {
            if(text.name=="PhotoControl") {text.text="OTOMATİK FOTO";text.fontSize=16;}
            if(text.name=="Controls")text.text="W/S  GAZ     OKLAR  PITCH     A/D  DÖNÜŞ     Q/E  ROLL\nHEDEF ÜZERİNDEN GEÇ: OTOMATİK FOTO     SPACE  FREN";
            text.resizeTextForBestFit=false;
        }
        hud.prompt.text="KEŞİF HEDEFİNİN ÜZERİNDEN UÇ / OTOMATİK FOTOĞRAF";
        foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Generated/Rota4/Experience/Art"}))
        {
            var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;if(importer==null)continue;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.crunchedCompression=false;
            importer.mipmapEnabled=false;importer.filterMode=FilterMode.Bilinear;importer.anisoLevel=1;importer.alphaIsTransparency=true;importer.maxTextureSize=2048;
            var pc=importer.GetPlatformTextureSettings("Standalone");pc.overridden=true;pc.maxTextureSize=2048;pc.format=TextureImporterFormat.RGBA32;pc.textureCompression=TextureImporterCompression.Uncompressed;importer.SetPlatformTextureSettings(pc);importer.SaveAndReimport();
        }
        var current=QualitySettings.renderPipeline!=null?QualitySettings.renderPipeline:GraphicsSettings.defaultRenderPipeline;
        string pipelinePath=Folder+"/Rota4SharpURP.asset";
        var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
        if(pipeline==null)
        {
            if(!(current is UniversalRenderPipelineAsset))throw new Exception("Active pipeline is not URP.");
            pipeline=UnityEngine.Object.Instantiate((UniversalRenderPipelineAsset)current);AssetDatabase.CreateAsset(pipeline,pipelinePath);
        }
        pipeline.renderScale=1.15f;pipeline.msaaSampleCount=4;pipeline.shadowDistance=180;pipeline.mainLightShadowmapResolution=4096;EditorUtility.SetDirty(pipeline);
        var quality=Add<Rota4RenderQuality>(mission.gameObject);quality.pipeline=pipeline;
        var camera=mission.view;camera.allowMSAA=true;camera.allowDynamicResolution=false;
        var data=camera.GetUniversalAdditionalCameraData();data.antialiasing=AntialiasingMode.None;data.renderPostProcessing=true;
        // No FXAA/TAA softness; 4x MSAA runs in the existing Forward+ renderer.
        foreach(var volume in All<Volume>(scene))
        {
            if(volume.sharedProfile==null)continue;
            string path=AssetDatabase.GetAssetPath(volume.sharedProfile);
            if(!path.StartsWith(Folder+"/"))
            {
                string copy=Folder+"/Volume_"+AssetDatabase.AssetPathToGUID(path)+".asset";
                if(!File.Exists(copy)&&!AssetDatabase.CopyAsset(path,copy))throw new IOException("Volume clone failed.");
                volume.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(copy);
            }
            var profile=volume.sharedProfile;
            if(!profile.TryGet<DepthOfField>(out var dof)){dof=profile.Add<DepthOfField>();AssetDatabase.AddObjectToAsset(dof,profile);}dof.active=true;dof.mode.Override(DepthOfFieldMode.Off);
            if(!profile.TryGet<MotionBlur>(out var blur)){blur=profile.Add<MotionBlur>();AssetDatabase.AddObjectToAsset(blur,profile);}blur.active=true;blur.intensity.Override(0);
            if(profile.TryGet<Bloom>(out var bloom))bloom.intensity.Override(Mathf.Min(bloom.intensity.value,.08f));
            foreach(var component in profile.components)EditorUtility.SetDirty(component);EditorUtility.SetDirty(profile);
        }
        foreach(var terrain in All<Terrain>(scene).Where(t=>t.gameObject.activeInHierarchy))
        {
            terrain.heightmapPixelError=4;
            // Only Rota4's private terrain textures: no shared earlier-week assets touched.
            foreach(var layer in terrain.terrainData.terrainLayers)
                if(layer!=null && layer.diffuseTexture!=null && AssetDatabase.GetAssetPath(layer.diffuseTexture).StartsWith("Assets/Generated/Rota4/"))
                {layer.diffuseTexture.filterMode=FilterMode.Trilinear;layer.diffuseTexture.anisoLevel=8;EditorUtility.SetDirty(layer.diffuseTexture);}
        }
        foreach(var renderer in All<Renderer>(scene).Where(r=>r.gameObject.activeInHierarchy))
        {
            var materials=renderer.sharedMaterials;bool changed=false;
            for(int i=0;i<materials.Length;i++)
            {
                var mat=materials[i];if(mat==null)continue;
                foreach(var property in mat.GetTexturePropertyNames())
                {
                    var tex=mat.GetTexture(property) as Texture2D;if(tex==null)continue;
                    string path=AssetDatabase.GetAssetPath(tex);if(!path.StartsWith("Assets/"))continue;
                    if(!path.StartsWith("Assets/Generated/Rota4/"))
                    {
                        string texturePath=Folder+"/Texture_"+AssetDatabase.AssetPathToGUID(path)+".asset";
                        var clone=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                        if(clone==null){clone=UnityEngine.Object.Instantiate(tex);AssetDatabase.CreateAsset(clone,texturePath);}tex=clone;
                        string matPath=AssetDatabase.GetAssetPath(mat);
                        if(!matPath.StartsWith("Assets/Generated/Rota4/"))
                        {
                            string copy=Folder+"/Material_"+AssetDatabase.AssetPathToGUID(matPath)+".mat";
                            var local=AssetDatabase.LoadAssetAtPath<Material>(copy);if(local==null){local=UnityEngine.Object.Instantiate(mat);AssetDatabase.CreateAsset(local,copy);}mat=local;materials[i]=mat;changed=true;
                        }
                        mat.SetTexture(property,tex);EditorUtility.SetDirty(mat);
                    }
                    tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=8;EditorUtility.SetDirty(tex);
                }
            }
            if(changed)renderer.sharedMaterials=materials;
        }
    }
    static void Verify(Scene scene)
    {
        var m=All<SortieMission>(scene).Single();
        if(m.objectives.Length!=3||All<Rota4KesifHedefi>(scene).Length!=3)throw new Exception("Trigger count invalid.");
        if(m.aircraft.GetComponent<Rigidbody>()==null||!m.aircraft.GetComponentsInChildren<Collider>().Any(c=>!c.isTrigger&&c.enabled))throw new Exception("Aircraft trigger physics missing.");
        foreach(var o in m.objectives)if(o.trigger==null||!o.trigger.GetComponent<BoxCollider>().isTrigger||o.trigger.aircraft!=m.aircraft)throw new Exception("Trigger reference invalid.");
        var q=All<Rota4RenderQuality>(scene).Single();if(q.pipeline.renderScale!=1.15f||q.pipeline.msaaSampleCount!=4)throw new Exception("Quality settings invalid.");
        if(All<Text>(scene).Any(t=>t.gameObject.activeInHierarchy&&(t.text.Contains("F / FOTO")||t.text.Contains("F  FOTOGRAF"))))throw new Exception("Old F hint remains.");
        File.WriteAllText("Rota4Checks/recon-scene.txt","PASS: three 60x180x60 trigger volumes, aircraft Rigidbody/colliders, target/event refs, private URP 1.15 / MSAA4, no F hints; no whole-scene rebuild.");
    }
    [MenuItem("Hangar 01/Rota4/Otomatik Kesif Mantigini Dogrula")]
    public static void Test()
    {
        var scene=EditorSceneManager.OpenPreviewScene(ScenePath);SortieMission m=null;
        try
        {
            m=All<SortieMission>(scene).Single();Call(m,"Awake");Call(m,"OnEnable");
            var collider=m.aircraft.GetComponentsInChildren<Collider>().First(c=>!c.isTrigger);
            var other=new GameObject("ForeignCollider");SceneManager.MoveGameObjectToScene(other,scene);var foreign=other.AddComponent<BoxCollider>();
            for(int i=0;i<m.objectives.Length;i++)
            {
                var trigger=m.objectives[i].trigger;Call(trigger,"Awake");Call(trigger,"OnTriggerEnter",foreign);
                if(trigger.Alindi)throw new Exception("Non-player photographed target.");
                Call(trigger,"OnTriggerEnter",collider);Call(trigger,"OnTriggerEnter",collider);
                if(m.Score!=(i+1)*100||m.Completed!=i+1||!trigger.Alindi||trigger.GetComponent<BoxCollider>().enabled)throw new Exception("Trigger/event/once scoring failed.");
            }
            if(!m.Returning||!m.Feedback.Contains("+100"))throw new Exception("Return/feedback missing.");
            Call(m,"CompleteSortie");if(m.Score!=300+m.landingBonus+m.noDamageBonus||!m.Finished)throw new Exception("Success flow changed.");
        }
        finally{if(m!=null)Call(m,"OnDisable");EditorSceneManager.ClosePreviewScene(scene);}
        scene=EditorSceneManager.OpenPreviewScene(ScenePath);
        try
        {
            var fresh=All<SortieMission>(scene).Single();if(fresh.Score!=0||fresh.objectives.Any(t=>t.photographed||t.trigger.Alindi||!t.trigger.GetComponent<BoxCollider>().enabled))throw new Exception("Reset state invalid.");
        }finally{EditorSceneManager.ClosePreviewScene(scene);}
        Rota4CrashSetup.Test();
        File.WriteAllText("Rota4Checks/recon-tests.txt","PASS: actual OnTriggerEnter methods with aircraft child collider => 100 points each, duplicate/foreign collider ignored, event HUD feedback, return and configured bonus success, fresh reset. Existing crash tests pass. Editor method tests; NOT a Play/physics-overlap test.");
    }
    static void Call(object o,string name,params object[] args)=>o.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,args);
    static T Add<T>(GameObject g)where T:Component{var c=g.GetComponent<T>();if(c==null)c=Undo.AddComponent<T>(g);return c;}
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();

}
