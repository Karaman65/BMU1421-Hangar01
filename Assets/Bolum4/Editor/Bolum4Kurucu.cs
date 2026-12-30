using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Bölüm 4 · Kurşun Dağları sahne kurucusu.
// Bölüm 3 sahnesinin kopyasından başlar: uçak, kontroller, kamera ve kokpit aynen kalır;
// gece dünyası kapatılır, yerine dağlık arazi, ray, tren, üç ateş bölgesi, üs ve güvenli bölge kurulur.
// Hazır asset geldiğinde her prefab'ın "Model" çocuğunu indirilen modelle değiştirmek yeterlidir.
public static class Bolum4Kurucu
{
    public const string Folder = "Assets/Bolum4";
    public const string ScenePath = Bolum4Menu.ScenePath;
    const string Mat = Folder + "/Malzemeler", Pre = Folder + "/Prefablar", Ara = Folder + "/Arazi", Mod = Folder + "/Modeller";
    const float RayY = 30.35f, Zemin = 30f, AraziBoyu = 5200f, AraziAlt = -20f, AraziYukseklik = 640f;
    static readonly Vector2 UsMerkez = new Vector2(-1950, -1900);

    // Güvenli bölgeye varış süresi (saniye). Hat, tren ~100 km/sa ile bu sürede varacak kadar kısadır.
    public const float YolculukSn = 60f;
    const float HatOlcegi = .263f; // ilk 5 dakikalık hattın kalkış noktası çevresinde küçültülmüş hali
    public static readonly Vector3[] Hat = Kucult(new[]
    {
        new Vector3(-1900, RayY, -1500), new Vector3(-1300, RayY, -1250), new Vector3(-800, RayY, -700),
        new Vector3(-950, RayY, -50), new Vector3(-500, RayY, 600), new Vector3(200, RayY, 750),
        new Vector3(750, RayY, 250), new Vector3(1350, RayY, 450), new Vector3(1750, RayY, 1250),
        new Vector3(1900, RayY, 1900)
    });
    static Vector3[] Kucult(Vector3[] h) => h.Select(p => new Vector3(h[0].x + (p.x - h[0].x) * HatOlcegi, p.y, h[0].z + (p.z - h[0].z) * HatOlcegi)).ToArray();
    // Ateş bölgelerinin yolculuk oranı olarak aralıkları (5 dakikalık haritada 0:40-1:25, 1:55-2:50, 3:20-4:15).
    static readonly Vector2[] BolgeSaat = { new Vector2(40, 85) / 300f * YolculukSn, new Vector2(115, 170) / 300f * YolculukSn, new Vector2(200, 255) / 300f * YolculukSn };

    static T[] All<T>(Scene s) where T : Component => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

    [MenuItem("Hangar 01/Bolum4/Kursun Daglari Sahnesini Olustur")]
    public static void Olustur()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Önce Play modundan çık.");
        if (SceneManager.GetActiveScene().isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Klasorler();
        if (File.Exists(ScenePath)) AssetDatabase.DeleteAsset(ScenePath);
        if (!AssetDatabase.CopyAsset(Rota7Menu.ScenePath, ScenePath)) throw new Exception("Bölüm 3 sahnesi kopyalanamadı: " + Rota7Menu.ScenePath);
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // ---- Bölüm 3'ten devralınan uçak, kokpit ve bağlantılar
        var r7 = All<Rota7Gorev>(scene).Single();
        var r7hud = All<Rota7HUD>(scene).Single();
        var eski = All<Rota5GorevYoneticisi>(scene).Single();
        var ucak = r7.ucak; var ucus = r7.ucus; var kaza = r7.kaza; var yuk = r7.yuk;
        var plane = ucak.fizikKoku;
        Mermi dusmanMermisi = r7.toplar.First(t => t != null && t.mermiPrefab != null).mermiPrefab;
        var bomba0 = yuk.prefab;
        r7hud.enabled = false;
        var geceKoku = r7.transform.root.gameObject;
        geceKoku.SetActive(false);
        foreach (var t in All<Transform>(scene)) if (t.name.StartsWith("Bolum4")) Object.DestroyImmediate(t.gameObject);

        var kok = new GameObject("Bolum4").transform;
        SceneManager.MoveGameObjectToScene(kok.gameObject, scene);

        // ---- Ray hattı ve arazi
        var rayGo = new GameObject("Ray"); rayGo.transform.SetParent(kok, false);
        var ray = rayGo.AddComponent<Bolum4Ray>(); ray.noktalar = Hat; ray.ornekAdimi = 4; ray.Yenile();
        float L = ray.Uzunluk;

        // Tren boyları ve hız: güvenli bölgeye YolculukSn'de varış.
        float[] boylar = { 15f, 13.5f, 13.5f, 13.5f }; float bosluk = 1.2f;
        float s0 = boylar.Sum() + bosluk * (boylar.Length - 1) + 2f, hiz = (L - s0) / YolculukSn;
        Func<float, float> S = t => s0 + hiz * t;
        var araliklar = BolgeSaat.Select(b => new Vector2(S(b.x), S(b.y))).ToArray();
        Vector2 vadukt = new Vector2(S(122 / 300f * YolculukSn), S(162 / 300f * YolculukSn));
        // Bölge içinde oran (0 = bölge başı, 1 = sonu) → hat mesafesi
        Func<int, float, float> Z = (b, oran) => Mathf.Lerp(araliklar[b].x, araliklar[b].y, oran);

        var terrain = Arazi(kok, ray, vadukt);
        RayMesh(rayGo.transform, ray, vadukt);
        Viyaduk(kok, ray, vadukt);

        // ---- Tren
        var trenGo = new GameObject("Tren"); trenGo.transform.SetParent(kok, false);
        var trenSaglik = trenGo.AddComponent<Saglik>();
        SetInt(trenSaglik, "enCokCan", 200);
        var tren = trenGo.AddComponent<Bolum4Tren>();
        tren.ray = ray; tren.bosluk = bosluk; tren.yolculukSuresi = YolculukSn; tren.rayUstu = .3f;
        tren.araclar = new Transform[boylar.Length]; tren.aracBoylari = boylar;
        tren.araclar[0] = Lokomotif(trenGo.transform, boylar[0]);
        for (int i = 1; i < boylar.Length; i++) tren.araclar[i] = Vagon(trenGo.transform, "Vagon_" + i, boylar[i], i);
        tren.BasaKoy();

        // ---- İstasyon, güvenli bölge, üs
        var istasyon = Istasyon(kok, "KalkisIstasyonu", ray, 30, false);
        var guvenli = Istasyon(kok, "GuvenliBolge", ray, L - 40, true);
        var us = Us(kok);

        // ---- Düşmanlar: her tür kendi prefab'ından
        var tankP = TankPrefab(dusmanMermisi); var aaP = UcaksavarPrefab(dusmanMermisi); var ucakP = DusmanUcakPrefab(dusmanMermisi);
        var dusKok = new GameObject("Dusmanlar").transform; dusKok.SetParent(kok, false);
        var liste = new List<Bolum4Dusman>();
        Func<Bolum4Dusman, float, float, float, int, string, Bolum4Dusman> Koy = (p, s, yan, ileri, bolge, ad) =>
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(p.gameObject, scene); go.name = ad; go.transform.SetParent(dusKok, true);
            Vector3 yon = ray.Yon(s), sag = Vector3.Cross(Vector3.up, yon).normalized;
            Vector3 pos = ray.Konum(s) + sag * yan + yon * ileri; pos.y = terrain.SampleHeight(pos) + terrain.transform.position.y;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.LookRotation(-sag, Vector3.up);
            var d = go.GetComponent<Bolum4Dusman>(); d.bolge = bolge; d.belirmeS = araliklar[bolge].x - hiz * 4;
            liste.Add(d); return d;
        };
        // Her türden 2 düşman; hiçbiri yan yana değil (her biri ayrı bir bomba ister).
        // Bölge 1 · Dar Vadi: 1 tank, 1 uçaksavar (hattın iki yanında)
        Koy(tankP, Z(0, .34f), 55, 0, 0, "Tank_1");
        Koy(aaP, Z(0, .2f), -70, 0, 0, "Ucaksavar_1");
        // Bölge 2 · Viyadük: 1 uçaksavar, 1 düşman uçağı (1. dalga)
        Koy(aaP, vadukt.x - 40, 90, 0, 1, "Ucaksavar_2");
        var u1 = Koy(ucakP, Z(1, .17f), 0, 0, 1, "DusmanUcak_1");
        // Bölge 3 · Son Viraj: 1 tank, 1 düşman uçağı (2. dalga)
        Koy(tankP, Z(2, .34f), -55, 0, 2, "Tank_2");
        var u2 = Koy(ucakP, Z(2, .15f), 0, 0, 2, "DusmanUcak_2");
        foreach (var u in new[] { u1, u2 }) { u.belirmeS = u.bolge == 1 ? araliklar[1].x : araliklar[2].x; var p = u.transform.position; p.y += 300; u.transform.position = p; }

        // ---- Görev
        var gorevGo = new GameObject("Gorev"); gorevGo.transform.SetParent(kok, false);
        var gorev = gorevGo.AddComponent<Bolum4Gorev>();
        gorev.ucus = ucus; gorev.ucak = ucak; gorev.kaza = kaza; gorev.yuk = yuk; gorev.tren = tren; gorev.us = us; gorev.guvenliBolge = guvenli;
        gorev.dusmanlar = liste.ToArray(); gorev.bolgeAraliklari = araliklar; gorev.ucakEnCokCan = 100;
        tren.gorev = gorev;
        foreach (var d in liste) { d.gorev = gorev; d.mermiPrefab = dusmanMermisi; EditorUtility.SetDirty(d); }

        // ---- Uçak: Bölüm 3'teki uçak; trenin üstünde, havada başlar
        Vector3 basla = ray.Konum(s0 + 80) + Vector3.up * 115;
        plane.SetPositionAndRotation(basla, Quaternion.LookRotation(ray.Yon(s0 + 80), Vector3.up));
        SetInt(ucak.saglik, "enCokCan", 100);
        ucak.zeminMaskesi = 1 | (1 << LayerMask.NameToLayer("Arazi"));
        kaza.runway = us; kaza.waterSurface = null; kaza.enabled = true;
        yuk.enabled = true; yuk.gorev = null; yuk.rota5Gorev = null;
        yuk.prefab = BombaPrefab(bomba0);
        var silah = plane.GetComponent<Rota5KanatSilahlari>();
        silah.enabled = true; silah.gorev = eski; eski.enabled = false;
        if (silah.parlamalar != null) foreach (var ps in silah.parlamalar) if (ps != null)
        {
            var m = ps.main; m.startSize = 1.1f; m.startLifetime = .06f; m.maxParticles = 4; m.startColor = new Color(2.2f, 1.4f, .45f);
            EditorUtility.SetDirty(ps);
        }
        var cephane = Ekle<Bolum4Cephane>(plane.gameObject); cephane.silah = silah; cephane.bomba = yuk; cephane.mermiSiniri = 1200; cephane.bombaSiniri = 10;
        gorev.cephane = cephane;
        var dumanGo = plane.Find("Bolum4MotorDumani")?.gameObject ?? new GameObject("Bolum4MotorDumani");
        dumanGo.transform.SetParent(plane, false); dumanGo.transform.localPosition = new Vector3(0, 1.05f, 1.7f); dumanGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
        var motorDumani = Duman(dumanGo, false, .16f, 2.2f, new Vector2(.5f, .9f), 2.6f, 14);
        var dm = Ekle<Bolum4Duman>(plane.gameObject); dm.saglik = ucak.saglik; dm.duman = motorDumani; dm.enCokCan = 100;
        var efekt = All<Rota5IsabetEfektleri>(scene).FirstOrDefault(); if (efekt != null) efekt.enabled = true;

        // ---- Kokpit ve HUD
        var hud = Ekle<Bolum4HUD>(r7hud.gameObject);
        hud.gorev = gorev; hud.kokpit = r7hud.kokpit; hud.kamera = r7hud.kamera; hud.dalis = r7hud.dalis;
        hud.sonuc = r7hud.sonuc; hud.baslik = r7hud.baslik; hud.aciklama = r7hud.aciklama; hud.istatistik = r7hud.istatistik;
        hud.tekrar = r7hud.tekrar; hud.menu = r7hud.menu; hud.hedef = r7hud.hedef; hud.hedefYazi = r7hud.hedefYazi;
        if (hud.sonuc != null) hud.sonuc.SetActive(false);
        foreach (var text in r7hud.GetComponentsInChildren<UnityEngine.UI.Text>(true))
        {
            if (text.name == "RadarTitle") text.text = "TREN / ÜS - 1000 m";
            else if (text.name == "Legend") text.text = "◆ TREN   • ÜS";
            else if (text.name == "PhotoControl") text.text = "GÜNDÜZ";
            else if (text.name == "Controls") text.text = "W/S GAZ  |  OKLAR PITCH  |  AD DÖNÜŞ  |  QE ROLL\nF MAKİNELİ  |  B BOMBA  |  V BOMBA KAMERASI  |  SPACE FREN";
            else if (text.text.Contains("BULUT KORİDORU")) text.text = text.text.Replace("BULUT KORİDORU", "KURŞUN DAĞLARI").Replace("/03", "/04").Replace("/ 03", "/ 04");
            EditorUtility.SetDirty(text);
        }
        var reticle = r7hud.transform.Find("GunReticle"); if (reticle != null) reticle.gameObject.SetActive(true);

        // ---- Gündüz ışığı, gökyüzü ve sis
        var gunes = All<Light>(scene).First(l => l.type == LightType.Directional && l.gameObject.activeInHierarchy);
        gunes.intensity = 1.25f; gunes.color = new Color(1f, .93f, .82f); gunes.transform.rotation = Quaternion.Euler(38, -35, 0); gunes.shadows = LightShadows.Soft;
        var sky = Malzeme("Gokyuzu", Color.white, "Skybox/Procedural");
        sky.SetFloat("_SunSize", .035f); sky.SetFloat("_AtmosphereThickness", 1.05f); sky.SetColor("_SkyTint", new Color(.52f, .6f, .72f)); sky.SetColor("_GroundColor", new Color(.36f, .35f, .32f)); sky.SetFloat("_Exposure", 1.15f);
        RenderSettings.skybox = sky; RenderSettings.sun = gunes;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.62f, .68f, .76f); RenderSettings.ambientEquatorColor = new Color(.5f, .5f, .46f); RenderSettings.ambientGroundColor = new Color(.25f, .23f, .2f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 900; RenderSettings.fogEndDistance = 5200; RenderSettings.fogColor = new Color(.66f, .72f, .78f);
        foreach (var cam in All<Camera>(scene))
        {
            if (cam.targetTexture != null) { cam.farClipPlane = Mathf.Max(cam.farClipPlane, 3000); continue; }
            cam.clearFlags = CameraClearFlags.Skybox; cam.farClipPlane = 6000;
            EditorUtility.SetDirty(cam);
        }

        foreach (var o in new Object[] { gorev, tren, ucak, ucak.saglik, yuk, kaza, silah, cephane, dm, hud, gunes }) EditorUtility.SetDirty(o);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        SahneListesi();
        MenuyeEkle();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log($"Bölüm 4 hazır: hat {L:0} m, tren {hiz * 3.6f:0} km/sa, düşman {liste.Count} (4 tank, 4 uçaksavar, 4 uçak). Sahne: {ScenePath}");
    }

    // ================= Yardımcılar

    static void Klasorler()
    {
        foreach (var p in new[] { Folder, Mat, Pre, Ara, Mod })
        {
            if (AssetDatabase.IsValidFolder(p)) continue;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(p).Replace('\\', '/'), Path.GetFileName(p));
        }
    }

    static T Ekle<T>(GameObject g) where T : Component { var c = g.GetComponent<T>(); return c != null ? c : g.AddComponent<T>(); }

    static void SetInt(Object o, string prop, int v) { var so = new SerializedObject(o); so.FindProperty(prop).intValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    static Material Malzeme(string ad, Color renk, string shader = "Universal Render Pipeline/Lit", float parlaklik = .15f, float metal = 0)
    {
        string path = Mat + "/" + ad + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", parlaklik);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        m.enableInstancing = true; // aynı ağın kopyaları tek çizim çağrısında
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Parca(Transform parent, string ad, PrimitiveType tur, Vector3 pos, Vector3 boyut, Material m, Vector3 euler = default)
    {
        var go = GameObject.CreatePrimitive(tur); go.name = ad;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localEulerAngles = euler; go.transform.localScale = boyut;
        go.GetComponent<Renderer>().sharedMaterial = m;
        return go;
    }

    static Texture2D Doku(string ad, Color a, Color b, float olcek, int boyut = 128, int tohum = 1)
    {
        string path = Ara + "/" + ad + ".asset";
        var old = AssetDatabase.LoadAssetAtPath<Texture2D>(path); if (old != null) AssetDatabase.DeleteAsset(path);
        var t = new Texture2D(boyut, boyut, TextureFormat.RGBA32, true) { name = ad, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        var px = new Color[boyut * boyut];
        for (int y = 0; y < boyut; y++) for (int x = 0; x < boyut; x++)
        {
            // Döşenebilir gürültü: iki periyodik Perlin katmanı
            float u = x / (float)boyut, v = y / (float)boyut, n = 0, amp = .6f, f = olcek;
            for (int o = 0; o < 3; o++)
            {
                float nx = Mathf.PerlinNoise(tohum * 13 + u * f, tohum * 7 + v * f), nw = Mathf.PerlinNoise(tohum * 13 + (u - 1) * f, tohum * 7 + v * f);
                float nh = Mathf.PerlinNoise(tohum * 13 + u * f, tohum * 7 + (v - 1) * f), nwh = Mathf.PerlinNoise(tohum * 13 + (u - 1) * f, tohum * 7 + (v - 1) * f);
                n += amp * Mathf.Lerp(Mathf.Lerp(nx, nw, u), Mathf.Lerp(nh, nwh, u), v); amp *= .5f; f *= 2;
            }
            px[y * boyut + x] = Color.Lerp(a, b, Mathf.Clamp01(n * 1.15f - .05f));
        }
        t.SetPixels(px); t.Apply(true, false);
        AssetDatabase.CreateAsset(t, path);
        return t;
    }

    static TerrainLayer Katman(string ad, Texture2D t, float tile)
    {
        string path = Ara + "/" + ad + ".terrainlayer";
        var l = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
        if (l == null) { l = new TerrainLayer(); AssetDatabase.CreateAsset(l, path); }
        l.diffuseTexture = t; l.tileSize = new Vector2(tile, tile); l.smoothness = .05f; l.metallic = 0;
        EditorUtility.SetDirty(l); return l;
    }

    static float Puruz(float x, float z)
    {
        float n = 0, amp = 1, f = 1f / 1100f, tot = 0;
        for (int o = 0; o < 5; o++)
        {
            float p = Mathf.PerlinNoise(x * f + 31.7f + o * 17, z * f + 11.3f + o * 5);
            if (o < 2) p = 1 - Mathf.Abs(2 * p - 1); // sırt
            n += p * amp; tot += amp; amp *= .5f; f *= 2.05f;
        }
        return n / tot;
    }

    static Terrain Arazi(Transform kok, Bolum4Ray ray, Vector2 vadukt)
    {
        const int res = 513;
        string path = Ara + "/KursunDaglari.asset";
        if (AssetDatabase.LoadAssetAtPath<TerrainData>(path) != null) AssetDatabase.DeleteAsset(path);
        var td = new TerrainData { heightmapResolution = res, alphamapResolution = 512, baseMapResolution = 1024 };
        td.size = new Vector3(AraziBoyu, AraziYukseklik, AraziBoyu);
        var kaba = Bolum4Ray.Ornekle(ray.noktalar, 20, out var kum);
        Vector2 son = new Vector2(Hat[Hat.Length - 1].x, Hat[Hat.Length - 1].z);
        var h = new float[res, res];
        for (int iz = 0; iz < res; iz++)
            for (int ix = 0; ix < res; ix++)
            {
                float x = -AraziBoyu / 2 + ix / (float)(res - 1) * AraziBoyu, z = -AraziBoyu / 2 + iz / (float)(res - 1) * AraziBoyu;
                // Hatta en yakın nokta: yatay uzaklık ve hat mesafesi
                float best = float.MaxValue, bs = 0;
                for (int i = 1; i < kaba.Length; i++)
                {
                    Vector2 a = new Vector2(kaba[i - 1].x, kaba[i - 1].z), b = new Vector2(kaba[i].x, kaba[i].z), ab = b - a, ap = new Vector2(x, z) - a;
                    float t = Mathf.Clamp01(Vector2.Dot(ap, ab) / Mathf.Max(.001f, ab.sqrMagnitude));
                    float d = (ap - ab * t).sqrMagnitude;
                    if (d < best) { best = d; bs = Mathf.Lerp(kum[i - 1], kum[i], t); }
                }
                float dist = Mathf.Sqrt(best);
                float dag = 95 + 470 * Mathf.Pow(Puruz(x, z), 1.35f);
                float vadi = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(80, 420, dist));
                // Viyadük: hat burada derin bir boğazın üstünden geçer.
                float bogaz = Mathf.Clamp01(Mathf.Min(Mathf.InverseLerp(vadukt.x - 70, vadukt.x + 10, bs), Mathf.InverseLerp(vadukt.y + 70, vadukt.y - 10, bs)));
                bogaz = Mathf.SmoothStep(0, 1, bogaz) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(140, 360, dist)));
                float taban = Mathf.Lerp(Zemin, -12, bogaz) + Mathf.PerlinNoise(x * .01f, z * .01f) * 1.2f * (1 - bogaz);
                float y = Mathf.Lerp(taban, Mathf.Max(taban, dag), vadi);
                // Üs ve güvenli bölge düzlükleri
                float du = Vector2.Distance(new Vector2(x, z), UsMerkez), dg = Vector2.Distance(new Vector2(x, z), son);
                y = Mathf.Lerp(Zemin, y, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(420, 760, du)));
                y = Mathf.Lerp(Zemin, y, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(260, 560, dg)));
                if (dist < 9 && bogaz < .01f) y = Zemin; // balast altı tam düz
                h[iz, ix] = Mathf.Clamp01((y - AraziAlt) / AraziYukseklik);
            }
        td.SetHeights(0, 0, h);
        var cim = Katman("Cim", Doku("CimDoku", new Color(.27f, .33f, .17f), new Color(.42f, .43f, .24f), 6, 128, 1), 14);
        var kaya = Katman("Kaya", Doku("KayaDoku", new Color(.33f, .31f, .29f), new Color(.55f, .52f, .48f), 9, 128, 2), 22);
        var kar = Katman("Kar", Doku("KarDoku", new Color(.82f, .84f, .86f), new Color(.97f, .97f, .98f), 5, 64, 3), 30);
        td.terrainLayers = new[] { cim, kaya, kar };
        int ar = td.alphamapResolution; var al = new float[ar, ar, 3];
        for (int y = 0; y < ar; y++) for (int x = 0; x < ar; x++)
        {
            float nx = x / (float)(ar - 1), ny = y / (float)(ar - 1);
            float dik = td.GetSteepness(nx, ny), yuk = td.GetInterpolatedHeight(nx, ny) + AraziAlt;
            float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(24, 40, dik));
            float s = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(390, 470, yuk)) * (1 - k * .6f);
            al[y, x, 0] = (1 - k) * (1 - s); al[y, x, 1] = k * (1 - s); al[y, x, 2] = s;
        }
        td.SetAlphamaps(0, 0, al);
        AssetDatabase.CreateAsset(td, path);
        var go = Terrain.CreateTerrainGameObject(td); go.name = "Arazi_KursunDaglari";
        go.transform.SetParent(kok, false); go.transform.position = new Vector3(-AraziBoyu / 2, AraziAlt, -AraziBoyu / 2);
        go.layer = LayerMask.NameToLayer("Arazi");
        var terrain = go.GetComponent<Terrain>();
        terrain.materialTemplate = Malzeme("Arazi", Color.white, "Universal Render Pipeline/Terrain/Lit", 0);
        terrain.heightmapPixelError = 4; terrain.basemapDistance = 1400; terrain.drawInstanced = true;
        terrain.shadowCastingMode = ShadowCastingMode.On;
        // Boğazın dibinde dere
        var su = Parca(kok, "BogazDeresi", PrimitiveType.Cube, Vector3.zero, Vector3.one, Malzeme("Su", new Color(.12f, .25f, .3f), parlaklik: .85f));
        float vm = (vadukt.x + vadukt.y) / 2; Vector3 vp = ray.Konum(vm); su.transform.position = new Vector3(vp.x, -6, vp.z);
        su.transform.rotation = Quaternion.LookRotation(Vector3.Cross(Vector3.up, ray.Yon(vm)));
        su.transform.localScale = new Vector3(40, .5f, 900);
        return terrain;
    }

    static void RayMesh(Transform parent, Bolum4Ray ray, Vector2 vadukt)
    {
        var p = Bolum4Ray.Ornekle(ray.noktalar, 2f, out var kum);
        var v = new List<Vector3>(); var n = new List<Vector3>(); var balast = new List<int>(); var travers = new List<int>(); var raylar = new List<int>();
        Vector3 Sag(int i) { Vector3 d = p[Mathf.Min(p.Length - 1, i + 1)] - p[Mathf.Max(0, i - 1)]; d.y = 0; return Vector3.Cross(Vector3.up, d.normalized); }
        void Serit(List<int> idx, float solX, float sagX, float solY, float sagY, Vector3 normal, bool ters)
        {
            int start = v.Count;
            for (int i = 0; i < p.Length; i++)
            {
                var r = Sag(i); v.Add(p[i] + r * solX + Vector3.up * solY); v.Add(p[i] + r * sagX + Vector3.up * sagY);
                Vector3 nn = normal == Vector3.zero ? Vector3.up : (normal.x * r + normal.y * Vector3.up).normalized; n.Add(nn); n.Add(nn);
            }
            for (int i = 0; i < p.Length - 1; i++)
            {
                int a = start + i * 2, b = a + 1, c = a + 2, d = a + 3;
                if (!ters) { idx.Add(a); idx.Add(c); idx.Add(b); idx.Add(b); idx.Add(c); idx.Add(d); }
                else { idx.Add(a); idx.Add(b); idx.Add(c); idx.Add(b); idx.Add(d); idx.Add(c); }
            }
        }
        // Balast: üstü 3.6 m, yanları 5.4 m'ye açılır
        Serit(balast, -1.8f, 1.8f, 0, 0, Vector3.zero, false);
        Serit(balast, -2.7f, -1.8f, -.5f, 0, new Vector3(-.5f, 1, 0), false);
        Serit(balast, 1.8f, 2.7f, 0, -.5f, new Vector3(.5f, 1, 0), false);
        // İki ray: üst yüz ve iki yan
        foreach (float x in new[] { -.75f, .75f })
        {
            Serit(raylar, x - .05f, x + .05f, .30f, .30f, Vector3.zero, false);
            Serit(raylar, x - .05f, x - .05f, .14f, .30f, new Vector3(-1, 0, 0), true);
            Serit(raylar, x + .05f, x + .05f, .30f, .14f, new Vector3(1, 0, 0), true);
        }
        // Traversler: her 1.4 m'de bir kutu (üst + iki uzun yan)
        for (float s = 0; s < kum[kum.Length - 1]; s += 1.4f)
        {
            Vector3 c = ray.Konum(s), d = ray.Yon(s); d.y = 0; d.Normalize(); var r = Vector3.Cross(Vector3.up, d);
            Vector3 a = c - r * 1.3f, b = c + r * 1.3f, f = d * .13f, u = Vector3.up * .14f;
            int k = v.Count;
            v.AddRange(new[] { a - f + u, b - f + u, a + f + u, b + f + u, a - f, b - f, a + f, b + f });
            n.AddRange(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up, -d, -d, d, d });
            travers.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3, k + 4, k, k + 5, k + 5, k, k + 1, k + 2, k + 6, k + 3, k + 3, k + 6, k + 7 });
        }
        var mesh = new Mesh { name = "RayHatti", indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(v); mesh.SetNormals(n); mesh.subMeshCount = 3;
        mesh.SetTriangles(balast, 0); mesh.SetTriangles(travers, 1); mesh.SetTriangles(raylar, 2);
        mesh.RecalculateBounds();
        string path = Mod + "/RayHatti.asset";
        if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        var go = new GameObject("RayHatti"); go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterials = new[] { Malzeme("Balast", new Color(.43f, .4f, .36f)), Malzeme("Travers", new Color(.24f, .16f, .1f)), Malzeme("Ray", new Color(.5f, .49f, .47f), parlaklik: .55f, metal: .8f) };
    }

    static void Viyaduk(Transform kok, Bolum4Ray ray, Vector2 vadukt)
    {
        var v = new GameObject("Viyaduk").transform; v.SetParent(kok, false);
        var tas = Malzeme("ViyadukTasi", new Color(.52f, .48f, .43f));
        for (float s = vadukt.x - 60; s <= vadukt.y + 60; s += 24)
        {
            Vector3 c = ray.Konum(s), d = ray.Yon(s); d.y = 0; d.Normalize();
            var tabla = Parca(v, "Tabla", PrimitiveType.Cube, Vector3.zero, new Vector3(6.4f, 1.4f, 24.6f), tas);
            tabla.transform.SetPositionAndRotation(c + Vector3.up * -.75f, Quaternion.LookRotation(d));
            tabla.AddComponent<BoxCollider>();
            float boy = RayY + 14;
            var ayak = Parca(v, "Ayak", PrimitiveType.Cube, Vector3.zero, new Vector3(4.2f, boy, 3.4f), tas);
            ayak.transform.SetPositionAndRotation(c + Vector3.up * (-1.4f - boy / 2), Quaternion.LookRotation(d));
            ayak.AddComponent<BoxCollider>();
        }
    }

    static Transform Lokomotif(Transform parent, float boy)
    {
        var a = new GameObject("Lokomotif").transform; a.SetParent(parent, false);
        Material siyah = Malzeme("LokomotifGovde", new Color(.09f, .09f, .1f), parlaklik: .4f, metal: .4f), kizil = Malzeme("LokomotifSasi", new Color(.42f, .09f, .06f)), teker = Malzeme("Tekerlek", new Color(.13f, .12f, .12f), parlaklik: .3f, metal: .6f), pirinc = Malzeme("Pirinc", new Color(.7f, .55f, .25f), parlaklik: .6f, metal: .9f);
        Parca(a, "Sasi", PrimitiveType.Cube, new Vector3(0, 1.05f, 0), new Vector3(2.9f, .45f, boy), kizil);
        Parca(a, "Kazan", PrimitiveType.Cylinder, new Vector3(0, 2.45f, 2.1f), new Vector3(2.2f, 4.4f, 2.2f), siyah, new Vector3(90, 0, 0));
        Parca(a, "Duman Bacasi", PrimitiveType.Cylinder, new Vector3(0, 3.95f, 5.4f), new Vector3(.75f, .6f, .75f), siyah);
        Parca(a, "Dom", PrimitiveType.Sphere, new Vector3(0, 3.55f, 2.4f), new Vector3(1f, .8f, 1.2f), pirinc);
        Parca(a, "Kabin", PrimitiveType.Cube, new Vector3(0, 2.75f, -3.6f), new Vector3(2.9f, 3.0f, 3.2f), siyah);
        Parca(a, "Kabin Cati", PrimitiveType.Cube, new Vector3(0, 4.35f, -3.6f), new Vector3(3.2f, .2f, 3.6f), kizil);
        Parca(a, "Komurluk", PrimitiveType.Cube, new Vector3(0, 2.05f, -6.2f), new Vector3(2.7f, 1.8f, 2.2f), siyah);
        Parca(a, "Tampon", PrimitiveType.Cube, new Vector3(0, 1.05f, boy / 2 - .1f), new Vector3(2.9f, .5f, .3f), kizil);
        Parca(a, "Fener", PrimitiveType.Sphere, new Vector3(0, 3.2f, 6.55f), Vector3.one * .45f, Malzeme("Fener", new Color(1f, .9f, .6f), parlaklik: .9f));
        for (int i = 0; i < 4; i++) foreach (float x in new[] { -1.3f, 1.3f })
            Parca(a, "Teker", PrimitiveType.Cylinder, new Vector3(x, .62f, 4.3f - i * 2.5f), new Vector3(1.24f, .1f, 1.24f), teker, new Vector3(0, 0, 90));
        var col = a.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 2.2f, 0); col.size = new Vector3(3f, 4.2f, boy);
        return a;
    }

    static Transform Vagon(Transform parent, string ad, float boy, int i)
    {
        var a = new GameObject(ad).transform; a.SetParent(parent, false);
        var govde = Malzeme(i % 2 == 0 ? "VagonYesil" : "VagonKahve", i % 2 == 0 ? new Color(.25f, .3f, .2f) : new Color(.38f, .24f, .14f));
        var sasi = Malzeme("VagonSasi", new Color(.12f, .11f, .1f)); var cati = Malzeme("VagonCati", new Color(.3f, .3f, .31f));
        Parca(a, "Sasi", PrimitiveType.Cube, new Vector3(0, 1.0f, 0), new Vector3(2.8f, .35f, boy), sasi);
        Parca(a, "Govde", PrimitiveType.Cube, new Vector3(0, 2.6f, 0), new Vector3(2.9f, 2.9f, boy - .4f), govde);
        Parca(a, "Cati", PrimitiveType.Cylinder, new Vector3(0, 4.05f, 0), new Vector3(2.9f, (boy - .2f) / 2, .7f), cati, new Vector3(90, 0, 0));
        Parca(a, "Kapi", PrimitiveType.Cube, new Vector3(1.47f, 2.4f, 0), new Vector3(.06f, 2.2f, 2.6f), sasi);
        Parca(a, "Kapi2", PrimitiveType.Cube, new Vector3(-1.47f, 2.4f, 0), new Vector3(.06f, 2.2f, 2.6f), sasi);
        var teker = Malzeme("Tekerlek", new Color(.13f, .12f, .12f), parlaklik: .3f, metal: .6f);
        foreach (float z in new[] { boy * .33f, boy * .33f - 1.8f, -boy * .33f, -boy * .33f + 1.8f }) foreach (float x in new[] { -1.25f, 1.25f })
            Parca(a, "Teker", PrimitiveType.Cylinder, new Vector3(x, .5f, z), new Vector3(1f, .08f, 1f), teker, new Vector3(0, 0, 90));
        var col = a.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 2.3f, 0); col.size = new Vector3(3f, 3.9f, boy);
        return a;
    }

    static Transform Istasyon(Transform kok, string ad, Bolum4Ray ray, float s, bool guvenli)
    {
        var t = new GameObject(ad).transform; t.SetParent(kok, false);
        Vector3 c = ray.Konum(s), d = ray.Yon(s); d.y = 0; d.Normalize(); var r = Vector3.Cross(Vector3.up, d);
        t.SetPositionAndRotation(c, Quaternion.LookRotation(d));
        var beton = Malzeme("Peron", new Color(.55f, .53f, .5f)); var bina = Malzeme("IstasyonBinasi", new Color(.6f, .45f, .32f)); var cati = Malzeme("IstasyonCati", new Color(.3f, .16f, .12f));
        var peron = Parca(t, "Peron", PrimitiveType.Cube, new Vector3(5.5f, -.1f, 0), new Vector3(5, .9f, 70), beton); peron.AddComponent<BoxCollider>();
        var b = Parca(t, "Bina", PrimitiveType.Cube, new Vector3(12, 2.5f, 0), new Vector3(8, 6, 16), bina); b.AddComponent<BoxCollider>();
        Parca(t, "Cati", PrimitiveType.Cube, new Vector3(12, 5.8f, 0), new Vector3(9.5f, .5f, 18), cati);
        if (guvenli)
        {
            var yesil = Malzeme("GuvenliYesil", new Color(.2f, .75f, .3f), parlaklik: .3f);
            for (int i = 0; i < 2; i++)
            {
                var direk = Parca(t, "Direk", PrimitiveType.Cylinder, new Vector3(i == 0 ? -6 : 6, 10, 38), new Vector3(.5f, 10, .5f), beton);
                direk.AddComponent<CapsuleCollider>();
            }
            Parca(t, "GuvenliBolgeAfisi", PrimitiveType.Cube, new Vector3(0, 19, 38), new Vector3(12.5f, 2.2f, .3f), yesil);
            var isik = new GameObject("YesilIsik").AddComponent<Light>(); isik.transform.SetParent(t, false); isik.transform.localPosition = new Vector3(0, 14, 38);
            isik.type = LightType.Point; isik.color = new Color(.4f, 1f, .5f); isik.range = 60; isik.intensity = 6;
        }
        return t;
    }

    static Transform Us(Transform kok)
    {
        var t = new GameObject("Us").transform; t.SetParent(kok, false);
        t.position = new Vector3(UsMerkez.x, Zemin + .5f, UsMerkez.y);
        var pistM = Malzeme("Pist", new Color(.2f, .21f, .22f)); var cizgi = Malzeme("PistCizgisi", new Color(.9f, .88f, .8f)); var hangar = Malzeme("Hangar", new Color(.36f, .38f, .33f));
        var pist = GameObject.CreatePrimitive(PrimitiveType.Cube); pist.name = "Pist"; pist.transform.SetParent(t, false);
        pist.transform.localPosition = new Vector3(0, -.5f, 0); pist.transform.localScale = new Vector3(600, 1, 42); pist.GetComponent<Renderer>().sharedMaterial = pistM;
        for (int i = -5; i <= 5; i++) Parca(t, "Cizgi", PrimitiveType.Cube, new Vector3(i * 50, .02f, 0), new Vector3(22, .04f, 1.2f), cizgi);
        for (int i = 0; i < 3; i++)
        {
            var h = Parca(t, "Hangar_" + i, PrimitiveType.Cube, new Vector3(-180 + i * 60, 6, 70), new Vector3(36, 12, 30), hangar); h.AddComponent<BoxCollider>();
            Parca(t, "HangarCati_" + i, PrimitiveType.Cylinder, new Vector3(-180 + i * 60, 12, 70), new Vector3(36, 15, 14), hangar, new Vector3(90, 0, 0));
        }
        var renk = Malzeme("RuzgarTulumu", new Color(.95f, .45f, .1f));
        Parca(t, "RuzgarDiregi", PrimitiveType.Cylinder, new Vector3(320, 5, -40), new Vector3(.3f, 5, .3f), cizgi);
        Parca(t, "RuzgarTulumu", PrimitiveType.Cylinder, new Vector3(321.5f, 9.6f, -40), new Vector3(.9f, 1.5f, .9f), renk, new Vector3(0, 0, 90));
        return t;
    }

    static ParticleSystem Duman(GameObject go, bool yogun, float alfa, float omur, Vector2 boyut, float buyume, float oran)
    {
        var ps = go.GetComponent<ParticleSystem>(); if (ps == null) ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.loop = true; m.playOnAwake = !yogun; m.duration = 1; m.startLifetime = new ParticleSystem.MinMaxCurve(omur * .7f, omur);
        m.startSpeed = yogun ? new ParticleSystem.MinMaxCurve(2.5f, 4.5f) : new ParticleSystem.MinMaxCurve(.3f, .9f);
        m.startSize = new ParticleSystem.MinMaxCurve(boyut.x, boyut.y); m.startColor = new Color(.05f, .05f, .05f, alfa);
        m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = yogun ? 220 : 160; m.gravityModifier = yogun ? -.04f : 0;
        m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f);
        var e = ps.emission; e.rateOverTime = oran;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = yogun ? 12 : 4; sh.radius = yogun ? 1.2f : .12f;
        var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, buyume));
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(new Color(.7f, .7f, .7f), 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .1f), new GradientAlphaKey(.6f, .5f), new GradientAlphaKey(0, 1) });
        col.color = g;
        var rot = ps.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-.5f, .5f);
        var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = DumanMalzemesi(); r.renderMode = ParticleSystemRenderMode.Billboard; r.sortingFudge = 2;
        r.shadowCastingMode = ShadowCastingMode.Off;
        return ps;
    }

    static Material dumanMat;
    static Material DumanMalzemesi()
    {
        if (dumanMat != null) return dumanMat;
        string tp = Mod + "/DumanDokusu.asset";
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(tp);
        if (tex == null)
        {
            const int n = 64; tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "DumanDokusu", wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + .5f) / n * 2 - 1, dy = (y + .5f) / n * 2 - 1, r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1 - r); a = a * a * (3 - 2 * a) * (.75f + .25f * Mathf.PerlinNoise(x * .15f, y * .15f));
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply(true); AssetDatabase.CreateAsset(tex, tp);
        }
        var m = Malzeme("Duman", Color.white, "Universal Render Pipeline/Particles/Unlit");
        m.SetTexture("_BaseMap", tex);
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return dumanMat = m;
    }

    static ParticleSystem Flas(Transform parent, Vector3 pos)
    {
        var go = new GameObject("NamluFlasi"); go.transform.SetParent(parent, false); go.transform.localPosition = pos;
        var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.loop = false; m.playOnAwake = false; m.duration = .05f; m.startLifetime = .07f; m.startSpeed = 2; m.startSize = 1.3f; m.maxParticles = 4; m.startColor = new Color(2.2f, 1.3f, .4f);
        var e = ps.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, 2) });
        var sh = ps.shape; sh.enabled = false;
        var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Malzeme("NamluFlasi", new Color(1, .75f, .35f), "Universal Render Pipeline/Particles/Unlit");
        return ps;
    }

    static GameObject PrefabKok(string ad, out GameObject model)
    {
        var root = new GameObject(ad);
        model = new GameObject("Model"); model.transform.SetParent(root.transform, false);
        return root;
    }

    static Bolum4Dusman PrefabKaydet(GameObject root, string ad)
    {
        string path = Pre + "/" + ad + ".prefab";
        var p = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return p.GetComponent<Bolum4Dusman>();
    }

    static Bolum4Dusman TankPrefab(Mermi mermi)
    {
        var root = PrefabKok("Tank", out var model);
        var zirh = Malzeme("TankZirh", new Color(.28f, .31f, .2f)); var palet = Malzeme("TankPalet", new Color(.12f, .12f, .11f));
        Parca(model.transform, "Govde", PrimitiveType.Cube, new Vector3(0, 1.0f, 0), new Vector3(3.2f, 1.1f, 6.0f), zirh);
        Parca(model.transform, "OnEgim", PrimitiveType.Cube, new Vector3(0, 1.15f, 3.1f), new Vector3(3.2f, .8f, 1.2f), zirh, new Vector3(35, 0, 0));
        foreach (float x in new[] { -1.65f, 1.65f }) Parca(model.transform, "Palet", PrimitiveType.Cube, new Vector3(x, .55f, 0), new Vector3(.8f, 1.1f, 6.6f), palet);
        var taret = new GameObject("Taret").transform; taret.SetParent(model.transform, false); taret.localPosition = new Vector3(0, 1.95f, -.3f);
        Parca(taret, "TaretGovde", PrimitiveType.Cube, Vector3.zero, new Vector3(2.3f, .9f, 2.6f), zirh);
        Parca(taret, "Kapak", PrimitiveType.Cylinder, new Vector3(.4f, .5f, -.4f), new Vector3(.7f, .08f, .7f), zirh);
        var namlu = new GameObject("Namlu").transform; namlu.SetParent(taret, false); namlu.localPosition = new Vector3(0, .1f, 1.3f);
        Parca(namlu, "Boru", PrimitiveType.Cylinder, new Vector3(0, 0, 1.7f), new Vector3(.24f, 1.7f, .24f), palet, new Vector3(90, 0, 0));
        Flas(namlu, new Vector3(0, 0, 3.5f));
        var col = model.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.25f, 0); col.size = new Vector3(3.8f, 2.6f, 6.8f);
        var dumanGo = new GameObject("Duman"); dumanGo.transform.SetParent(root.transform, false); dumanGo.transform.localPosition = new Vector3(0, 2.6f, 0); dumanGo.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var d = root.AddComponent<Bolum4Dusman>(); d.tur = Bolum4Dusman.Tur.Tank; d.model = model; d.taret = taret; d.namlu = namlu; d.mermiPrefab = mermi;
        d.duman = Duman(dumanGo, true, .7f, 6, new Vector2(2, 3.5f), 3.5f, 16);
        d.menzil = 470; d.atisAraligi = 2.6f; d.hasar = 3; d.sacilma = 1.2f;
        return PrefabKaydet(root, "Tank");
    }

    static Bolum4Dusman UcaksavarPrefab(Mermi mermi)
    {
        var root = PrefabKok("Ucaksavar", out var model);
        var gri = Malzeme("UcaksavarGovde", new Color(.31f, .32f, .27f)); var kum = Malzeme("KumTorbasi", new Color(.55f, .5f, .38f)); var koyu = Malzeme("TankPalet", new Color(.12f, .12f, .11f));
        for (int i = 0; i < 10; i++) { float a = i * 36 * Mathf.Deg2Rad; Parca(model.transform, "KumTorbasi", PrimitiveType.Cube, new Vector3(Mathf.Sin(a) * 2.6f, .45f, Mathf.Cos(a) * 2.6f), new Vector3(1.6f, .9f, .8f), kum, new Vector3(0, i * 36, 0)); }
        Parca(model.transform, "Kaide", PrimitiveType.Cylinder, new Vector3(0, .35f, 0), new Vector3(2.2f, .35f, 2.2f), gri);
        var taret = new GameObject("Taret").transform; taret.SetParent(model.transform, false); taret.localPosition = new Vector3(0, .8f, 0);
        Parca(taret, "Ayak", PrimitiveType.Cube, new Vector3(0, .5f, 0), new Vector3(1.0f, 1.0f, 1.0f), gri);
        Parca(taret, "Kalkan", PrimitiveType.Cube, new Vector3(0, 1.0f, .7f), new Vector3(1.9f, 1.0f, .08f), gri);
        var namlu = new GameObject("Namlu").transform; namlu.SetParent(taret, false); namlu.localPosition = new Vector3(0, 1.1f, 0); namlu.localRotation = Quaternion.Euler(-35, 0, 0);
        foreach (float x in new[] { -.28f, .28f }) Parca(namlu, "Boru", PrimitiveType.Cylinder, new Vector3(x, 0, 1.5f), new Vector3(.16f, 1.5f, .16f), koyu, new Vector3(90, 0, 0));
        Flas(namlu, new Vector3(0, 0, 3.1f));
        var col = model.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.2f, 0); col.size = new Vector3(3.4f, 2.6f, 3.4f);
        var dumanGo = new GameObject("Duman"); dumanGo.transform.SetParent(root.transform, false); dumanGo.transform.localPosition = new Vector3(0, 2f, 0); dumanGo.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var hasar = root.AddComponent<Rota5TopHasari>(); hasar.enCokCan = 120;
        var d = root.AddComponent<Bolum4Dusman>(); d.tur = Bolum4Dusman.Tur.Ucaksavar; d.model = model; d.taret = taret; d.namlu = namlu; d.mermiPrefab = mermi; d.makineliHasari = hasar;
        d.duman = Duman(dumanGo, true, .6f, 5, new Vector2(1.5f, 3), 3, 14);
        d.menzil = 700; d.atisAraligi = .55f; d.hasar = 3; d.sacilma = 2.5f; d.alcakIrtifa = 220;
        return PrefabKaydet(root, "Ucaksavar");
    }

    static Bolum4Dusman DusmanUcakPrefab(Mermi mermi)
    {
        var root = PrefabKok("DusmanUcak", out var model);
        var gri = Malzeme("DusmanUcakGovde", new Color(.4f, .42f, .44f), parlaklik: .35f, metal: .3f); var koyu = Malzeme("DusmanUcakKoyu", new Color(.16f, .17f, .18f)); var cam = Malzeme("Kokpit", new Color(.2f, .3f, .35f), parlaklik: .9f);
        Parca(model.transform, "Govde", PrimitiveType.Cylinder, new Vector3(0, 0, .2f), new Vector3(1.1f, 4.1f, 1.1f), gri, new Vector3(90, 0, 0));
        Parca(model.transform, "Motor", PrimitiveType.Cylinder, new Vector3(0, 0, 3.9f), new Vector3(1.25f, .5f, 1.25f), koyu, new Vector3(90, 0, 0));
        Parca(model.transform, "Kanat", PrimitiveType.Cube, new Vector3(0, -.15f, .8f), new Vector3(11f, .16f, 1.9f), gri);
        Parca(model.transform, "YatayKuyruk", PrimitiveType.Cube, new Vector3(0, .1f, -3.6f), new Vector3(3.6f, .12f, 1.0f), gri);
        Parca(model.transform, "DikeyKuyruk", PrimitiveType.Cube, new Vector3(0, .75f, -3.6f), new Vector3(.12f, 1.4f, 1.1f), gri);
        Parca(model.transform, "Kokpit", PrimitiveType.Sphere, new Vector3(0, .55f, .4f), new Vector3(.75f, .6f, 1.4f), cam);
        var pervane = Parca(model.transform, "Pervane", PrimitiveType.Cube, new Vector3(0, 0, 4.25f), new Vector3(2.6f, .2f, .06f), koyu);
        pervane.AddComponent<PervaneDondur>();
        var namlu = new GameObject("Namlu").transform; namlu.SetParent(root.transform, false); namlu.localPosition = new Vector3(0, -.2f, 4.6f);
        Flas(namlu, Vector3.zero);
        var col = model.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0, .4f); col.size = new Vector3(11f, 1.8f, 8.4f);
        var rb = root.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false; rb.interpolation = RigidbodyInterpolation.None;
        var dumanGo = new GameObject("Duman"); dumanGo.transform.SetParent(root.transform, false); dumanGo.transform.localPosition = new Vector3(0, .2f, 2.5f); dumanGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
        var hasar = root.AddComponent<Rota5TopHasari>(); hasar.enCokCan = 96;
        var d = root.AddComponent<Bolum4Dusman>(); d.tur = Bolum4Dusman.Tur.Ucak; d.model = model; d.namlu = namlu; d.mermiPrefab = mermi; d.makineliHasari = hasar;
        d.duman = Duman(dumanGo, true, .75f, 3.5f, new Vector2(1.2f, 2), 3, 30);
        var sh = d.duman.shape; sh.angle = 3; sh.radius = .3f; var mm = d.duman.main; mm.startSpeed = .5f; mm.gravityModifier = 0;
        d.menzil = 420; d.atisAraligi = .3f; d.hasar = 2; d.sacilma = 1.4f; d.ucakHizi = 34; // oyuncunun en yüksek hızının (~40 m/s) altında: kovalanınca yakalanabilir
        return PrefabKaydet(root, "DusmanUcak");
    }

    static Bomba BombaPrefab(Bomba kaynak)
    {
        string path = Pre + "/Bolum4Bomba.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) AssetDatabase.DeleteAsset(path);
        var temp = (GameObject)PrefabUtility.InstantiatePrefab(kaynak.gameObject);
        PrefabUtility.UnpackPrefabInstance(temp, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
        foreach (var c in temp.GetComponents<MonoBehaviour>())
            if (c is Rota7BombaHasari || c is Rota5DepoHasari) Object.DestroyImmediate(c);
        temp.AddComponent<Bolum4BombaHasari>();
        var p = PrefabUtility.SaveAsPrefabAsset(temp, path).GetComponent<Bomba>();
        Object.DestroyImmediate(temp);
        return p;
    }

    static void SahneListesi()
    {
        // Sahne yeniden oluşturulunca GUID'i değişir: eski kaydı atıp yenisini (güncel GUID ile) yaz.
        // Yoldan kurulan kayıt eski GUID'i taşıyabiliyor (H-01, ikinci bulgu): GUID'i varlık veritabanından açıkça al,
        // eski kaydı önce listeden çıkar ki Unity değişikliği "aynı yol, değişiklik yok" diye atlamasın.
        AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceSynchronousImport);
        var guid = new GUID(AssetDatabase.AssetPathToGUID(ScenePath));
        var scenes = EditorBuildSettings.scenes.ToList();
        int yer = scenes.FindIndex(s => s.path == ScenePath);
        if (yer >= 0) { scenes.RemoveAt(yer); EditorBuildSettings.scenes = scenes.ToArray(); }
        var kayit = new EditorBuildSettingsScene(guid, true) { guid = guid };
        if (yer >= 0) scenes.Insert(yer, kayit); else scenes.Add(kayit);
        EditorBuildSettings.scenes = scenes.ToArray();
        var profile = BuildProfile.GetActiveBuildProfile();
        if (profile != null && profile.overrideGlobalScenes)
        {
            var ps = profile.scenes.ToList();
            int py = ps.FindIndex(s => s.path == ScenePath);
            if (py >= 0) ps[py] = kayit; else ps.Add(kayit);
            profile.scenes = ps.ToArray(); EditorUtility.SetDirty(profile);
        }
    }

    static void MenuyeEkle()
    {
        var menuScene = EditorSceneManager.OpenScene(HangarAnaMenu.MenuScene, OpenSceneMode.Single);
        var menu = All<HangarAnaMenu>(menuScene).Single();
        if (menu.GetComponent<Bolum4Menu>() == null) { menu.gameObject.AddComponent<Bolum4Menu>(); EditorSceneManager.MarkSceneDirty(menuScene); EditorSceneManager.SaveScene(menuScene); }
    }
}
