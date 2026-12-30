using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rota3GorselKurulum
{
    private const string DataPath = "Assets/Generated/Rota3/GenisTerrain.asset";
    [MenuItem("Hangar 01/Rota3/Can HUD ve Genis Arazi Kur")]
    public static void Menu()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != Rota3SahneOlusturucu.ScenePath)
            throw new InvalidOperationException("Play disinda Rota3 sahnesini acin.");
        Kur(scene);
        EditorSceneManager.MarkSceneDirty(scene);
    }
    public static void Kur(Scene scene)
    {
        if (scene.path != Rota3SahneOlusturucu.ScenePath) throw new InvalidOperationException("Yalnizca Rota3.");
        var plane = Bul(scene, "Nu_D36");
        var camera = Bul(scene, "Main Camera");
        if (plane == null || camera == null) throw new InvalidOperationException("Ucak veya kamera yok.");
        var health = Ekle<Saglik>(plane); Aktif(health);
        var observer = Ekle<CanYazisi>(plane); Bagla(observer, "saglik", health); Aktif(observer);
        var damage = Ekle<HasarTesti>(plane); Bagla(damage, "saglik", health); Aktif(damage);
        HUD(scene, health);
        Arazi(scene, plane.transform);
        var cam = camera.GetComponent<Camera>();
        Undo.RecordObject(cam, "Uzak gorus"); cam.farClipPlane = 3800f;
        var previous = SceneManager.GetActiveScene();
        try
        {
            SceneManager.SetActiveScene(scene);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .00065f;
            RenderSettings.fogColor = new Color(.65f, .75f, .82f);
        }
        finally { if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous); }
    }
    private static void HUD(Scene scene, Saglik health)
    {
        var root = Bul(scene, "Rota3CanCanvas");
        if (root == null)
        {
            root = new GameObject("Rota3CanCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(root, scene);
            Undo.RegisterCreatedObjectUndo(root, "Can Canvas olustur");
        }
        Ekle<RectTransform>(root);
        // Unity's missing component wrappers require Unity == null, not C# ??.
        var canvas = root.GetComponent<Canvas>();
        if (canvas == null)
        {
            Undo.AddComponent<Canvas>(root);
            canvas = root.GetComponent<Canvas>();
        }
        if (canvas == null) throw new InvalidOperationException("Rota3CanCanvas: Canvas eklenemedi.");
        Undo.RecordObject(canvas, "Can Canvas");
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 50;
        var scaler = Ekle<CanvasScaler>(root);
        Undo.RecordObject(scaler, "Can olcegi");
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
        Ekle<GraphicRaycaster>(root);
        var panel = Cocuk(scene, root.transform, "CanHUD");
        Rect(panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), new Vector2(230, 116));
        var bg = Ekle<Image>(panel); Undo.RecordObject(bg, "Can paneli");
        bg.color = new Color(.025f, .04f, .055f, .78f); bg.raycastTarget = false;
        var label = Cocuk(scene, panel.transform, "CanYazisi");
        Rect(label, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -12), new Vector2(204, 96));
        var text = Ekle<Text>(label); Undo.RecordObject(text, "Can yazisi");
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 23; text.color = Color.white; text.alignment = TextAnchor.UpperLeft;
        text.raycastTarget = false;
        int max = new SerializedObject(health).FindProperty("enCokCan").intValue;
        text.text = $"CAN\n{max} / {max}";
        var edges = Cocuk(scene, root.transform, "HasarKenarlari");
        Stretch(edges);
        var group = Ekle<CanvasGroup>(edges); Undo.RecordObject(group, "Hasar efekti");
        group.alpha = 0; group.blocksRaycasts = false; group.interactable = false;
        for (int i = 0; i < 4; i++)
        {
            var edge = Cocuk(scene, edges.transform, "Kenar" + i);
            var r = (RectTransform)edge.transform; Undo.RecordObject(r, "Hasar kenari");
            r.anchorMin = i == 1 ? new Vector2(1, 0) : i == 3 ? new Vector2(0, 1) : Vector2.zero;
            r.anchorMax = i == 0 ? new Vector2(0, 1) : i == 2 ? new Vector2(1, 0) : Vector2.one;
            r.pivot = i == 1 ? new Vector2(1, .5f) : i == 3 ? new Vector2(.5f, 1) : Vector2.zero;
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = i < 2 ? new Vector2(28, 0) : new Vector2(0, 28);
            var image = Ekle<Image>(edge); Undo.RecordObject(image, "Hasar rengi");
            image.color = new Color(.85f, .05f, .035f, 1); image.raycastTarget = false;
        }
        var hud = Ekle<CanHUD>(panel);
        Bagla(hud, "saglik", health); Bagla(hud, "canYazisi", text); Bagla(hud, "hasarKenarlari", group);
        var so = new SerializedObject(hud); so.FindProperty("enCokCan").intValue = max; so.ApplyModifiedProperties(); Aktif(hud);
    }
    private static void Arazi(Scene scene, Transform plane)
    {
        var env = Bul(scene, "Environment") ?? Yeni(scene, "Environment", null);
        var obj = Bul(scene, "FlightTerrain");
        var old = obj != null ? obj.GetComponent<Terrain>() : null;
        var runway = Bul(scene, "Runway");
        Vector3 center = runway != null ? runway.transform.position : plane.position;
        float ground = old != null && old.terrainData != null ? old.transform.position.y + old.SampleHeight(center) : 0f;
        var data = AssetDatabase.LoadAssetAtPath<TerrainData>(DataPath);
        if (data == null)
        {
            data = old != null && old.terrainData != null ? UnityEngine.Object.Instantiate(old.terrainData) : new TerrainData();
            data.name = "Rota3GenisTerrain";
            AssetDatabase.CreateAsset(data, DataPath);
        }
        // Never modify Rota2/FlightGame's shared TerrainData.
        Undo.RegisterCompleteObjectUndo(data, "Genis arazi");
        data.heightmapResolution = 513; data.size = new Vector3(6000, 250, 6000);
        if (obj == null)
        {
            obj = Terrain.CreateTerrainGameObject(data); obj.name = "FlightTerrain";
            SceneManager.MoveGameObjectToScene(obj, scene); Undo.RegisterCreatedObjectUndo(obj, "Arazi");
            Undo.SetTransformParent(obj.transform, env.transform, "Environment");
        }
        var terrain = Ekle<Terrain>(obj); var collider = Ekle<TerrainCollider>(obj);
        Undo.RecordObject(terrain, "Terrain data"); Undo.RecordObject(collider, "Terrain collider");
        Undo.RecordObject(obj.transform, "Arazi merkezi");
        // Existing datum remains stable on repeated setup.
        float datum = terrain.terrainData == data ? terrain.transform.position.y : ground;
        obj.transform.position = new Vector3(center.x - 3000, datum, center.z - 3000);
        var gun = Bul(scene, "Ucaksavar");
        var heights = new float[513, 513];
        for (int z = 0; z < 513; z++) for (int x = 0; x < 513; x++)
        {
            float wx = center.x - 3000 + x * (6000f / 512);
            float wz = center.z - 3000 + z * (6000f / 512);
            float d = Vector2.Distance(new Vector2(wx, wz), new Vector2(center.x, center.z));
            float blend = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(450, 950, d));
            if (gun != null) blend *= Mathf.SmoothStep(0, 1, Mathf.InverseLerp(100, 250,
                Vector2.Distance(new Vector2(wx, wz), new Vector2(gun.transform.position.x, gun.transform.position.z))));
            float noise = .72f * Mathf.PerlinNoise(wx / 1350f + 47, wz / 1350f + 19)
                + .28f * Mathf.PerlinNoise(wx / 480f + 91, wz / 480f + 31);
            heights[z, x] = blend * (25 + noise * 180) / 250f;
        }
        data.SetHeights(0, 0, heights);
        terrain.terrainData = data; collider.terrainData = data;
        terrain.heightmapPixelError = 12; terrain.basemapDistance = 1800;
        terrain.drawInstanced = true;
        EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data);
    }
    private static GameObject Bul(Scene s, string n) => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == n)?.gameObject;
    private static T Ekle<T>(GameObject g) where T : Component
    {
        var component = g.GetComponent<T>();
        if (component == null)
        {
            Undo.AddComponent<T>(g);
            component = g.GetComponent<T>();
        }
        if (component == null) throw new InvalidOperationException(g.name + ": " + typeof(T).Name + " eklenemedi.");
        return component;
    }
    private static void Aktif(Behaviour b) { Undo.RecordObject(b, "Bilesen aktif"); b.enabled = true; }
    private static void Bagla(UnityEngine.Object o, string n, UnityEngine.Object value) { var s = new SerializedObject(o); s.FindProperty(n).objectReferenceValue = value; s.ApplyModifiedProperties(); }
    private static GameObject Yeni(Scene s, string name, Transform parent, bool ui = false)
    {
        var g = ui ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
        SceneManager.MoveGameObjectToScene(g, s); Undo.RegisterCreatedObjectUndo(g, name);
        if (parent != null) Undo.SetTransformParent(g.transform, parent, name);
        return g;
    }
    private static GameObject Cocuk(Scene s, Transform p, string n)
    {
        var child = p.Find(n);
        var g = child != null ? child.gameObject : Yeni(s, n, p, true);
        Ekle<RectTransform>(g);
        return g;
    }
    private static void Rect(GameObject g, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var r = (RectTransform)g.transform; Undo.RecordObject(r, "UI konumu");
        r.anchorMin = r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size;
    }
    private static void Stretch(GameObject g)
    {
        var r = (RectTransform)g.transform; Undo.RecordObject(r, "UI yay");
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
    }
}
