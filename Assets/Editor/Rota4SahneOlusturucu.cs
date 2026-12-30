using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class Rota4SahneOlusturucu
{
    public const string Folder = "Assets/Generated/Rota4";
    public const string ScenePath = Folder + "/Rota4.unity";
    private const string Source = "Assets/Generated/Rota3/Rota3.unity";
    [MenuItem("Hangar 01/Rota4/Asama 1 Kurulumunu Dogrula")]
    public static void Dogrula()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Play testi degildir; once Play'den cikin.");
        MantikTesti(false, 400, 370, 0);
        MantikTesti(true, 400, 330, 0);
        MantikTesti(false, 300, 370, 1);
        if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath && s.enabled)) throw new Exception("Build listesinde Rota4 yok.");
        var profile = BuildProfile.GetActiveBuildProfile();
        if (profile != null && profile.overrideGlobalScenes && !profile.scenes.Any(s => s.path == ScenePath && s.enabled))
            throw new Exception("Aktif build profilinde Rota4 yok.");
        Debug.Log("ROTA4_ASAMA1_PASS: collider/ref/build ayarlari; tekil hedef/puan/donus; hasarsiz 370, hasarli 330; esik eventi bir kez; yeni sahnede sifirlanma. Play/gercek fizik temasi test edilmedi.");
    }
    private static void MantikTesti(bool hasar, int esik, int beklenen, int kilitSayisi)
    {
        var scene = EditorSceneManager.OpenPreviewScene(ScenePath);
        PuanCuzdani wallet = null; GorevYoneticisi mission = null;
        try
        {
            var plane = Bul(scene, "Nu_D36"); var camera = Bul(scene, "Main Camera");
            var oyun = Bul(scene, "Oyun"); var us = Bul(scene, "UsBolgesi");
            wallet = oyun.GetComponent<PuanCuzdani>(); mission = oyun.GetComponent<GorevYoneticisi>();
            var targets = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<KesifHedefi>(true)).ToArray();
            if (targets.Length != 3 || targets.Any(t => t.Alindi) || wallet.Puan != 0) throw new Exception("Hedef/puan baslangici gecersiz.");
            if (plane.GetComponents<SphereCollider>().Length != 1) throw new Exception("SphereCollider duplicate/eksik.");
            var sphere = plane.GetComponent<SphereCollider>(); var rb = plane.GetComponent<Rigidbody>();
            if (sphere.isTrigger || sphere.radius != 3 || !rb.isKinematic || rb.useGravity || !rb.detectCollisions) throw new Exception("Ucak fizik ayari gecersiz.");
            if (!plane.GetComponent<UcusKontrol>().enabled || !camera.GetComponent<TakipKamerasi>().enabled) throw new Exception("Foy modu etkin degil.");
            foreach (var b in plane.GetComponents<Behaviour>())
                if ((b is KolayUcusKontrol || b is GercekciUcakKontrol || b is HedefeGit || b is UcakKontrol) && b.enabled) throw new Exception("Cakisan kontrol.");
            var input = plane.GetComponent<PlayerInput>();
            if (input.defaultActionMap != "Ucus" || input.notificationBehavior != PlayerNotifications.SendMessages || input.actions.FindActionMap("Ucus").actions.Count != 4) throw new Exception("PlayerInput gecersiz.");
            foreach (var t in targets)
            {
                var box = t.GetComponent<BoxCollider>();
                if (!box.isTrigger || box.size != new Vector3(30, 180, 30) || box.center != new Vector3(0, 90, 0)) throw new Exception("Hedef trigger gecersiz.");
                if (Physics.GetIgnoreLayerCollision(plane.layer, t.gameObject.layer)) throw new Exception("Layer collision kapali.");
                if (Vector3.Distance(t.transform.position, plane.transform.position) < 30) throw new Exception("Hedef baslangica yakin.");
            }
            var ub = us.GetComponent<BoxCollider>();
            if (us.activeSelf || !ub.isTrigger || ub.size != new Vector3(55, 220, 55) || ub.center != new Vector3(0, 110, 0)) throw new Exception("Us baslangici gecersiz.");
            var health = plane.GetComponent<Saglik>();
            Cagir(health, "Awake");
            var so = new SerializedObject(wallet); so.FindProperty("hurricaneEsigi").intValue = esik; so.ApplyModifiedPropertiesWithoutUndo();
            int unlocked = 0, complete = 0; wallet.UcakAcildi += () => unlocked++; mission.GorevBitti += p => complete++;
            // Explicit event-method tests in a disposable preview scene, NOT physics simulation.
            Cagir(wallet, "OnEnable"); Cagir(mission, "OnEnable"); Cagir(mission, "Start");
            mission.UsseVarildi(); if (complete != 0 || wallet.Puan != 0) throw new Exception("Erken tamamlanma.");
            if (hasar) health.Vur(10);
            for (int i = 0; i < targets.Length; i++)
            {
                Cagir(targets[i], "OnTriggerEnter", sphere); Cagir(targets[i], "OnTriggerEnter", sphere);
                if (wallet.Puan != (i + 1) * 100 || mission.Kalan != 2 - i) throw new Exception("Tekil fotograf/puan hatasi.");
                if (targets[i].GetComponentsInChildren<Renderer>().Any(r => r.enabled)) throw new Exception("Gorsel kapanmadi.");
            }
            if (!mission.DonusFazi || !us.activeSelf) throw new Exception("Donus fazi acilmadi.");
            Cagir(us.GetComponent<UsBolgesi>(), "OnTriggerEnter", sphere);
            Cagir(us.GetComponent<UsBolgesi>(), "OnTriggerEnter", sphere); mission.UsseVarildi();
            if (wallet.Puan != beklenen || unlocked != kilitSayisi || complete != 1) throw new Exception("Son puan/event sayisi hatasi.");
        }
        finally
        {
            if (wallet != null) Cagir(wallet, "OnDisable");
            if (mission != null) Cagir(mission, "OnDisable");
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
    private static void Cagir(object target, string name, params object[] args)
    { target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args); }
    [MenuItem("Hangar 01/Rota4/Ilk Sortie Sahnesini Olustur")]
    public static void Olustur()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Play disinda calistirin.");
        if (!File.Exists(Source)) throw new FileNotFoundException("Rota3 kaynagi bulunamadi.");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Generated", "Rota4");
        bool existed = File.Exists(ScenePath);
        if (!existed && !AssetDatabase.CopyAsset(Source, ScenePath)) throw new IOException("Rota3 kopyalanamadi.");
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            // Preserve the previous Rota4, including unsaved edits, using Unity's serializer.
            if (existed)
            {
                if (!AssetDatabase.IsValidFolder(Folder + "/Backups")) AssetDatabase.CreateFolder(Folder, "Backups");
                if (!EditorSceneManager.SaveScene(scene, Folder + "/Backups/Rota4_Onceki.unity", true))
                    throw new IOException("Rota4 yedeklenemedi; kurulum durduruldu.");
            }
            var plane = Bul(scene, "Nu_D36"); var camera = Bul(scene, "Main Camera");
            if (plane == null || camera == null) throw new InvalidOperationException("Ucak/kamera bulunamadi.");
            Ayarla<UcusKontrol>(plane, true); Ayarla<KolayUcusKontrol>(plane, false, false);
            Ayarla<UcakKontrol>(plane, false, false); Ayarla<HedefeGit>(plane, false, false);
            Ayarla<GercekciUcakKontrol>(plane, false, false); Ayarla<DeltaTimeDeneyi>(plane, false, false);
            var input = Ekle<PlayerInput>(plane);
            if (input.actions == null || input.actions.FindActionMap("Ucus", false) == null)
                throw new InvalidOperationException("Rota3 Ucus action map eksik; asset degistirilmedi.");
            Undo.RecordObject(input, "Foy girisi"); input.defaultActionMap = "Ucus";
            input.notificationBehavior = PlayerNotifications.SendMessages; input.enabled = true;
            var sphere = Ekle<SphereCollider>(plane); Undo.RecordObject(sphere, "Trigger fizigi");
            sphere.radius = 3; sphere.center = Vector3.zero; sphere.isTrigger = false; sphere.enabled = true;
            var body = Ekle<Rigidbody>(plane); Undo.RecordObject(body, "Kinematic ucus");
            body.isKinematic = true; body.useGravity = false; body.detectCollisions = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var health = Ekle<Saglik>(plane); Undo.RecordObject(health, "Saglik"); health.enabled = true;
            Ayarla<TakipKamerasi>(camera, true); Ayarla<TakipKamerasiStabil>(camera, false, false);
            Ayarla<UcakTakipKamerasi>(camera, false, false);
            Bagla(camera.GetComponent<TakipKamerasi>(), "hedef", plane.transform);
            if (camera.transform.parent != null) Undo.SetTransformParent(camera.transform, null, "Kamera bagimsiz");
            int layer = plane.layer;
            if (Physics.GetIgnoreLayerCollision(layer, layer))
                throw new InvalidOperationException("Ucak layer kendi trigger layer'i ile carpisamiyor; proje fizigi degistirilmedi.");

            var prefab = PrefabKur();
            var root = Bul(scene, "Rota4KesifHedefleri") ?? Yeni(scene, "Rota4KesifHedefleri");
            Vector3 forward = Vector3.ProjectOnPlane(plane.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .001f) forward = Vector3.forward;
            for (int i = 0; i < 3; i++)
            {
                string name = "KesifHedefi_" + (i + 1);
                var existing = root.transform.Find(name);
                GameObject target;
                if (existing == null)
                {
                    target = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                    target.name = name; Undo.RegisterCreatedObjectUndo(target, "Kesif hedefi");
                    Undo.SetTransformParent(target.transform, root.transform, "Hedef grubu");
                    Vector3 pos = plane.transform.position + forward * (120 + i * 120);
                    pos.y = Zemin(scene, pos);
                    target.transform.position = pos;
                }
                else target = existing.gameObject; // Preserve manually adjusted target positions.
                Undo.RecordObject(target, "Hedef layer"); target.layer = layer;
                var box = Ekle<BoxCollider>(target); Undo.RecordObject(box, "Hedef trigger");
                box.isTrigger = true; box.enabled = true; box.size = new Vector3(30, 180, 30); box.center = new Vector3(0, 90, 0);
                Ekle<KesifHedefi>(target);
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
                PrefabUtility.RecordPrefabInstancePropertyModifications(target.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);
            }
            var oyun = Bul(scene, "Oyun") ?? Yeni(scene, "Oyun");
            var wallet = Ekle<PuanCuzdani>(oyun); Bagla(wallet, "saglik", health);
            var mission = Ekle<GorevYoneticisi>(oyun); Bagla(mission, "cuzdan", wallet);
            var us = Bul(scene, "UsBolgesi");
            if (us == null)
            {
                us = Yeni(scene, "UsBolgesi");
                var runway = Bul(scene, "Runway");
                Vector3 pos = runway != null ? runway.transform.position : plane.transform.position;
                pos.y = Zemin(scene, pos); us.transform.position = pos;
            }
            Undo.RecordObject(us, "Us layer"); us.layer = layer;
            var baseBox = Ekle<BoxCollider>(us); Undo.RecordObject(baseBox, "Us trigger");
            baseBox.isTrigger = true; baseBox.enabled = true; baseBox.size = new Vector3(55, 220, 55); baseBox.center = new Vector3(0, 110, 0);
            var baseLogic = Ekle<UsBolgesi>(us); Bagla(baseLogic, "gorev", mission); Bagla(mission, "usBolgesi", baseLogic);
            Undo.RecordObject(us, "Donus fazina kadar pasif"); us.SetActive(false);
            var screen = Ekle<GorevSonuEkrani>(oyun); Bagla(screen, "gorev", mission); Bagla(screen, "ucus", plane.GetComponent<UcusKontrol>());
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Rota4 kaydedilemedi.");
            BuildListesi();
            Debug.Log("Rota4 Asama 1 hazir: " + ScenePath);
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }
    private static GameObject PrefabKur()
    {
        string path = Folder + "/KesifHedefi.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null) return prefab;
        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            var go = new GameObject("KesifHedefi", typeof(BoxCollider), typeof(KesifHedefi));
            SceneManager.MoveGameObjectToScene(go, preview);
            var box = go.GetComponent<BoxCollider>(); box.isTrigger = true;
            box.size = new Vector3(30, 180, 30); box.center = new Vector3(0, 90, 0);
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            SceneManager.MoveGameObjectToScene(marker, preview); marker.name = "KesifIsareti";
            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.transform.SetParent(go.transform, false); marker.transform.localPosition = new Vector3(0, 8, 0);
            marker.transform.localScale = new Vector3(12, 16, 12);
            string matPath = Folder + "/KesifIsareti.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.SetColor("_BaseColor", new Color(1, .55f, .1f)); AssetDatabase.CreateAsset(mat, matPath);
            }
            marker.GetComponent<Renderer>().sharedMaterial = mat;
            return PrefabUtility.SaveAsPrefabAsset(go, path);
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
    }
    private static void BuildListesi()
    {
        EditorBuildSettings.scenes = EkleSahne(EditorBuildSettings.scenes);
        var profile = BuildProfile.GetActiveBuildProfile();
        if (profile != null && profile.overrideGlobalScenes)
        {
            Undo.RecordObject(profile, "Rota4 build sahnesi"); profile.scenes = EkleSahne(profile.scenes);
            EditorUtility.SetDirty(profile); AssetDatabase.SaveAssetIfDirty(profile);
        }
    }
    private static EditorBuildSettingsScene[] EkleSahne(EditorBuildSettingsScene[] scenes)
    {
        var list = scenes.ToList(); var found = list.Find(s => s.path == ScenePath);
        if (found == null) list.Add(new EditorBuildSettingsScene(ScenePath, true)); else found.enabled = true;
        return list.ToArray();
    }
    private static float Zemin(Scene s, Vector3 p)
    {
        foreach (var t in s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Terrain>(true)))
        {
            if (t.terrainData == null) continue;
            Vector3 local = p - t.transform.position; Vector3 size = t.terrainData.size;
            if (local.x >= 0 && local.z >= 0 && local.x <= size.x && local.z <= size.z) return t.SampleHeight(p) + t.transform.position.y;
        }
        return 0;
    }
    private static GameObject Bul(Scene s, string n) => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == n)?.gameObject;
    private static T Ekle<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>(); if (c == null) { Undo.AddComponent<T>(go); c = go.GetComponent<T>(); }
        if (c == null) throw new InvalidOperationException(typeof(T).Name + " eklenemedi."); return c;
    }
    private static void Ayarla<T>(GameObject go, bool on, bool add = true) where T : Behaviour
    { var b = go.GetComponent<T>(); if (b == null && add) b = Ekle<T>(go); if (b != null) { Undo.RecordObject(b, "Rota4 mod"); b.enabled = on; } }
    private static void Bagla(UnityEngine.Object obj, string field, UnityEngine.Object value)
    { var so = new SerializedObject(obj); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedProperties(); }
    private static GameObject Yeni(Scene s, string name)
    { var go = new GameObject(name); SceneManager.MoveGameObjectToScene(go, s); Undo.RegisterCreatedObjectUndo(go, name); return go; }
}
