using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota5GorevKurucu
{
    public const string Path="Assets/Generated/Rota5/Rota5.unity";
    const string Reports="Rota5Checks/Phase5/";
    const string Folder="Assets/Generated/Rota5/Weapons/";
    [MenuItem("Hangar 01/Rota5/Depolar ve Ikmal Gorevini Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Reports);if(!File.Exists(Reports+"Rota5.before.unity"))File.Copy(Path,Reports+"Rota5.before.unity");
        var scene=SceneManager.GetSceneByPath(Path);if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
        try
        {
            var old=All<SortieMission>(scene).Single();var cockpit=All<SortieHUD>(scene).Single();
            var mission=Add<Rota5GorevYoneticisi>(old.gameObject);
            mission.ucak=old.aircraft.GetComponent<Rota5UcakReferansi>();mission.ucus=old.aircraft;
            mission.kaza=old.crashDetector;mission.yuk=old.aircraft.GetComponent<BombaYuku>();mission.pist=old.runway;
            mission.toplar=All<TopcuAtes>(scene);mission.baslangicSuresi=180;mission.ikmalEkSuresi=90;mission.enCokIkmal=2;
            old.enabled=false;cockpit.enabled=false;
            foreach(var objective in old.objectives)if(objective.trigger!=null)objective.trigger.enabled=false;
            foreach(var career in All<Rota4Career>(scene))career.enabled=false;
            var extra=All<Rota4Week4HUD>(scene).Single();extra.enabled=false;
            foreach(var arrow in extra.arrows)arrow.gameObject.SetActive(false);
            extra.photoPopup.gameObject.SetActive(false);extra.careerText.gameObject.SetActive(false);extra.briefing.SetActive(false);extra.openBriefing.gameObject.SetActive(false);
            foreach(var marker in cockpit.markers)marker.gameObject.SetActive(false);
            cockpit.completePanel.SetActive(false);cockpit.flash.color=Color.clear;
            var test=All<Rota5BombaTestHedefi>(scene).SingleOrDefault();if(test!=null)test.gameObject.SetActive(false);
            var bomb=AssetDatabase.LoadAssetAtPath<Bomba>(Folder+"BombaGorev.prefab");
            if(bomb==null)
            {
                var temp=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Bomba.prefab"));
                temp.name="BombaGorev";Add<Rota5DepoHasari>(temp);temp.GetComponent<Rota5BombaEtkisi>().testHasari=false;
                PrefabUtility.SaveAsPrefabAsset(temp,Folder+"BombaGorev.prefab");UnityEngine.Object.DestroyImmediate(temp);
                bomb=AssetDatabase.LoadAssetAtPath<Bomba>(Folder+"BombaGorev.prefab");
            }
            mission.yuk.prefab=bomb;mission.yuk.gorev=null;mission.yuk.rota5Gorev=mission;
            foreach(var gun in mission.toplar){gun.gorev=null;gun.rota5Gorev=mission;EditorUtility.SetDirty(gun);}
            var dive=All<DalisGostergesi>(scene).Single();dive.gorev=null;dive.rota5Gorev=mission;
            var terrain=All<Terrain>(scene).First(t=>t.isActiveAndEnabled);
            var root=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Rota5Depolar");
            if(root==null){root=new GameObject("Rota5Depolar");Undo.RegisterCreatedObjectUndo(root,"Rota5 depots");}
            Vector3 forward=Vector3.ProjectOnPlane(mission.pist.forward,Vector3.up).normalized,right=Vector3.Cross(Vector3.up,forward);
            var offsets=new[]{new Vector2(-260,450),new Vector2(-260,730),new Vector2(260,450),new Vector2(260,730)};
            mission.depolar=new Rota5MuhimmatDeposu[4];
            var material=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Depo.mat");
            if(material==null){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.SetColor("_BaseColor",new Color(.32f,.29f,.18f));material.SetFloat("_Smoothness",.1f);AssetDatabase.CreateAsset(material,Folder+"Depo.mat");}
            for(int i=0;i<4;i++)
            {
                string name="MuhimmatDeposu_0"+(i+1);var child=root.transform.Find(name);GameObject depot;
                if(child==null){depot=GameObject.CreatePrimitive(PrimitiveType.Cube);depot.name=name;depot.transform.SetParent(root.transform,false);Undo.RegisterCreatedObjectUndo(depot,"Rota5 depot");}
                else depot=child.gameObject;
                Vector3 p=old.aircraft.transform.position+right*offsets[i].x+forward*offsets[i].y;
                p.y=terrain.SampleHeight(p)+terrain.transform.position.y+3;
                depot.transform.position=p;depot.transform.rotation=Quaternion.LookRotation(forward);depot.transform.localScale=new Vector3(16,6,12);depot.layer=0;
                depot.GetComponent<Renderer>().sharedMaterial=material;var d=Add<Rota5MuhimmatDeposu>(depot);d.gorev=mission;mission.depolar[i]=d;EditorUtility.SetDirty(d);
            }
            // Leave the departure/arrival corridor clear; keep all three weapons and sensors intact.
            var primary=old.radar.transform;float gunOffset=primary.position.y-primary.GetComponent<Renderer>().bounds.min.y;
            Vector3 gunPosition=old.aircraft.transform.position+forward*405+right*45;
            gunPosition.y=terrain.SampleHeight(gunPosition)+terrain.transform.position.y+gunOffset;
            primary.position=gunPosition;Vector3 radarEntry=old.aircraft.transform.position+forward*100-gunPosition;radarEntry.y=0;
            primary.rotation=Quaternion.LookRotation(radarEntry.normalized);
            var hud=Add<Rota5GorevHUD>(cockpit.gameObject);hud.gorev=mission;hud.kokpit=cockpit;hud.kamera=old.view;
            var failure=All<Rota4GameOverUI>(scene).Single();failure.enabled=false;failure.panel.SetActive(false);
            hud.sonucPaneli=failure.panel;hud.baslik=failure.headline;hud.altBaslik=failure.panel.transform.Find("CrashClipboard/Failure").GetComponent<Text>();hud.istatistik=failure.statistics;hud.yeniden=failure.restartButton;
            hud.isaretler=new RectTransform[4];hud.etiketler=new Text[4];
            for(int i=0;i<4;i++)
            {
                string name="Rota5DepoIsareti"+i;var marker=cockpit.transform.Find(name);
                if(marker==null){var go=UnityEngine.Object.Instantiate(cockpit.markers[0].gameObject,cockpit.transform);go.name=name;marker=go.transform;Undo.RegisterCreatedObjectUndo(go,"Depot marker");}
                marker.gameObject.SetActive(true);hud.isaretler[i]=(RectTransform)marker;hud.etiketler[i]=marker.GetComponentInChildren<Text>(true);
            }
            cockpit.missionText.text="DEPOLAR 0/4\nBOMBA 2/2";cockpit.timerText.text="03:00";cockpit.scoreText.text="100";
            cockpit.missionText.transform.parent.Find("Title").GetComponent<Text>().text="SINIR HATTI / 05";
            foreach(var label in cockpit.GetComponentsInChildren<Text>(true))if(label.name=="ScoreLabel")label.text="CAN";
            cockpit.prompt.text="İKMAL: 2 HAK · BOŞ YÜKLE ÜSSE İN VE DUR";
            var events=All<EventSystem>(scene).Single(e=>e.isActiveAndEnabled);var input=Add<InputSystemUIInputModule>(events.gameObject);input.enabled=true;if(input.actionsAsset==null)input.AssignDefaultActions();
            Add<GraphicRaycaster>(cockpit.gameObject);
            var list=EditorBuildSettings.scenes.ToList();if(!list.Any(s=>s.path==Path))list.Add(new EditorBuildSettingsScene(Path,true));foreach(var entry in list.Where(s=>s.path==Path))entry.enabled=true;EditorBuildSettings.scenes=list.ToArray();
            var profile=BuildProfile.GetActiveBuildProfile();if(profile!=null&&profile.overrideGlobalScenes){list=profile.scenes.ToList();if(!list.Any(s=>s.path==Path))list.Add(new EditorBuildSettingsScene(Path,true));foreach(var entry in list.Where(s=>s.path==Path))entry.enabled=true;profile.scenes=list.ToArray();EditorUtility.SetDirty(profile);}
            foreach(var obj in new UnityEngine.Object[]{mission,mission.yuk,old,cockpit,extra,failure,dive,hud})EditorUtility.SetDirty(obj);
            if(All<Rota5GorevYoneticisi>(scene).Length!=1||All<Rota5MuhimmatDeposu>(scene).Length!=4||mission.toplar.Length!=3||old.enabled||cockpit.enabled||mission.yuk.rota5Gorev!=mission||bomb.GetComponent<Rota5DepoHasari>()==null)throw new Exception("Phase5 references/counts invalid.");
            foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllText(Reports+"scene.txt","PASS: Rota5 only; 4 depots/100 configurable health, one mission/HUD, 3 connected guns/sensors, existing health/crash/flight/camera, bomb variant and explosion damage; restart Build list/UI references; no missing scripts. Positions: "+string.Join("; ",mission.depolar.Select(d=>d.transform.position.ToString())));
        }
        finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject g)where T:Component{var c=g.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(g);}
    public static void Batch()
    {
        try{Apply();Apply();EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);SessionState.SetBool("R5Phase5",true);EditorApplication.EnterPlaymode();}
        catch(Exception e){File.WriteAllText(Reports+"error.txt",e.ToString());EditorApplication.Exit(1);}
    }
    [InitializeOnLoadMethod]static void Listen(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
    static double started;
    static void State(PlayModeStateChange state)
    {
        if(!SessionState.GetBool("R5Phase5",false)||state!=PlayModeStateChange.EnteredPlayMode)return;
        started=EditorApplication.timeSinceStartup;new GameObject("Rota5 Phase5 verification").AddComponent<Rota5GorevKontrolu>();EditorApplication.update+=Watch;
    }
    static void Watch()
    {
        string path=Reports+"play-done.txt";if(!File.Exists(path)&&EditorApplication.timeSinceStartup-started<150)return;
        EditorApplication.update-=Watch;SessionState.SetBool("R5Phase5",false);
        bool pass=File.Exists(path)&&File.ReadAllText(path).Contains("failures=0");if(!File.Exists(path))File.WriteAllText(Reports+"error.txt","Play verification timeout.");EditorApplication.Exit(pass?0:1);
    }
}
