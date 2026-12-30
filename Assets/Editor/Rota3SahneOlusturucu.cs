using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class Rota3SahneOlusturucu
{
    public const string ScenePath = "Assets/Generated/Rota3/Rota3.unity";

    [MenuItem("Hangar 01/Rota3 Sahnesini Olustur")]
    public static void Olustur()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Once Play modundan cikin.");
        string source = KaynakBul();
        var actions = GirdileriKur();
        actions = GirdileriKur(true);
        if (!AssetDatabase.IsValidFolder("Assets/Generated"))
            AssetDatabase.CreateFolder("Assets", "Generated");
        if (!AssetDatabase.IsValidFolder("Assets/Generated/Rota3"))
            AssetDatabase.CreateFolder("Assets/Generated", "Rota3");
        if (!File.Exists(ScenePath) && !AssetDatabase.CopyAsset(source, ScenePath))
            throw new InvalidOperationException("Rota2 kopyalanamadi.");

        Scene previous = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        try
        {
            var plane = Bul(scene, "Nu_D36");
            var camera = Bul(scene, "Main Camera");
            if (plane == null || camera == null)
                throw new InvalidOperationException("Nu_D36 veya Main Camera bulunamadi.");
            Undo.SetCurrentGroupName("Rota3 kurulumu");
            Kapat<HedefeGit>(plane);
            Kapat<UcakKontrol>(plane);
            Kapat<GercekciUcakKontrol>(plane);
            var body = plane.GetComponent<Rigidbody>();
            if (body != null)
            {
                Undo.RecordObject(body, "Rota3 transform ucusu");
                body.isKinematic = true;
                body.useGravity = false;
            }
            var input = Ekle<PlayerInput>(plane);
            Undo.RecordObject(input, "Rota3 PlayerInput");
            input.actions = actions;
            input.defaultActionMap = "Ucus";
            input.notificationBehavior = PlayerNotifications.SendMessages;
            input.enabled = true;
            Ac(Ekle<UcusKontrol>(plane));
            var health = Ekle<Saglik>(plane);
            Ac(health);
            var observer = Ekle<CanYazisi>(plane);
            Referans(observer, "saglik", health);
            Ac(observer);
            Ac(Ekle<HasarTesti>(plane));
            var experiment = Ekle<DeltaTimeDeneyi>(plane);
            Undo.RecordObject(experiment, "Deneyi kapat");
            experiment.enabled = false;
            Kapat<UcakTakipKamerasi>(camera);
            if (camera.transform.parent != null)
                Undo.SetTransformParent(camera.transform, null, "Kamerayi ayir");
            var follow = Ekle<TakipKamerasi>(camera);
            Referans(follow, "hedef", plane.transform);
            Ac(follow);
            ModKur(scene, false, actions);
            Undo.RecordObject(camera.transform, "Kamera baslangici");
            camera.transform.position = plane.transform.TransformPoint(new Vector3(0, 3.2f, -11));
            camera.transform.LookAt(plane.transform.position + plane.transform.up * 1.2f, plane.transform.up);
            Rota3GorselKurulum.Kur(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException("Rota3 kaydedilemedi.");
            Debug.Log("Rota3 hazir: " + ScenePath + " | Ucus: S/W, A/D, Q/E, Down/Up; Send Messages.");
        }
        finally
        {
            // Acik Rota2/FlightGame ve kaydedilmemis duzenlemelerini koru.
            if (opened) EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }

    private static string KaynakBul()
    {
        var candidates = AssetDatabase.FindAssets("Rota2 t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetFileNameWithoutExtension(p) == "Rota2")
            .OrderBy(p => p == "Assets/Generated/Rota2/Rota2.unity" ? 0 : 1);
        foreach (string path in candidates)
        {
            Scene preview = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                if (Bul(preview, "Nu_D36") != null && Bul(preview, "Main Camera") != null)
                    return path;
            }
            finally { EditorSceneManager.ClosePreviewScene(preview); }
        }
        throw new InvalidOperationException("Ucak ve kamera iceren Rota2 bulunamadi.");
    }

    [MenuItem("Hangar 01/Rota3/Foy Kontrol Modu")]
    public static void FoyModu() => ModSec(false);

    [MenuItem("Hangar 01/Rota3/Kolay Kontrol Modu")]
    public static void KolayModu() => ModSec(true);

    private static void ModSec(bool kolay)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Modu Play disinda secin.");
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            throw new InvalidOperationException("Once Assets/Generated/Rota3/Rota3.unity sahnesini acin.");
        var actions = GirdileriKur();
        actions = GirdileriKur(true);
        ModKur(scene, kolay, actions);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void ModKur(Scene scene, bool kolay, InputActionAsset actions)
    {
        var plane = Bul(scene, "Nu_D36");
        var camera = Bul(scene, "Main Camera");
        if (plane == null || camera == null) throw new InvalidOperationException("Ucak/kamera eksik.");
        var input = Ekle<PlayerInput>(plane);
        Undo.RecordObject(input, "Kontrol modu");
        input.actions = actions;
        input.notificationBehavior = PlayerNotifications.SendMessages;
        input.defaultActionMap = kolay ? "UcusKolay" : "Ucus";
        input.enabled = true;
        var lesson = Ekle<UcusKontrol>(plane);
        var easy = Ekle<KolayUcusKontrol>(plane);
        Undo.RecordObject(lesson, "Foy kontrolu"); lesson.enabled = !kolay;
        Undo.RecordObject(easy, "Kolay kontrol"); easy.enabled = kolay;
        Kapat<HedefeGit>(plane); Kapat<UcakKontrol>(plane);
        Kapat<GercekciUcakKontrol>(plane); Kapat<DeltaTimeDeneyi>(plane);
        var health = Ekle<Saglik>(plane); Ac(health);
        var observer = Ekle<CanYazisi>(plane); Referans(observer, "saglik", health); Ac(observer);
        var damage = Ekle<HasarTesti>(plane); Referans(damage, "saglik", health); Ac(damage);
        foreach (var prop in plane.GetComponentsInChildren<PervaneDondur>(true)) Ac(prop);
        Kapat<UcakTakipKamerasi>(camera);
        if (camera.transform.parent != null) Undo.SetTransformParent(camera.transform, null, "Kamerayi ayir");
        var follow = Ekle<TakipKamerasi>(camera);
        var stable = Ekle<TakipKamerasiStabil>(camera);
        Referans(follow, "hedef", plane.transform); Referans(stable, "hedef", plane.transform);
        Undo.RecordObject(follow, "Foy kamera"); follow.enabled = !kolay;
        Undo.RecordObject(stable, "Stabil kamera"); stable.enabled = kolay;
    }

    private static InputActionAsset GirdileriKur(bool kolay = false)
    {
        string[] paths = AssetDatabase.FindAssets("InputSystem_Actions")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetFileName(p) == "InputSystem_Actions.inputactions").ToArray();
        if (paths.Length != 1) throw new InvalidOperationException("Tek bir InputSystem_Actions asset'i bekleniyor.");
        string path = paths[0];
        string originalJson = File.ReadAllText(path);
        var copy = InputActionAsset.FromJson(originalJson);
        try
        {
            string mapName = kolay ? "UcusKolay" : "Ucus";
            var map = copy.FindActionMap(mapName, false);
            bool changed = map == null;
            if (map == null) map = copy.AddActionMap(mapName);
            string[] names = kolay ? new[] { "Gaz", "Yunuslama", "Donus", "Yatis" } : new[] { "Yunuslama", "Yatis", "Sapma", "Gaz" };
            string[] negative = kolay ? new[] { "s", "downArrow", "a", "q" } : new[] { "s", "a", "q", "downArrow" };
            string[] positive = kolay ? new[] { "w", "upArrow", "d", "e" } : new[] { "w", "d", "e", "upArrow" };
            if (map.actions.Any(a => !names.Contains(a.name)))
                throw new InvalidOperationException("Ucus map'inde farkli action var; mevcut veri silinmedi.");
            for (int i = 0; i < names.Length; i++)
            {
                var action = map.FindAction(names[i], false);
                if (action == null)
                {
                    action = map.AddAction(names[i], InputActionType.Value);
                    action.expectedControlType = "Axis";
                    action.AddCompositeBinding("1DAxis")
                        .With("Negative", "<Keyboard>/" + negative[i])
                        .With("Positive", "<Keyboard>/" + positive[i]);
                    changed = true;
                }
                else if (action.type != InputActionType.Value || action.expectedControlType != "Axis" ||
                    action.bindings.Count != 3 || !action.bindings[0].isComposite ||
                    action.bindings[1].path != "<Keyboard>/" + negative[i] ||
                    action.bindings[2].path != "<Keyboard>/" + positive[i])
                    throw new InvalidOperationException("Mevcut Ucus binding'i farkli; korunarak islem durduruldu: " + names[i]);
            }
            if (changed)
            {
                // Only replace/add Ucus. Preserve every field of all other maps
                // instead of letting Input System reserialize their defaults.
                var original = JObject.Parse(originalJson);
                var maps = (JArray)original["maps"];
                var newMap = JObject.Parse(copy.ToJson())["maps"].First(m => (string)m["name"] == mapName);
                var oldMap = maps.FirstOrDefault(m => (string)m["name"] == mapName);
                if (oldMap == null) maps.Add(newMap.DeepClone());
                else oldMap.Replace(newMap.DeepClone());
                File.WriteAllText(path, original.ToString());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(copy); }
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
    }

    private static GameObject Bul(Scene scene, string name) => scene.GetRootGameObjects()
        .SelectMany(r => r.GetComponentsInChildren<Transform>(true))
        .Where(t => t.name == name).OrderBy(t => t.parent == null ? 0 : 1)
        .Select(t => t.gameObject).FirstOrDefault();
    private static T Ekle<T>(GameObject go) where T : Component
    {
        var component = go.GetComponent<T>();
        if (component == null)
        {
            Undo.AddComponent<T>(go);
            component = go.GetComponent<T>();
        }
        if (component == null) throw new InvalidOperationException(go.name + ": " + typeof(T).Name + " eklenemedi.");
        return component;
    }
    private static void Ac(Behaviour b) { Undo.RecordObject(b, "Bileseni ac"); b.enabled = true; }
    private static void Kapat<T>(GameObject go) where T : Behaviour
    {
        foreach (var b in go.GetComponents<T>()) { Undo.RecordObject(b, "Bileseni kapat"); b.enabled = false; }
    }
    private static void Referans(UnityEngine.Object owner, string field, UnityEngine.Object value)
    {
        var so = new SerializedObject(owner);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedProperties();
    }
}
