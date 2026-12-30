using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class FlightGameSonsuzAraziKurucu
{
    public const string ScenePath = "Assets/Generated/FlightGame/FlightGame.unity";
    private const string Folder = "Assets/Generated/FlightGame/EndlessTerrain";
    [MenuItem("Hangar 01/FlightGame/Radar ve Sonsuz Araziyi Kur")]
    public static void Kur()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != ScenePath)
            throw new InvalidOperationException("Play disinda FlightGame.unity sahnesini acin.");
        var plane = Bul(scene, "Nu_D36"); var runway = Bul(scene, "Runway");
        var gun = Bul(scene, "Ucaksavar"); var camera = Bul(scene, "Main Camera");
        if (plane == null || runway == null || gun == null || camera == null)
            throw new InvalidOperationException("Ucak, Runway, Ucaksavar veya Main Camera bulunamadi.");
        var radar = gun.GetComponent<Radar>();
        if (radar == null || radar.hedef != plane.transform) throw new InvalidOperationException("Mevcut radar/ucak baglantisi eksik.");
        Vector3 forward = Vector3.ProjectOnPlane(runway.transform.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < .001f) throw new InvalidOperationException("Pist yatay ileri yonu gecersiz.");
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        var oldObject = Bul(scene, "FlightTerrain");
        var oldTerrain = oldObject != null ? oldObject.GetComponent<Terrain>() : null;
        if (oldTerrain == null || oldTerrain.terrainData == null)
            throw new InvalidOperationException("Kaynak FlightTerrain bulunamadi; mevcut arazi korunuyor.");
        var asphalt = runway.transform.Find("Asphalt");
        if (asphalt == null || asphalt.GetComponent<Collider>() == null)
            throw new InvalidOperationException("Pist Asphalt collider bulunamadi.");
        float ground = asphalt.GetComponent<Collider>().bounds.min.y;
        // Editor-only spawn repair: keep a valid runway-start X/Z, correct altitude.
        var body = plane.GetComponent<Rigidbody>();
        var flight = plane.GetComponent<GercekciUcakKontrol>();
        if (body == null || flight == null) throw new InvalidOperationException("Gercekci ucus bilesenleri eksik.");
        Undo.RecordObject(plane.transform, "Pist baslangici"); Undo.RecordObject(body, "Pist baslangic fizigi");
        plane.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        var localStart = runway.transform.InverseTransformPoint(plane.transform.position);
        Vector3 start = plane.transform.position;
        if (Mathf.Abs(localStart.x) > 7 || localStart.z < -140 || localStart.z > -70)
            start = runway.transform.position - forward * 125;
        Physics.SyncTransforms();
        var wheelColliders = plane.GetComponentsInChildren<Collider>().Where(c => c.enabled && !c.isTrigger).ToArray();
        if (wheelColliders.Length == 0) throw new InvalidOperationException("Ucak collider yok.");
        float pivotToBottom = plane.transform.position.y - wheelColliders.Min(c => c.bounds.min.y);
        var runwayRay = new Ray(new Vector3(start.x, ground + 1000, start.z), Vector3.down);
        if (!asphalt.GetComponent<Collider>().Raycast(runwayRay, out RaycastHit runwayHit, 2000))
            throw new InvalidOperationException("Pist baslangic raycast basarisiz.");
        start.y = runwayHit.point.y + pivotToBottom + flight.ZeminOffset;
        plane.transform.position = start; body.position = start; body.rotation = plane.transform.rotation;
        body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero;
        Physics.SyncTransforms();
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Generated/FlightGame", "EndlessTerrain");
        var root = Bul(scene, "SonsuzArazi") ?? Yeni(scene, "SonsuzArazi", null);
        var manager = Ekle<SonsuzAraziYoneticisi>(root);
        Undo.RecordObject(manager, "Sonsuz arazi ayarlari");
        var tiles = new SonsuzAraziYoneticisi.AraziTile[9];
        for (int i = 0; i < tiles.Length; i++)
        {
            string path = Folder + "/Tile_" + i + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null)
            {
                data = new TerrainData { name = "FlightTile_" + i, heightmapResolution = 257,
                    size = new Vector3(1200, 250, 1200), alphamapResolution = 32, baseMapResolution = 256 };
                data.terrainLayers = oldTerrain.terrainData.terrainLayers;
                if (data.terrainLayers.Length == 0) throw new InvalidOperationException("Kaynak arazi katmani yok.");
                var weights = new float[32, 32, data.terrainLayers.Length];
                for (int z = 0; z < 32; z++) for (int x = 0; x < 32; x++) weights[z, x, 0] = 1f;
                data.SetAlphamaps(0, 0, weights); AssetDatabase.CreateAsset(data, path);
            }
            Undo.RegisterCompleteObjectUndo(data, "Tile yukseklikleri");
            var child = root.transform.Find("TerrainTile_" + i);
            GameObject obj;
            if (child == null)
            {
                obj = Terrain.CreateTerrainGameObject(data); obj.name = "TerrainTile_" + i;
                SceneManager.MoveGameObjectToScene(obj, scene); Undo.RegisterCreatedObjectUndo(obj, "Terrain tile");
                Undo.SetTransformParent(obj.transform, root.transform, "Terrain grubu");
            }
            else obj = child.gameObject;
            var terrain = Ekle<Terrain>(obj); var col = Ekle<TerrainCollider>(obj);
            Undo.RecordObject(terrain, "Terrain tile"); Undo.RecordObject(col, "Terrain collider");
            Undo.RecordObject(obj.transform, "Tile konumu");
            terrain.terrainData = data; col.terrainData = data;
            terrain.materialTemplate = oldTerrain.materialTemplate;
            terrain.heightmapPixelError = 12; terrain.basemapDistance = 1400;
            terrain.drawInstanced = true; terrain.allowAutoConnect = false;
            terrain.drawTreesAndFoliage = false;
            tiles[i] = new SonsuzAraziYoneticisi.AraziTile { terrain = terrain };
        }
        var mat = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Horizon.mat");
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit yok.");
            mat = new Material(shader) { name = "FlightHorizon" };
            mat.SetColor("_BaseColor", oldTerrain.terrainData.terrainLayers[0].diffuseTexture != null
                ? Color.white : new Color(.58f, .57f, .43f)); mat.SetFloat("_Smoothness", 0);
            mat.SetTexture("_BaseMap", oldTerrain.terrainData.terrainLayers[0].diffuseTexture);
            AssetDatabase.CreateAsset(mat, Folder + "/Horizon.mat");
        }
        var ring = new SonsuzAraziYoneticisi.UfukTile[16];
        for (int i = 0; i < ring.Length; i++)
        {
            var t = root.transform.Find("Horizon_" + i);
            var obj = t != null ? t.gameObject : Yeni(scene, "Horizon_" + i, root.transform);
            var filter = Ekle<MeshFilter>(obj); var renderer = Ekle<MeshRenderer>(obj);
            string path = Folder + "/Horizon_" + i + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null) { mesh = new Mesh { name = "FlightHorizon_" + i }; AssetDatabase.CreateAsset(mesh, path); }
            Undo.RegisterCompleteObjectUndo(mesh, "Ufuk geometri");
            Undo.RecordObject(filter, "Ufuk mesh"); Undo.RecordObject(renderer, "Ufuk material"); Undo.RecordObject(obj.transform, "Ufuk konumu");
            filter.sharedMesh = mesh; renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
            ring[i] = new SonsuzAraziYoneticisi.UfukTile { filtre = filter };
        }
        manager.Kur(plane.transform, runway.transform.position, ground, tiles, ring);
        foreach (var tile in tiles) { EditorUtility.SetDirty(tile.terrain.terrainData); AssetDatabase.SaveAssetIfDirty(tile.terrain.terrainData); }
        foreach (var tile in ring) { EditorUtility.SetDirty(tile.filtre.sharedMesh); AssetDatabase.SaveAssetIfDirty(tile.filtre.sharedMesh); }
        Undo.RecordObject(oldObject, "Eski terrain devre disi"); oldObject.SetActive(false);
        Physics.SyncTransforms();
        float pivotOffset = 0;
        var renderers = gun.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0) pivotOffset = gun.transform.position.y - renderers.Min(r => r.bounds.min.y);
        Vector3 position = plane.transform.position + forward * 220 + right * 45;
        var ray = new Ray(new Vector3(position.x, ground + 1000, position.z), Vector3.down);
        bool found = false; float highest = float.NegativeInfinity;
        foreach (var tile in tiles)
            if (tile.terrain.GetComponent<TerrainCollider>().Raycast(ray, out RaycastHit hit, 2000))
            { found = true; highest = Mathf.Max(highest, hit.point.y); }
        if (!found) throw new InvalidOperationException("Ucaksavar zemini raycast ile bulunamadi.");
        position.y = highest + pivotOffset;
        Undo.RecordObject(gun.transform, "Radar ileri bolge"); gun.transform.position = position;
        Vector3 direction = plane.transform.position + forward * 100 - position; direction.y = 0;
        if (direction.sqrMagnitude > .001f) gun.transform.rotation = Quaternion.LookRotation(direction.normalized);
        if ((plane.transform.position - position).sqrMagnitude <= radar.menzil * radar.menzil)
            throw new InvalidOperationException("Baslangic radar menzilinde; ayarlar kontrol edilmeli.");
        var cam = camera.GetComponent<Camera>(); Undo.RecordObject(cam, "Ufuk gorus"); cam.farClipPlane = 4000;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .0007f;
        RenderSettings.fogColor = new Color(.65f, .75f, .82f);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"FlightGame hazir: radar uzakligi {Vector3.Distance(plane.transform.position, position):F1} m, menzil {radar.menzil} m; 9 terrain + 16 dekoratif ufuk mesh. Sahne kaydedilmedi.");
    }
    private static GameObject Bul(Scene s, string n) => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == n)?.gameObject;
    private static T Ekle<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        if (c == null) { Undo.AddComponent<T>(go); c = go.GetComponent<T>(); }
        if (c == null) throw new InvalidOperationException(go.name + ": " + typeof(T).Name + " eklenemedi.");
        return c;
    }
    private static GameObject Yeni(Scene s, string name, Transform parent)
    {
        var g = new GameObject(name); SceneManager.MoveGameObjectToScene(g, s);
        Undo.RegisterCreatedObjectUndo(g, name);
        if (parent != null) Undo.SetTransformParent(g.transform, parent, name);
        return g;
    }
}

