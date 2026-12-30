using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class Rota4ExperienceBuilder
{
    const string Root = "Assets/Generated/Rota4/Experience";
    const string ScenePath = "Assets/Generated/Rota4/Rota4.unity";
    const string Source = "Assets/Generated/FlightGame/FlightGame.unity";
    static Font font;
    static Scene scene;
    static readonly Color Ink = new Color(.17f,.2f,.17f);
    static readonly Color Cream = new Color(.94f,.87f,.65f);

    [MenuItem("Hangar 01/Rota4/Week 4 Kokpit ve Sortie Kur")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Root + "/Art"); Directory.CreateDirectory(Root + "/Terrain");
        Directory.CreateDirectory("Assets/Generated/Rota4/Backups"); AssetDatabase.Refresh();
        scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        // Preserve the original course exercise once, including any unsaved changes.
        string backup = "Assets/Generated/Rota4/Backups/Rota4_Stage1.unity";
        if (!File.Exists(backup)) EditorSceneManager.SaveScene(scene, backup, true);
        bool first = Find("Week4Experience") == null;
        if (first)
        {
            var source = SceneManager.GetSceneByPath(Source);
            bool opened = !source.IsValid() || !source.isLoaded;
            if (opened) source = EditorSceneManager.OpenScene(Source, OpenSceneMode.Additive);
            if (!EditorSceneManager.CloseScene(scene, true)) throw new IOException("Cannot unload Rota4 before copying.");
            // Save a copy through Unity; never edit scene YAML or save the source scene.
            if (!EditorSceneManager.SaveScene(source, ScenePath, true)) throw new IOException("Cannot copy FlightGame.");
            if (opened) EditorSceneManager.CloseScene(source, true);
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        }
        SceneManager.SetActiveScene(scene);
        // Play must run only the generated scene, not a second loaded FlightGame aircraft.
        // Preserve any unsaved open-scene work in a separate copy before unloading it.
        for(int index=SceneManager.sceneCount-1;index>=0;index--)
        {
            var other=SceneManager.GetSceneAt(index);if(other==scene)continue;
            if(other.isDirty && !EditorSceneManager.SaveScene(other,"Assets/Generated/Rota4/Backups/"+other.name+"_OpenSession.unity",true))
                throw new IOException("Cannot preserve unsaved scene "+other.name);
            if(!EditorSceneManager.CloseScene(other,true))throw new IOException("Cannot isolate Rota4 from "+other.name);
        }
        var root = Node("Week4Experience", null);
        var plane = Find("Nu_D36"); var cameraObject = Find("Main Camera"); var runway = Find("Runway"); var gun = Find("Ucaksavar");
        if (!plane || !cameraObject || !runway || !gun) throw new InvalidOperationException("FlightGame source objects missing.");
        foreach (var b in plane.GetComponents<Behaviour>())
            if (b is UcusKontrol || b is UcakKontrol || b is HedefeGit || b is KolayUcusKontrol || b is UnityEngine.InputSystem.PlayerInput) b.enabled = false;
        var flight = Rota4DescentSetup.Configure(plane);
        var rb = Add<Rigidbody>(plane); rb.isKinematic = false; rb.useGravity = true; rb.interpolation = RigidbodyInterpolation.Interpolate; rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        foreach (var b in cameraObject.GetComponents<Behaviour>()) if (b is TakipKamerasi || b is TakipKamerasiStabil) b.enabled = false;
        cameraObject.transform.SetParent(null, true);
        var follow = Add<UcakTakipKamerasi>(cameraObject); follow.enabled = true; follow.HedefAta(plane.transform);
        var cam = Add<Camera>(cameraObject); cam.fieldOfView = 65; cam.farClipPlane = 5000; cam.nearClipPlane = .1f;
        foreach (var canvas in All<Canvas>()) if (canvas.transform.root != root.transform) canvas.gameObject.SetActive(false);
        foreach (var terrain in All<Terrain>()) if (!terrain.transform.IsChildOf(root.transform)) terrain.gameObject.SetActive(false);
        foreach (var manager in All<SonsuzAraziYoneticisi>()) manager.gameObject.SetActive(false);
        Vector3 forward = runway.transform.forward; forward.y = 0; forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        var terrainNew = Landscape(root.transform, runway.transform.position);
        Vector3 start = runway.transform.position - forward * 125;
        var asphalt = runway.GetComponentsInChildren<Collider>().FirstOrDefault(c => c.enabled && !c.isTrigger);
        float surface = asphalt != null ? asphalt.bounds.max.y : .2f;
        start.y = surface + .015f;
        plane.transform.SetPositionAndRotation(start, Quaternion.LookRotation(forward));
        cameraObject.transform.position = start - forward * 13 + Vector3.up * 4.5f;
        cameraObject.transform.rotation = Quaternion.LookRotation(start + forward * 2 + Vector3.up - cameraObject.transform.position,Vector3.up);
        Physics.SyncTransforms();
        Vector3 gunPos = start + forward * 220 + right * 45;
        float offset = gun.transform.position.y - gun.GetComponentsInChildren<Renderer>().Min(r => r.bounds.min.y);
        if (!Physics.Raycast(new Vector3(gunPos.x,1000,gunPos.z),Vector3.down,out var ground,2000,~0,QueryTriggerInteraction.Ignore)) throw new Exception("Radar ground ray missed.");
        gunPos.y = ground.point.y + offset;
        gun.transform.position = gunPos;
        var aim = start + forward * 100 - gunPos; aim.y = 0;
        gun.transform.rotation = Quaternion.LookRotation(aim.normalized);
        var radar = Add<Radar>(gun); radar.hedef = plane.transform; radar.enabled = true;
        // Keep the existing Radar algorithm and its actual scene settings.
        Atmosphere(cam);
        var mission = Add<SortieMission>(root); mission.aircraft = flight; mission.view = cam; mission.radar = radar; mission.runway = runway.transform;
        var props = Node("CoastalLandmarks", root.transform);
        mission.objectives = new[] {
            Landmark(props.transform,"01 / DENIZ FENERI",start+forward*390-right*190,0,terrainNew),
            Landmark(props.transform,"02 / IKMal DEPOSU",start+forward*720+right*230,1,terrainNew),
            Landmark(props.transform,"03 / TELSIZ ISTASYONU",start+forward*1100-right*80,2,terrainNew)
        };
        Airfield(props.transform,runway.transform,terrainNew);
        Hud(root.transform,mission);
        var events = All<EventSystem>().FirstOrDefault();
        if (events == null) events = Add<EventSystem>(Node("Week4EventSystem",root.transform));
        events.gameObject.SetActive(true);
        var input = Add<InputSystemUIInputModule>(events.gameObject); if (input.actionsAsset == null) input.AssignDefaultActions();
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(s => s.path == ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath,true));
        foreach (var s in scenes.Where(s => s.path == ScenePath)) s.enabled = true;
        EditorBuildSettings.scenes = scenes.ToArray();
        var profile = BuildProfile.GetActiveBuildProfile();
        if (profile != null && profile.overrideGlobalScenes) { var list = profile.scenes.ToList(); if (!list.Any(s=>s.path==ScenePath)) list.Add(new EditorBuildSettingsScene(ScenePath,true)); foreach(var s in list.Where(s=>s.path==ScenePath)) s.enabled=true; profile.scenes=list.ToArray(); EditorUtility.SetDirty(profile); }
        Rota4CrashSetup.Configure(scene, mission);
        Rota4ReconClaritySetup.Configure(scene, mission);
        EditorSceneManager.MarkSceneDirty(scene); AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene,ScenePath);
        Validate();
        Debug.Log("Week 4 Rota4 saved. No Play test executed. W/S throttle, arrows pitch, A/D banked turn, Q/E roll, F photo, Space brake.");
    }

    static Terrain Landscape(Transform parent,Vector3 center)
    {
        string path=Root+"/Terrain/CoastalIsland.asset";
        var data=AssetDatabase.LoadAssetAtPath<TerrainData>(path);
        if(data==null) {data=new TerrainData();AssetDatabase.CreateAsset(data,path);}
        data.heightmapResolution=513; data.size=new Vector3(8000,300,8000);
        float[,] heights=new float[513,513];
        for(int z=0;z<513;z++) for(int x=0;x<513;x++)
        {
            float wx=(x/512f-.5f)*8000, wz=(z/512f-.5f)*8000;
            float coast=wx+560+220*Mathf.Sin(wz/630f);
            float land=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-160,420,coast));
            float inland=Mathf.SmoothStep(0,1,Mathf.InverseLerp(400,1700,new Vector2(wx,wz).magnitude));
            float noise=.7f*Mathf.PerlinNoise(wx/950+20,wz/950+50)+.3f*Mathf.PerlinNoise(wx/360+50,wz/360+20);
            float height=Mathf.Lerp(-18,3+inland*(25+190*noise),land);
            float flat=Mathf.SmoothStep(0,1,Mathf.InverseLerp(330,540,new Vector2(wx,wz).magnitude));
            height=Mathf.Lerp(0,height,flat);
            float islandEdge=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(2700,3750,new Vector2(wx*.8f,wz).magnitude));
            height=Mathf.Lerp(-30,height,islandEdge);
            heights[z,x]=(height+40)/300f;
        }
        data.SetHeights(0,0,heights);
        var layers=new[]{Layer("Grass",new Color(.39f,.41f,.25f)),Layer("Sand",new Color(.66f,.59f,.40f)),Layer("Rock",new Color(.36f,.37f,.31f))};
        data.terrainLayers=layers; data.alphamapResolution=256;
        var weights=new float[256,256,3];
        for(int z=0;z<256;z++)for(int x=0;x<256;x++)
        {
            float h=data.GetInterpolatedHeight(x/255f,z/255f)-40;
            float sand=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-2,-.2f,h)), rock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(40,170,h))*.65f;
            sand=Mathf.Clamp01(sand); rock=Mathf.Clamp01(rock)*(1-sand);
            weights[z,x,0]=1-sand-rock;weights[z,x,1]=sand;weights[z,x,2]=rock;
        }
        data.SetAlphamaps(0,0,weights);
        var obj=Node("CoastalTerrain",parent); var terrain=Add<Terrain>(obj); var collider=Add<TerrainCollider>(obj);
        terrain.terrainData=data;collider.terrainData=data;
        terrain.materialTemplate=Material("CoastalTerrain","Universal Render Pipeline/Terrain/Lit",Color.white);
        terrain.heightmapPixelError=8;terrain.drawInstanced=true;
        obj.transform.position=new Vector3(center.x-4000,-40,center.z-4000);
        var sea=Primitive("Sea",PrimitiveType.Plane,parent,new Vector3(center.x,-2.5f,center.z),new Vector3(3500,1,3500),Material("Sea","Universal Render Pipeline/Lit",new Color(.12f,.34f,.39f),.72f));
        var seaCollider=sea.GetComponent<Collider>();if(seaCollider!=null) UnityEngine.Object.DestroyImmediate(seaCollider);
        EditorUtility.SetDirty(data);return terrain;
    }
    static TerrainLayer Layer(string name,Color color)
    {
        string p=Root+"/Terrain/"+name+".terrainlayer"; var layer=AssetDatabase.LoadAssetAtPath<TerrainLayer>(p);
        if(layer==null){layer=new TerrainLayer();AssetDatabase.CreateAsset(layer,p);}
        string texturePath=Root+"/Terrain/"+name+".asset";var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if(texture==null){texture=new Texture2D(64,64,TextureFormat.RGB24,true);AssetDatabase.CreateAsset(texture,texturePath);}
        Color[] pixels=new Color[4096];for(int i=0;i<pixels.Length;i++)pixels[i]=color*Mathf.Lerp(.96f,1.04f,Mathf.PerlinNoise(i%64*.17f,i/64*.17f));
        texture.SetPixels(pixels);texture.Apply();texture.wrapMode=TextureWrapMode.Repeat;
        layer.diffuseTexture=texture;layer.tileSize=new Vector2(35,35);layer.smoothness=.04f;EditorUtility.SetDirty(texture);EditorUtility.SetDirty(layer);return layer;
    }
    static SortieMission.Objective Landmark(Transform parent,string title,Vector3 position,int type,Terrain terrain)
    {
        var node=Node("Objective_"+type,parent);position.y=terrain.SampleHeight(position)+terrain.transform.position.y;node.transform.position=position;
        var stone=Material("Stone","Universal Render Pipeline/Lit",new Color(.72f,.68f,.52f));var red=Material("Oxide","Universal Render Pipeline/Lit",new Color(.45f,.18f,.12f));var dark=Material("Hangar","Universal Render Pipeline/Lit",new Color(.25f,.3f,.26f));
        if(type==0){Primitive("Tower",PrimitiveType.Cylinder,node.transform,new Vector3(0,10,0),new Vector3(7,10,7),stone,true);Primitive("Band",PrimitiveType.Cylinder,node.transform,new Vector3(0,14,0),new Vector3(7.1f,1,7.1f),red,true);Primitive("Lantern",PrimitiveType.Cylinder,node.transform,new Vector3(0,22,0),new Vector3(9,2,9),dark,true);Primitive("Roof",PrimitiveType.Sphere,node.transform,new Vector3(0,24,0),new Vector3(10,2,10),red,true);}
        else if(type==1){for(int i=0;i<3;i++){Primitive("Depot"+i,PrimitiveType.Cube,node.transform,new Vector3(i*16-16,4,0),new Vector3(13,8,20),dark,true);Primitive("Roof"+i,PrimitiveType.Cube,node.transform,new Vector3(i*16-16,8.1f,0),new Vector3(14,.5f,22),red,true);}}
        else {Primitive("Station",PrimitiveType.Cube,node.transform,new Vector3(0,3,0),new Vector3(16,6,12),stone,true);Primitive("Mast",PrimitiveType.Cylinder,node.transform,new Vector3(0,18,0),new Vector3(.7f,18,.7f),dark,true);for(int i=0;i<3;i++)Primitive("Antenna"+i,PrimitiveType.Cube,node.transform,new Vector3(0,24+i*4,0),new Vector3(10-i*2,.25f,.25f),dark,true);}
        return new SortieMission.Objective{title=title,landmark=node.transform,aimOffset=Vector3.up*(type==0?22:type==1?6:24)};
    }
    static void Airfield(Transform parent,Transform runway,Terrain terrain)
    {
        var hangar=Material("Hangar","Universal Render Pipeline/Lit",new Color(.25f,.3f,.26f));var cream=Material("Stone","Universal Render Pipeline/Lit",new Color(.72f,.68f,.52f));
        for(int i=0;i<3;i++){Vector3 p=runway.position+runway.right*55+runway.forward*(i*40-60);p.y=terrain.SampleHeight(p)+terrain.transform.position.y+5;Primitive("AirfieldHangar"+i,PrimitiveType.Cube,parent,p,new Vector3(24,10,28),hangar);Primitive("HangarDoor"+i,PrimitiveType.Cube,parent,p-runway.right*12.1f,new Vector3(.2f,7,19),cream);}
        var treeMat=Material("Pines","Universal Render Pipeline/Lit",new Color(.2f,.29f,.17f));
        for(int i=0;i<100;i++){float angle=i*2.399963f;float radius=190+(i%17)*24;Vector3 p=runway.position+new Vector3(Mathf.Cos(angle)*radius,0,Mathf.Sin(angle)*radius); if(Mathf.Abs(p.x-runway.position.x)<40)continue;p.y=terrain.SampleHeight(p)+terrain.transform.position.y;if(p.y<1)continue;Primitive("Tree"+i,PrimitiveType.Capsule,parent,p+Vector3.up*5,new Vector3(5,7,5),treeMat);}
        var pole=Primitive("WindsockPole",PrimitiveType.Cylinder,parent,runway.position+runway.right*20+Vector3.up*4,new Vector3(.2f,4,.2f),cream);
        var sock=Primitive("Windsock",PrimitiveType.Cylinder,parent,pole.transform.position+Vector3.up*4+runway.forward*1.5f,new Vector3(.8f,1.5f,.8f),Material("Oxide","Universal Render Pipeline/Lit",new Color(.45f,.18f,.12f)));sock.transform.rotation=Quaternion.Euler(80,0,0);
    }
    static void Atmosphere(Camera camera)
    {
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.00045f;RenderSettings.fogColor=new Color(.63f,.73f,.73f);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.62f,.7f,.75f);RenderSettings.ambientEquatorColor=new Color(.53f,.53f,.42f);RenderSettings.ambientGroundColor=new Color(.25f,.28f,.25f);
        var light=All<Light>().FirstOrDefault(l=>l.type==LightType.Directional);
        if(light!=null){light.transform.rotation=Quaternion.Euler(32,-38,0);light.color=new Color(1,.87f,.67f);light.intensity=1.5f;light.shadows=LightShadows.Soft;RenderSettings.sun=light;}
        var sky=Material("Sky","Skybox/Procedural",Color.white);sky.SetColor("_SkyTint",new Color(.52f,.63f,.72f));sky.SetFloat("_AtmosphereThickness",1.1f);sky.SetFloat("_Exposure",1.05f);RenderSettings.skybox=sky;
    }
    static void Hud(Transform parent,SortieMission mission)
    {
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var go=Node("Week4Cockpit",parent,true);var canvas=Add<Canvas>(go);canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=50;
        var scaler=Add<CanvasScaler>(go);scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;Add<GraphicRaycaster>(go);
        var hud=Add<SortieHUD>(go);hud.mission=mission;
        var frame=Sprite("Frame","01_Cockpit_Frame.png",new RectInt(0,0,380,213),true);
        var dial=Sprite("Dial","02_Gauge_Face.png",new RectInt(0,0,380,378),true);
        var needle=Sprite("Needle","03_Gauge_Needle.png",new RectInt(0,0,380,380),true);
        var plate=Sprite("ThrottlePlate","04_Throttle_Plate.png",new RectInt(0,56,113,464),true);
        var knob=Sprite("ThrottleKnob","05_Throttle_Knob.png",new RectInt(0,0,380,422),true);
        var compass=Sprite("Compass","06_Compass_Strip.png",new RectInt(0,55,380,28),false);
        var bracket=Sprite("Target","07_Target_Markers_Atlas.png",new RectInt(40,8,159,147),true);
        var camera=Sprite("CameraIcon","07_Target_Markers_Atlas.png",new RectInt(220,158,120,90),true);
        var arrow=Sprite("Arrow","07_Target_Markers_Atlas.png",new RectInt(76,160,102,90),true);
        var label=Sprite("Label","07_Target_Markers_Atlas.png",new RectInt(14,250,356,120),true);
        var paper=Sprite("Clipboard","09_Score_Sheet.png",new RectInt(0,0,380,474),true);
        var normal=Sprite("ButtonNormal","08_Button_States_Atlas.png",new RectInt(24,64,231,78),true);
        var hover=Sprite("ButtonHover","08_Button_States_Atlas.png",new RectInt(24,162,231,80),true);
        var pressed=Sprite("ButtonPressed","08_Button_States_Atlas.png",new RectInt(24,264,231,80),true);
        var disabled=Sprite("ButtonDisabled","08_Button_States_Atlas.png",new RectInt(24,367,231,80),true);
        Img("CockpitFrame",go.transform,frame,Vector2.zero,new Vector2(1920,1080));
        var board=Img("MissionClipboard",go.transform,paper,new Vector2(-741,287),new Vector2(298,372));
        Txt("Title",board.transform,"ILK SORTIE / 04",new Vector2(0,89),new Vector2(230,35),20,Ink);
        hud.missionText=Txt("Progress",board.transform,"0 / 3 KESIF\nILK SORTIE",new Vector2(5,22),new Vector2(220,70),20,Ink);
        Txt("ScoreLabel",board.transform,"PUAN",new Vector2(-60,-54),new Vector2(95,26),15,Ink);
        Txt("TimeLabel",board.transform,"SURE",new Vector2(-60,-98),new Vector2(95,26),15,Ink);
        hud.scoreText=Txt("Score",board.transform,"0000",new Vector2(57,-54),new Vector2(95,26),21,Ink);
        hud.timerText=Txt("Time",board.transform,"00:00",new Vector2(57,-98),new Vector2(95,26),21,Ink);
        Gauge(go.transform,"Speed",new Vector2(-790,-286),dial,needle,"HIZ",out hud.speedNeedle,out hud.speedText);
        Gauge(go.transform,"Altitude",new Vector2(790,-320),dial,needle,"IRTIFA",out hud.altitudeNeedle,out hud.altitudeText);
        var throttle=Img("ThrottlePlate",go.transform,plate,new Vector2(-538,-334),new Vector2(54,222));
        hud.throttleKnob=Img("ThrottleKnob",throttle.transform,knob,new Vector2(0,-60),new Vector2(61,68)).rectTransform;
        hud.throttleText=Txt("ThrottleReadout",go.transform,"GAZ 0%",new Vector2(-534,-478),new Vector2(180,25),18,Cream);
        var compassWindow=Img("CompassWindow",go.transform,label,new Vector2(0,465),new Vector2(730,73));
        var mask=Node("TapeMask",compassWindow.transform,true);Rect(mask,new Vector2(0,-6),new Vector2(635,40));Add<RectMask2D>(mask);
        var tape=Node("Tape",mask.transform,true);Rect(tape,Vector2.zero,new Vector2(2160,40));hud.compassTape=(RectTransform)tape.transform;
        for(int repeat=-1;repeat<=1;repeat++)
            Img("Strip"+repeat,tape.transform,compass,new Vector2(repeat*720,0),new Vector2(720,32)).transform.SetAsFirstSibling();
        for(int repeat=-1;repeat<=1;repeat++)
        {
            for(int tick=0;tick<12;tick++) {int deg=tick*30;string text=deg==0?"N":deg==90?"E":deg==180?"S":deg==270?"W":deg.ToString();Txt("Tick"+repeat+"_"+tick,tape.transform,text,new Vector2(repeat*720+tick*60,-1),new Vector2(45,24),15,Ink);}
        }
        hud.headingText=Txt("Heading",go.transform,"000Â°",new Vector2(0,407),new Vector2(95,33),22,Cream);
        Txt("Pointer",compassWindow.transform,"â–¼",new Vector2(0,18),new Vector2(30,24),22,Ink);
        Img("CameraIcon",go.transform,camera,new Vector2(598,454),new Vector2(57,43));
        Txt("PhotoControl",go.transform,"OTOMATİK FOTO",new Vector2(686,454),new Vector2(120,32),19,Cream);
        hud.warning=Txt("RadarWarning",go.transform,"RADAR TESPITI\n<size=17>UCAKSAVAR SENI GORUYOR</size>",new Vector2(0,325),new Vector2(530,75),29,new Color(1,.4f,.27f));hud.warning.gameObject.SetActive(false);
        hud.prompt=Txt("Instruction",go.transform,"W / SHIFT: GAZ  |  ASAGI OK: KALKIS",new Vector2(0,-335),new Vector2(820,46),19,Cream);
        var promptShadow=Add<Outline>(hud.prompt.gameObject);promptShadow.effectColor=new Color(0,0,0,.75f);promptShadow.effectDistance=new Vector2(1,-1);
        Txt("Controls",go.transform,"W/S  GAZ     OKLAR  PITCH     A/D  DONUS     Q/E  ROLL\nOTOMATİK FOTO     SPACE  FREN     SHIFT  HIZLI GAZ",new Vector2(0,-470),new Vector2(870,64),17,Cream);
        hud.markers=new RectTransform[mission.objectives.Length];hud.markerLabels=new Text[mission.objectives.Length];hud.markerImages=new Image[mission.objectives.Length];
        for(int i=0;i<hud.markers.Length;i++)
        {
            var m=Img("TargetMarker"+i,go.transform,bracket,Vector2.zero,new Vector2(74,70));hud.markers[i]=m.rectTransform;hud.markerImages[i]=m;
            hud.markerLabels[i]=Txt("Caption",m.transform,mission.objectives[i].title,new Vector2(0,-56),new Vector2(240,42),16,Cream);
            var outline=Add<Outline>(hud.markerLabels[i].gameObject);outline.effectColor=new Color(0,0,0,.8f);outline.effectDistance=Vector2.one;
        }
        var bm=Img("BaseMarker",go.transform,arrow,Vector2.zero,new Vector2(55,50));hud.baseMarker=bm.rectTransform;hud.baseLabel=Txt("Caption",bm.transform,"US",new Vector2(0,-44),new Vector2(170,42),16,Cream);bm.gameObject.SetActive(false);
        // Independent plan-view widget; it does not evaluate radar detection.
        var radar=Img("NavigationRadar",go.transform,dial,new Vector2(795,279),new Vector2(174,174));radar.color=new Color(.45f,.55f,.43f,.95f);
        Txt("RadarTitle",go.transform,"SEYRUSEFER / 600 m",new Vector2(795,171),new Vector2(230,28),15,Cream);
        Txt("Legend",go.transform,"â—† TEHDIT   â€¢ US",new Vector2(795,145),new Vector2(230,22),13,Cream);
        Txt("Player",radar.transform,"â–²",Vector2.zero,new Vector2(20,20),18,Cream);
        var gunDot=Img("GunBlip",radar.transform,null,Vector2.zero,new Vector2(8,8));gunDot.color=new Color(1,.35f,.2f);hud.radarGun=gunDot.rectTransform;
        var baseDot=Img("BaseBlip",radar.transform,null,Vector2.zero,new Vector2(6,6));baseDot.color=new Color(.65f,1,.8f);hud.radarBase=baseDot.rectTransform;
        var oldGun=radar.transform.Find("Gun");if(oldGun!=null)oldGun.gameObject.SetActive(false);
        var oldBase=radar.transform.Find("Base");if(oldBase!=null)oldBase.gameObject.SetActive(false);
        hud.flash=Img("PhotoFlash",go.transform,null,Vector2.zero,new Vector2(1920,1080));hud.flash.color=Color.clear;
        var complete=Img("SortieComplete",go.transform,paper,Vector2.zero,new Vector2(475,595));hud.completePanel=complete.gameObject;
        hud.completeText=Txt("Results",complete.transform,"SORTIE TAMAM",new Vector2(0,12),new Vector2(370,365),28,Ink);
        var buttonImage=Img("Restart",complete.transform,normal,new Vector2(0,-194),new Vector2(258,85));buttonImage.raycastTarget=true;
        var button=Add<Button>(buttonImage.gameObject);button.targetGraphic=buttonImage;button.transition=Selectable.Transition.SpriteSwap;button.spriteState=new SpriteState{highlightedSprite=hover,pressedSprite=pressed,disabledSprite=disabled,selectedSprite=hover};
        button.onClick=new Button.ButtonClickedEvent();UnityEventTools.AddPersistentListener(button.onClick,mission.Restart);
        Txt("Caption",buttonImage.transform,"YENI SORTIE",Vector2.zero,new Vector2(210,40),22,Ink);
        complete.gameObject.SetActive(false);hud.RefreshDisplay();
    }
    static void Gauge(Transform parent,string name,Vector2 pos,Sprite face,Sprite needle,string title,out RectTransform pointer,out Text value)
    {
        var image=Img(name,parent,face,pos,new Vector2(241,240));
        Txt("Title",image.transform,title,new Vector2(0,44),new Vector2(150,30),18,Ink);
        value=Txt("Readout",image.transform,"000",new Vector2(0,-49),new Vector2(120,55),23,Ink);
        pointer=Img("Needle",image.transform,needle,Vector2.zero,new Vector2(220,220)).rectTransform;
    }
    // Import preprocessing creates transparent sprite assets; untouched RGB sources remain available.
    // Near-background colour removal is limited to the supplied flat key colour, preserving textured dark parts.
    static Sprite Sprite(string name,string file,RectInt crop,bool mask,Vector2? pivot=null)
    {
        string path=Root+"/Art/"+name+".png";
        {
            string source=Root+"/SourceArt/"+file;
            var original=new Texture2D(2,2,TextureFormat.RGBA32,false);original.LoadImage(File.ReadAllBytes(source));
            Color[] pixels=original.GetPixels(crop.x,original.height-crop.y-crop.height,crop.width,crop.height);
            Color key=original.GetPixel(0,original.height-1);
            if(mask)for(int i=0;i<pixels.Length;i++){Color p=pixels[i];float d=Mathf.Max(Mathf.Abs(p.r-key.r),Mathf.Abs(p.g-key.g),Mathf.Abs(p.b-key.b));pixels[i].a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.016f,.065f,d));}
            if(name=="Needle")for(int i=0;i<crop.width*20;i++)pixels[i].a=0;
            var output=new Texture2D(crop.width,crop.height,TextureFormat.RGBA32,false);output.SetPixels(pixels);output.Apply();File.WriteAllBytes(path,output.EncodeToPNG());UnityEngine.Object.DestroyImmediate(output);UnityEngine.Object.DestroyImmediate(original);AssetDatabase.ImportAsset(path);
        }
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;importer.spritePixelsPerUnit=100;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=pivot??new Vector2(.5f,.5f);importer.SetTextureSettings(settings);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Image Img(string name,Transform parent,Sprite sprite,Vector2 pos,Vector2 size){var g=Node(name,parent,true);Rect(g,pos,size);var i=Add<Image>(g);i.sprite=sprite;i.raycastTarget=false;return i;}
    static Text Txt(string name,Transform parent,string text,Vector2 pos,Vector2 size,int fontSize,Color color){var g=Node(name,parent,true);Rect(g,pos,size);var t=Add<Text>(g);t.font=font;t.text=text;t.fontSize=fontSize;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;t.supportRichText=true;return t;}
    static void Rect(GameObject g,Vector2 pos,Vector2 size){var r=(RectTransform)g.transform;r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;r.localScale=Vector3.one;}
    static Material Material(string name,string shader,Color color,float smooth=.1f){string p=Root+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null){var s=Shader.Find(shader);if(s==null)throw new Exception("Missing shader "+shader);m=new Material(s);AssetDatabase.CreateAsset(m,p);}if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);if(m.HasProperty("_Color"))m.color=color;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);EditorUtility.SetDirty(m);return m;}
    static GameObject Primitive(string name,PrimitiveType type,Transform parent,Vector3 pos,Vector3 scale,Material mat,bool local=false){var g=parent.Find(name)?.gameObject;if(g==null){g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(g,"Week4 landmark");}if(local)g.transform.localPosition=pos;else g.transform.position=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
    static GameObject Node(string name,Transform parent,bool ui=false){GameObject g=parent!=null?parent.Find(name)?.gameObject:Find(name);if(g==null){g=ui?new GameObject(name,typeof(RectTransform)):new GameObject(name);SceneManager.MoveGameObjectToScene(g,scene);g.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(g,"Week4 setup");}return g;}
    static T Add<T>(GameObject g) where T:Component {var c=g.GetComponent<T>();if(c==null){Undo.AddComponent<T>(g);c=g.GetComponent<T>();}if(c==null)throw new Exception("Missing "+typeof(T).Name+" on "+g.name);return c;}
    static GameObject Find(string name)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name==name)?.gameObject;
    static IEnumerable<T> All<T>() where T:Component=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true));

    [MenuItem("Hangar 01/Rota4/Week 4 Onizleme Kaydet")]
    public static void Preview()
    {
        scene=SceneManager.GetSceneByPath(ScenePath);
        var hud=All<SortieHUD>().Single();var camera=hud.mission.view;var canvas=hud.GetComponent<Canvas>();
        var previous=camera.targetTexture;var active=RenderTexture.active;var mode=canvas.renderMode;var worldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
        var rt=new RenderTexture(1920,1080,24);var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        try
        {
            hud.RefreshDisplay();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            camera.targetTexture=rt;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();Directory.CreateDirectory("Rota4Checks");File.WriteAllBytes("Rota4Checks/Preview.png",image.EncodeToPNG());
        }
        finally{camera.targetTexture=previous;canvas.renderMode=mode;canvas.worldCamera=worldCamera;canvas.planeDistance=distance;RenderTexture.active=active;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }

    [MenuItem("Hangar 01/Rota4/Week 4 Gorev Mantigini Test Et")]
    public static void TestMission()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Editor-only test; exit Play first.");
        var preview=EditorSceneManager.OpenPreviewScene(ScenePath);
        try
        {
            var mission=preview.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SortieMission>(true)).Single();
            if(mission.Returning||mission.Score!=0)throw new Exception("Initial state.");
            var complete=typeof(SortieMission).GetMethod("CompleteSortie",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            complete.Invoke(mission,null);
            if(mission.Finished||mission.Score!=0)throw new Exception("Premature completion.");
            foreach(var target in mission.objectives)
                if(!mission.RegisterPhoto(target)||mission.RegisterPhoto(target))throw new Exception("Duplicate photo scoring.");
            if(!mission.Returning||mission.Score!=300||mission.Completed!=3)throw new Exception("Return phase.");
            complete.Invoke(mission,null);complete.Invoke(mission,null);
            if(!mission.Finished||mission.Score!=300+mission.landingBonus+mission.noDamageBonus)throw new Exception("Completion score.");
            Debug.Log("PASS: mission state and single rewards. Editor method test only; NOT a Play/flight/landing test.");
        }
        finally{EditorSceneManager.ClosePreviewScene(preview);}
    }

    [MenuItem("Hangar 01/Rota4/Week 4 Kurulumunu Dogrula")]
    public static void Validate()
    {
        scene=SceneManager.GetSceneByPath(ScenePath);if(!scene.IsValid()||!scene.isLoaded)throw new Exception("Open Rota4 first.");
        var mission=All<SortieMission>().Single();var hud=All<SortieHUD>().Single();
        if(mission.objectives.Length!=3||mission.objectives.Any(t=>t.landmark==null))throw new Exception("Objective references.");
        if(!mission.aircraft.enabled||mission.aircraft.GetComponent<Rigidbody>().isKinematic)throw new Exception("Realistic physics inactive.");
        if(mission.view.transform.IsChildOf(mission.aircraft.transform))throw new Exception("Camera parent invalid.");
        float d=Vector3.Distance(mission.aircraft.transform.position,mission.radar.transform.position);
        if(d<=mission.radar.menzil)throw new Exception("Spawn inside radar range.");
        if(hud.markers.Length!=3||hud.speedNeedle==null||hud.throttleKnob==null||hud.compassTape==null)throw new Exception("HUD binding missing.");
        if(All<Canvas>().Count(c=>c.gameObject.activeInHierarchy)!=1)throw new Exception("Duplicate active Canvas.");
        if(All<Terrain>().Count(t=>t.gameObject.activeInHierarchy)!=1)throw new Exception("Duplicate active Terrain.");
        Directory.CreateDirectory("Rota4Checks");
        File.WriteAllText("Rota4Checks/scene-check.txt",$"PASS: realistic controller, 3 objectives, live HUD bindings, single canvas/terrain, radar spawn distance {d:0.0} > {mission.radar.menzil}, detached camera.\nTargets: "+string.Join("; ",mission.objectives.Select(t=>t.title+" "+t.landmark.position))+"\nNo Play test.");
    }
}




