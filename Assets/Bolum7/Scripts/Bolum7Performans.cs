using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bölüm 7 · kare bütçesi: profilleyicinin sayaçlarını oyun içinde okur.
// Ana iş parçacığının kare süresi (ms), çöp (GC) ayırması, çizim çağrısı ve işlerin süresi (BehaviourUpdate, fizik, çizim…).
// F3: ekranın sol altında kare süresi grafiği ve en pahalı iş. Bütçe: 60 kare için 16,6 ms, 30 kare için 33,3 ms.
[DisallowMultipleComponent]
public sealed class Bolum7Performans : MonoBehaviour
{
    public Bolum5Gorev gorev;
    public const float Butce60 = 1000f / 60f, Butce30 = 1000f / 30f;
    [Tooltip("Son kaç kare tutulur.")] public int pencere = 300;

    public bool Gorunur { get; set; }
    readonly Queue<float> kareler = new Queue<float>();
    ProfilerRecorder anaIs, gc, cizim, toplu;
    readonly Dictionary<string, ProfilerRecorder> isler = new Dictionary<string, ProfilerRecorder>();
    static readonly (ProfilerCategory kat, string ad, string turkce)[] Isler =
    {
        (ProfilerCategory.Scripts, "BehaviourUpdate", "betikler (Update)"),
        (ProfilerCategory.Scripts, "FixedBehaviourUpdate", "betikler (FixedUpdate)"),
        (ProfilerCategory.Scripts, "LateBehaviourUpdate", "betikler (LateUpdate)"),
        (ProfilerCategory.Physics, "Physics.Simulate", "fizik"),
        (ProfilerCategory.Render, "PostLateUpdate.FinishFrameRendering", "çizim (kare sonu)"),
        (ProfilerCategory.Render, "Camera.Render", "kamera çizimi"),
        (ProfilerCategory.Particles, "ParticleSystem.Update", "parçacıklar"),
        (ProfilerCategory.Gui, "Canvas.SendWillRenderCanvases", "arayüz (UGUI)"),
        (ProfilerCategory.Memory, "GC.Collect", "çöp toplama"),
    };
    Text yazi; RawImage grafik; Texture2D grafikDoku;

    void OnEnable()
    {
        anaIs = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
        gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        cizim = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        toplu = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        foreach (var i in Isler) isler[i.turkce] = ProfilerRecorder.StartNew(i.kat, i.ad, 15);
    }
    void OnDisable()
    {
        anaIs.Dispose(); gc.Dispose(); cizim.Dispose(); toplu.Dispose();
        foreach (var r in isler.Values) r.Dispose(); isler.Clear();
    }

    /// <summary>Bu karenin süresi (ms): ana iş parçacığı sayacı geçerliyse o, değilse gerçek kare süresi.</summary>
    public float KareMs => anaIs.Valid && anaIs.LastValue > 0 ? anaIs.LastValue / 1e6f : Time.unscaledDeltaTime * 1000f;
    public long GcBayt => gc.Valid ? gc.LastValue : 0;
    public long CizimCagrisi => cizim.Valid ? cizim.LastValue : 0;
    public long TopluCizim => toplu.Valid ? toplu.LastValue : 0;
    public IEnumerable<float> Kareler => kareler;

    /// <summary>Ölçülebilen işler ve bu karedeki süreleri (ms), pahalıdan ucuza.</summary>
    public List<(string ad, float ms)> IsSureleri()
    {
        var l = new List<(string, float)>();
        foreach (var kv in isler) if (kv.Value.Valid && kv.Value.Count > 0) l.Add((kv.Key, kv.Value.LastValue / 1e6f));
        return l.OrderByDescending(x => x.Item2).ToList();
    }

    void Update()
    {
        kareler.Enqueue(KareMs); while (kareler.Count > pencere) kareler.Dequeue();
        if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame) Gorunur = !Gorunur;
        if (Gorunur) Ciz();
        else if (yazi != null) yazi.transform.parent.gameObject.SetActive(false);
    }

    public string Ozet()
    {
        if (kareler.Count == 0) return "";
        var s = kareler.OrderBy(x => x).ToList();
        float ort = s.Average(), p95 = s[Mathf.Clamp((int)(s.Count * .95f), 0, s.Count - 1)], enKotu = s[s.Count - 1];
        var en = IsSureleri().FirstOrDefault();
        return $"KARE {ort:0.0} ms ort · %95 {p95:0.0} · en kötü {enKotu:0.0} ms · bütçe 16,6/33,3\nEN PAHALI İŞ: {en.ad} {en.ms:0.00} ms · GC {GcBayt / 1024f:0.0} KB/kare · çizim çağrısı {CizimCagrisi}";
    }

    void Ciz()
    {
        if (yazi == null)
        {
            var hud = FindFirstObjectByType<Bolum5HUD>(); if (hud == null) return;
            var kok = new GameObject("Bolum7Performans", typeof(RectTransform), typeof(Image)); kok.transform.SetParent(hud.transform, false);
            var r = (RectTransform)kok.transform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 0); r.anchoredPosition = new Vector2(-40, 360); r.sizeDelta = new Vector2(420, 130); // sağda, radar ile bomba kamerası yazısı arasında
            kok.GetComponent<Image>().color = new Color(0, 0, 0, .6f);
            var g = new GameObject("Grafik", typeof(RectTransform), typeof(RawImage)); g.transform.SetParent(kok.transform, false);
            var gr = (RectTransform)g.transform; gr.anchorMin = new Vector2(0, 0); gr.anchorMax = new Vector2(1, 0); gr.pivot = new Vector2(.5f, 0); gr.anchoredPosition = new Vector2(0, 6); gr.sizeDelta = new Vector2(-12, 70);
            grafik = g.GetComponent<RawImage>(); grafikDoku = new Texture2D(150, 60, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; grafik.texture = grafikDoku;
            var y = new GameObject("Yazi", typeof(RectTransform)); y.transform.SetParent(kok.transform, false);
            var yr = (RectTransform)y.transform; yr.anchorMin = new Vector2(0, 1); yr.anchorMax = new Vector2(1, 1); yr.pivot = new Vector2(.5f, 1); yr.anchoredPosition = new Vector2(0, -4); yr.sizeDelta = new Vector2(-12, 46);
            yazi = y.AddComponent<Text>(); yazi.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); yazi.fontSize = 13; yazi.color = Color.white; yazi.raycastTarget = false;
        }
        yazi.transform.parent.gameObject.SetActive(true);
        yazi.text = Ozet();
        // Grafik: her sütun bir kare; çizgiler 16,6 ve 33,3 ms
        var px = new Color[150 * 60]; var dizi = kareler.ToArray(); int bas = Mathf.Max(0, dizi.Length - 150);
        for (int i = 0; i < 150 && bas + i < dizi.Length; i++)
        {
            float ms = dizi[bas + i]; int boy = Mathf.Clamp((int)(ms / 40f * 60), 1, 60);
            Color c = ms > Butce30 ? new Color(1, .2f, .15f) : ms > Butce60 ? new Color(1, .8f, .2f) : new Color(.4f, .9f, .4f);
            for (int j = 0; j < boy; j++) px[j * 150 + i] = c;
        }
        int c60 = (int)(Butce60 / 40f * 60), c30 = (int)(Butce30 / 40f * 60);
        for (int i = 0; i < 150; i += 2) { px[c60 * 150 + i] = Color.white; px[Mathf.Min(59, c30) * 150 + i] = new Color(1, .4f, .4f); }
        grafikDoku.SetPixels(px); grafikDoku.Apply();
    }
}
