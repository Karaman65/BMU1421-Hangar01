using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Rota5AlgilamaKurucu
{
    const string Path="Assets/Generated/Rota5/Rota5.unity";
    [MenuItem("Hangar 01/Rota5/Gorus Hatti ve Ses Algilamasini Kur")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory("Rota5Checks/Phase2");
        if(!File.Exists("Rota5Checks/Phase2/Rota5.before.unity"))File.Copy(Path,"Rota5Checks/Phase2/Rota5.before.unity");
        var scene=SceneManager.GetSceneByPath(Path);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        var mission=All<SortieMission>(scene).Single();var old=mission.radar;
        if(old==null)throw new Exception("Existing radar missing.");
        // Reuse the built-in layer, changing ONLY Rota5 actor instances.
        foreach(var t in mission.aircraft.GetComponentsInChildren<Transform>(true).Concat(old.GetComponentsInChildren<Transform>(true)))
        {Undo.RecordObject(t.gameObject,"Rota5 raycast actor exclusion");t.gameObject.layer=2;}
        Rota5Radar radar=old as Rota5Radar;
        if(radar==null)
        {
            var refs=new List<(MonoBehaviour owner,string path)>();
            foreach(var owner in All<MonoBehaviour>(scene).Where(b=>b!=null&&b!=old))
            {
                var so=new SerializedObject(owner);var it=so.GetIterator();
                while(it.Next(true))if(it.propertyType==SerializedPropertyType.ObjectReference&&it.objectReferenceValue==old)refs.Add((owner,it.propertyPath));
            }
            Transform target=old.hedef;float angle=old.yarimAci,range=old.menzil;var go=old.gameObject;
            Undo.DestroyObjectImmediate(old);radar=Undo.AddComponent<Rota5Radar>(go);
            radar.hedef=target;radar.yarimAci=angle;radar.menzil=range;
            foreach(var link in refs){Undo.RecordObject(link.owner,"Rota5 radar reference");var so=new SerializedObject(link.owner);so.FindProperty(link.path).objectReferenceValue=radar;so.ApplyModifiedProperties();}
        }
        int mask=1;
        foreach(var c in All<Collider>(scene))
            if(!c.isTrigger && !c.transform.IsChildOf(mission.aircraft.transform) && !c.transform.IsChildOf(radar.transform))mask|=1<<c.gameObject.layer;
        radar.engelMaskesi=mask&~(1<<2);radar.enabled=true;
        var history=Add<UcakSesGecmisi>(mission.aircraft.gameObject);history.ucak=mission.aircraft;history.kayitSuresi=16;
        var listener=Add<SesDinleyici>(radar.gameObject);listener.gecmis=history;listener.menzil=1500;listener.gazEsigi=.25f;
        foreach(var obj in new UnityEngine.Object[]{radar,history,listener,mission})EditorUtility.SetDirty(obj);
        Physics.SyncTransforms();
        if(mission.radar!=radar || history.ucak!=mission.aircraft || (radar.EtkinEngelMaskesi&(1<<2))!=0)throw new Exception("Binding/mask invalid.");
        var terrain=All<TerrainCollider>(scene).Where(c=>c.enabled&&c.gameObject.activeInHierarchy).ToArray();
        if(terrain.Length==0 || terrain.Any(c=>c.terrainData==null || (radar.EtkinEngelMaskesi&(1<<c.gameObject.layer))==0))throw new Exception("Terrain collider not covered by obstacle mask.");
        foreach(var t in All<Transform>(scene))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+t.name);
        if(All<Rota5Radar>(scene).Length!=1||All<SesDinleyici>(scene).Length!=1||All<UcakSesGecmisi>(scene).Length!=1)throw new Exception("Duplicate detection components.");
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        File.WriteAllText("Rota5Checks/Phase2/scene.txt",$"PASS: Rota5 only; terrain colliders={terrain.Length}; solid colliders={All<Collider>(scene).Count(c=>!c.isTrigger)}; obstacle mask={radar.EtkinEngelMaskesi}; actors=Ignore Raycast (2); angle={radar.yarimAci}; radar range={radar.menzil}; hearing=1500m; threshold=.25; history=16s; HUD/mission radar references preserved; one component each; no missing scripts. Global layers/physics unchanged.");
    }
    [MenuItem("Hangar 01/Rota5/Algilama Kontrollerini Dogrula")]
    public static void Test()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        TerrainData data=null;
        try
        {
            Vector3 o=new Vector3(10000,10000,10000);
            var detector=new GameObject("DetectionFixture");SceneManager.MoveGameObjectToScene(detector,scene);detector.transform.position=o;detector.layer=2;detector.AddComponent<BoxCollider>();
            var plane=new GameObject("AircraftFixture");SceneManager.MoveGameObjectToScene(plane,scene);plane.transform.position=o+Vector3.forward*100;plane.layer=2;plane.AddComponent<BoxCollider>().size=Vector3.one*8;
            var flight=plane.AddComponent<Rota4UcakKontrol>();var so=new SerializedObject(flight);so.FindProperty("throttle").floatValue=.8f;so.ApplyModifiedPropertiesWithoutUndo();
            var radar=detector.AddComponent<Rota5Radar>();radar.hedef=plane.transform;
            Physics.SyncTransforms();radar.Yenile();Assert(radar.Goruyor,"Clear LOS/self exclusion");
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);SceneManager.MoveGameObjectToScene(wall,scene);wall.transform.position=o+new Vector3(0,2,50);wall.transform.localScale=new Vector3(10,20,2);
            Physics.SyncTransforms();radar.Yenile();Assert(radar.Konide&&radar.Engelli&&!radar.Goruyor,"Building occlusion/yellow");
            var originalGO=new GameObject("OriginalRadarFixture");SceneManager.MoveGameObjectToScene(originalGO,scene);originalGO.transform.position=o;
            var original=originalGO.AddComponent<Radar>();original.hedef=plane.transform;
            typeof(Radar).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(original,null);Assert(original.Goruyor,"Original Radar remains geometric behind wall");
            plane.transform.position=o+new Vector3(150,0,100);radar.Yenile();Assert(!radar.Konide&&!radar.Goruyor,"Outside cone/range red");
            plane.transform.position=o+Vector3.forward*100;UnityEngine.Object.DestroyImmediate(wall);
            data=new TerrainData{heightmapResolution=33,size=new Vector3(20,30,40)};var heights=new float[33,33];
            for(int z=0;z<33;z++)for(int x=0;x<33;x++)heights[z,x]=.8f*Mathf.Sin(z/32f*Mathf.PI);data.SetHeights(0,0,heights);
            var hill=new GameObject("HillFixture");SceneManager.MoveGameObjectToScene(hill,scene);hill.transform.position=o+new Vector3(-10,-10,30);hill.AddComponent<TerrainCollider>().terrainData=data;
            Physics.SyncTransforms();radar.Yenile();Assert(!radar.Goruyor&&radar.Engelli,"Actual TerrainCollider occlusion");
            hill.GetComponent<TerrainCollider>().enabled=false;Physics.SyncTransforms();radar.Yenile();Assert(radar.Goruyor,"Removing occluder restores visibility");
            var history=plane.AddComponent<UcakSesGecmisi>();history.ucak=flight;
            var ears=detector.AddComponent<SesDinleyici>();ears.gecmis=history;
            // A moving source at 34.3 m/s: t_emit=10/1.1, tau=10/11.
            for(int t=0;t<=10;t++)history.Kaydet(t,o+Vector3.forward*(34.3f*t),.8f);
            plane.transform.position=o+Vector3.forward*343;
            ears.Algila(10);Assert(ears.Duyuyor&&Mathf.Abs(ears.Gecikme-10f/11)<.0001f&&Vector3.Distance(ears.DuyulanKonum,o+Vector3.forward*(343/1.1f))<.02f&&Mathf.Abs(ears.Sapma-343/11f)<.02f,"Interpolated moving-source delay and position/error");
            so.Update();so.FindProperty("throttle").floatValue=0;so.ApplyModifiedPropertiesWithoutUndo();ears.Algila(10);Assert(!ears.Duyuyor&&ears.Gecikme==0,"Low current throttle stops detection");
            so.Update();so.FindProperty("throttle").floatValue=.8f;so.ApplyModifiedPropertiesWithoutUndo();ears.menzil=100;ears.Algila(10);Assert(!ears.Duyuyor,"Outside hearing range");
            ears.menzil=1500;history.Kaydet(-1,o+Vector3.forward*343,.8f); // Reset for stationary history.
            for(int t=0;t<=10;t++)history.Kaydet(t,o+Vector3.forward*343,.8f);
            ears.Algila(10);Assert(ears.Duyuyor&&Mathf.Abs(ears.Gecikme-1)<.0001f&&ears.Sapma<.01f,"343 m stationary source = 1 second");
            history.Temizle();history.Kaydet(10,plane.transform.position,.8f);ears.Algila(10);Assert(!ears.Duyuyor,"Insufficient history must not fabricate past sound");
            history.Temizle();for(int t=0;t<=10;t++)history.Kaydet(t,plane.transform.position,0);
            ears.Algila(10);Assert(!ears.Duyuyor,"Quiet emission history cannot be heard");
        }
        finally{EditorSceneManager.CloseScene(scene,true);if(data!=null)UnityEngine.Object.DestroyImmediate(data);}
        File.WriteAllText("Rota5Checks/Phase2/tests.txt","PASS: Editor actual raycasts: clear/self excluded, wall blocked, hill TerrainCollider blocked, outside cone/range, visibility restored; original Radar default behavior unchanged. Timestamp interpolation/retarded moving-source delay, stationary 343m=1s, throttle and hearing range checks passed. NOT a Play/flight test.");
    }
    public static void Batch()
    {
        try{Apply();EditorSceneManager.OpenScene(Path,OpenSceneMode.Single);Test();EditorApplication.Exit(0);}
        catch(Exception e){Directory.CreateDirectory("Rota5Checks/Phase2");File.WriteAllText("Rota5Checks/Phase2/error.txt",e.ToString());Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Assert(bool value,string message){if(!value)throw new Exception(message);}
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static T Add<T>(GameObject g)where T:Component{var c=g.GetComponent<T>();return c!=null?c:Undo.AddComponent<T>(g);}
}
