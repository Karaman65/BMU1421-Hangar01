using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Rota4DescentSetup
{
    const string ScenePath = "Assets/Generated/Rota4/Rota4.unity";
    public static Rota4UcakKontrol Configure(GameObject plane)
    {
        if(plane.scene.path!=ScenePath)throw new InvalidOperationException("Rota4 only.");
        var old=plane.GetComponent<GercekciUcakKontrol>();
        var flight=plane.GetComponent<Rota4UcakKontrol>();
        if(flight==null)
        {
            flight=Undo.AddComponent<Rota4UcakKontrol>(plane);
            if(old!=null)EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(old),flight);
        }
        if(old!=null){Undo.RecordObject(old,"Disable shared controller in Rota4");old.enabled=false;}
        flight.enabled=true;EditorUtility.SetDirty(flight);
        return flight;
    }
    [MenuItem("Hangar 01/Rota4/Alcalma ve Inis Fizigini Guncelle")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        var scene=SceneManager.GetSceneByPath(ScenePath);
        if(!scene.IsValid()||!scene.isLoaded)scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        var roots=scene.GetRootGameObjects();
        var plane=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Single(t=>t.name=="Nu_D36").gameObject;
        string backup="Assets/Generated/Rota4/Backups/Rota4_BeforeDescentFix.unity";
        if(!File.Exists(backup))EditorSceneManager.SaveScene(scene,backup,true);
        var flight=Configure(plane);
        var mission=roots.SelectMany(r=>r.GetComponentsInChildren<SortieMission>(true)).Single();
        Undo.RecordObject(mission,"Rota4 flight reference");mission.aircraft=flight;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene,ScenePath);
        if(plane.GetComponents<Rota4UcakKontrol>().Length!=1||plane.GetComponent<GercekciUcakKontrol>().enabled||mission.aircraft!=flight)
            throw new Exception("Controller reference check failed.");
        var hud=roots.SelectMany(r=>r.GetComponentsInChildren<SortieHUD>(true)).Single();
        if(hud.mission!=mission||mission.radar==null||mission.view==null||mission.runway==null||mission.objectives.Any(t=>t.landmark==null))throw new Exception("Mission/HUD reference missing.");
        Directory.CreateDirectory("Rota4Checks");
        File.WriteAllText("Rota4Checks/descent-scene.txt","PASS: Rota4 saved; one Rota4UcakKontrol enabled; shared controller disabled; mission/HUD/radar/camera/runway/objective references valid. Positions and other scene objects not rebuilt.");
    }

    // Measure forces queued by the real FixedUpdate in a disposable preview scene.
    // No global physics simulation, Play mode, or gameplay objects are advanced.
    [MenuItem("Hangar 01/Rota4/Alcalma Kuvvet Kontrolu (Editor)")]
    public static void TestPhysics()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Editor only.");
        string result=RunCase(10f)+"\n"+RunCase(-10f);
        File.WriteAllText("Rota4Checks/descent-forces.txt",result+"\nActual FixedUpdate accumulated-force samples; NOT trajectory simulation, Play, keyboard or landing collision tests.");
    }
    static string RunCase(float pitch)
    {
        var scene=EditorSceneManager.NewPreviewScene();
        try
        {
            var go=new GameObject("ForceProbe");SceneManager.MoveGameObjectToScene(go,scene);
            var rb=go.AddComponent<Rigidbody>();rb.mass=650;
            var flight=go.AddComponent<Rota4UcakKontrol>();
            var sourceScene=SceneManager.GetSceneByPath(ScenePath);
            var source=sourceScene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Rota4UcakKontrol>(true)).Single();
            EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(source),flight);
            Call(flight,"Awake");
            rb.position=new Vector3(10000,200,10000);rb.rotation=Quaternion.Euler(pitch,0,0);
            go.transform.SetPositionAndRotation(rb.position,rb.rotation);
            rb.linearVelocity=Vector3.forward*27;
            Set(flight,"throttle",.65f);Set(flight,"pitchGirdisi",Mathf.Sign(pitch));
            Call(flight,"FixedUpdate");
            Vector3 acceleration=rb.GetAccumulatedForce(Time.fixedDeltaTime)/rb.mass+Physics.gravity;
            if(float.IsNaN(acceleration.y))throw new Exception("Invalid force sample.");
            if(pitch>0&&acceleration.y>=-.5f)throw new Exception("Nose-down forces do not accelerate downward: "+acceleration.y);
            if(pitch<0&&acceleration.y<=.5f)throw new Exception("Nose-up forces do not accelerate upward: "+acceleration.y);
            return $"PASS {(pitch>0?"Nose-down":"Nose-up")} 10 deg, airspeed 27m/s, throttle 65%: net vertical acceleration {acceleration.y:0.00} m/s^2 including gravity.";
        }
        finally{EditorSceneManager.ClosePreviewScene(scene);}
    }
    static void Set(object obj,string name,object value)=>obj.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(obj,value);
    static void Call(object obj,string name)=>obj.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(obj,null);


}

