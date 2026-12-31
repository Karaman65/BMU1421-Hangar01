using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Bölüm 5 · Kartal Geçidi sahne kurucusu.
// Bölüm 3 sahnesinin kopyasından başlar: uçak, kontroller, kamera ve kokpit aynen kalır;
// gece dünyası kapatılır, yerine dağ geçidi, Kartal Kayası, Kartal Koyu (deniz, kumsal) ve çıkarma filosu kurulur.
// Hazır asset geldiğinde her prefab'ın "Model" çocuğunu indirilen modelle değiştirmek yeterlidir.
public static class Bolum5Kurucu
{
    public const string Folder = "Assets/Bolum5";
    public const string ScenePath = Bolum5Menu.ScenePath;
    // Aynı kurucu iki bölüm üretir: Bölüm 5 (Kartal Geçidi) ve Bölüm 6 (Kokpit: aynı koy, Hafta 12 arayüz/ses/his katmanıyla).
    static string klasor = Folder, sahne = ScenePath, Mat = Folder + "/Malzemeler", Pre = Folder + "/Prefablar", Ara = Folder + "/Arazi", Mod = Folder + "/Modeller";
    const float AraziBoyu = 4400f, AraziAlt = -40f, AraziYukseklik = 720f, Deniz = 0f;
    static readonly float[] SeritX = Bolum5Harita.SeritX;
    static float GecitX(float z) => Bolum5Harita.GecitX(z);
    static float Kiyi(float x) => Bolum5Harita.Kiyi(x);
    const float GecitAgziZ = Bolum5Harita.GecitAgziZ, KoyGirisiZ = Bolum5Harita.KoyGirisiZ, BaslangicZ = Bolum5Harita.BaslangicZ;

    static T[] All<T>(Scene s) where T : Component => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

    [MenuItem("Hangar 01/Bolum5/Kartal Gecidi Sahnesini Olustur")]
    public static void Olustur() => Kur(5);

    [MenuItem("Hangar 01/Bolum6/Kokpit Sahnesini Olustur")]
    public static void Olustur6() => Kur(6);

    [MenuItem("Hangar 01/Bolum7/Denge Sahnesini Olustur")]
    public static void Olustur7() => Kur(7);

    /// <summary>5: Kartal Geçidi · 6: Kokpit (arayüz, ses, his) · 7: Denge (kokpit + kara kutu, havuz, kayıt, profil).</summary>
    public static void Kur(int bolum)
    {
        bool kokpit = bolum >= 6, denge = bolum == 7;
        klasor = bolum == 7 ? "Assets/Bolum7" : bolum == 6 ? "Assets/Bolum6" : Folder; sahne = bolum == 7 ? Bolum7Menu.ScenePath : bolum == 6 ? Bolum6Menu.ScenePath : ScenePath;
        Mat = klasor + "/Malzemeler"; Pre = klasor + "/Prefablar"; Ara = klasor + "/Arazi"; Mod = klasor + "/Modeller"; dumanMat = null;
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Önce Play modundan çık.");
        if (SceneManager.GetActiveScene().isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Klasorler();
        if (File.Exists(sahne)) AssetDatabase.DeleteAsset(sahne);
        if (!AssetDatabase.CopyAsset(Rota7Menu.ScenePath, sahne)) throw new Exception("Bölüm 3 sahnesi kopyalanamadı: " + Rota7Menu.ScenePath);
        var scene = EditorSceneManager.OpenScene(sahne, OpenSceneMode.Single);

        // ---- Bölüm 3'ten devralınan uçak, kokpit ve bağlantılar
        var r7 = All<Rota7Gorev>(scene).Single();
        var r7hud = All<Rota7HUD>(scene).Single();
        var eski = All<Rota5GorevYoneticisi>(scene).Single();
        var ucak = r7.ucak; var ucus = r7.ucus; var kaza = r7.kaza; var yuk = r7.yuk;
        var plane = ucak.fizikKoku;
        Mermi dusmanMermisi = r7.toplar.First(t => t != null && t.mermiPrefab != null).mermiPrefab;
        var bomba0 = yuk.prefab;
        r7hud.enabled = false;
        r7.transform.root.gameObject.SetActive(false);
        foreach (var t in All<Transform>(scene)) if (t != null && t.name.StartsWith("Bolum5")) Object.DestroyImmediate(t.gameObject);

        var kok = new GameObject("Bolum5").transform;
        SceneManager.MoveGameObjectToScene(kok.gameObject, scene);

        // ---- Arazi, deniz, işaret noktası ve kumsal
        var terrain = Arazi(kok);
        var su = Parca(kok, "Deniz", PrimitiveType.Plane, new Vector3(0, Deniz, 2100), new Vector3(700, 1, 360), Malzeme("Deniz", new Color(.09f, .27f, .36f), parlaklik: .92f));
        su.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        KartalKayasi(kok);
        Kumsal(kok);

        var koyGirisi = new GameObject("KoyGirisi").transform; koyGirisi.SetParent(kok, false);
        koyGirisi.SetPositionAndRotation(new Vector3(GecitX(KoyGirisiZ), 40, KoyGirisiZ), Quaternion.identity);
        var inisKok = new GameObject("InisNoktalari").transform; inisKok.SetParent(kok, false);
        var inis = new Transform[SeritX.Length];
        for (int i = 0; i < SeritX.Length; i++)
        {
            inis[i] = new GameObject("Inis_" + (i + 1)).transform; inis[i].SetParent(inisKok, false);
            inis[i].SetPositionAndRotation(new Vector3(SeritX[i], Deniz, Kiyi(SeritX[i]) + 12), Quaternion.LookRotation(Vector3.back));
            // Şamandıra: şeridin kıyı ucunu gösterir
            Parca(inis[i], "Samandira", PrimitiveType.Cylinder, new Vector3(-12, .4f, 30), new Vector3(1.2f, .8f, 1.2f), Malzeme("Samandira", new Color(.9f, .35f, .1f)));
        }
        var filo = new GameObject("Filo").transform; filo.SetParent(kok, false);
        // Hafta 11: kumsalın yol ağı, toplanma noktası, kayalıklar ve eski enkaz
        var yol = YolAgi(kok);
        var kara = new GameObject("KarayaCikanTanklar").transform; kara.SetParent(kok, false);

        // ---- Prefablar: her tür kendi prefab'ından
        var tankP = KaraTankPrefab();
        var gemiP = GemiPrefab(tankP);
        var ucakP = DusmanUcakPrefab(dusmanMermisi);

        // ---- Görev
        var gorevGo = new GameObject("Gorev"); gorevGo.transform.SetParent(kok, false);
        var gorev = gorevGo.AddComponent<Bolum5Gorev>();
        gorev.ucus = ucus; gorev.ucak = ucak; gorev.kaza = kaza; gorev.yuk = yuk; gorev.ucakEnCokCan = 100;
        gorev.koyGirisi = koyGirisi; gorev.inisNoktalari = inis; gorev.filoKoku = filo; gorev.karaKoku = kara; gorev.denizSeviyesi = Deniz;
        gorev.gemiPrefab = gemiP; gorev.ucakPrefab = ucakP;
        gorev.toplamGemi = 12; gorev.kayipSiniri = 12; gorev.yaklasmaMesafesi = 1100; gorev.ilkDalgaMesafesi = 600; gorev.ilkGemiAraligi = 9; gorev.yenilemeGecikmesi = 5;
        gorev.toplamUcak = 4; gorev.ayniAndaUcak = 2; gorev.ucakYenilemeGecikmesi = 20;
        gorev.kokpit = kokpit; // Bölüm 6: köşe HUD, ses, müzik, sarsıntı, Esc menüsü, dost/düşman şekilleri
        gorev.denge = denge;   // Bölüm 7: kara kutu, nesne havuzu, kayıt dosyası, profil
        if (denge) gorev.dengeVerisi = DengeVerisi();
        gorev.yol = yol; gorev.tohum = 0; gorev.aciktaBekleme = new Vector2(3, 14); gorev.yanasmaKaymasi = 45;

        // ---- Uçak: Bölüm 3'teki uçak; geçidin son bölümünde, havada başlar, burnu koyun girişine bakar
        Vector3 basla = new Vector3(GecitX(BaslangicZ), 0, BaslangicZ); basla.y = terrain.SampleHeight(basla) + terrain.transform.position.y + 110;
        Vector3 ileri = (new Vector3(GecitX(KoyGirisiZ), basla.y, KoyGirisiZ) - basla).normalized;
        plane.SetPositionAndRotation(basla, Quaternion.LookRotation(ileri, Vector3.up));
        SetInt(ucak.saglik, "enCokCan", 100);
        ucak.zeminMaskesi = 1 | (1 << LayerMask.NameToLayer("Arazi"));
        kaza.runway = null; kaza.waterSurface = su.GetComponent<Renderer>(); kaza.enabled = true;
        yuk.enabled = true; yuk.gorev = null; yuk.rota5Gorev = null;
        yuk.prefab = BombaPrefab(bomba0);
        var silah = plane.GetComponent<Rota5KanatSilahlari>();
        silah.enabled = true; silah.gorev = eski; eski.enabled = false;
        if (silah.parlamalar != null) foreach (var ps in silah.parlamalar) if (ps != null)
        {
            var m = ps.main; m.startSize = 1.1f; m.startLifetime = .06f; m.maxParticles = 4; m.startColor = new Color(2.2f, 1.4f, .45f);
            EditorUtility.SetDirty(ps);
        }
        var cephane = Ekle<Bolum4Cephane>(plane.gameObject); cephane.silah = silah; cephane.bomba = yuk; cephane.mermiSiniri = 1200; cephane.bombaSiniri = 16;
        gorev.cephane = cephane;
        var dumanGo = plane.Find("Bolum4MotorDumani")?.gameObject ?? new GameObject("Bolum4MotorDumani");
        dumanGo.transform.SetParent(plane, false); dumanGo.transform.localPosition = new Vector3(0, 1.05f, 1.7f); dumanGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
        var motorDumani = Duman(dumanGo, false, .16f, 2.2f, new Vector2(.5f, .9f), 2.6f, 14);
        var dm = Ekle<Bolum4Duman>(plane.gameObject); dm.saglik = ucak.saglik; dm.duman = motorDumani; dm.enCokCan = 100;
        var efekt = All<Rota5IsabetEfektleri>(scene).FirstOrDefault(); if (efekt != null) efekt.enabled = true;

        // ---- Kokpit ve HUD
        var hud = Ekle<Bolum5HUD>(r7hud.gameObject);
        hud.gorev = gorev; hud.kokpit = r7hud.kokpit; hud.kamera = r7hud.kamera; hud.dalis = r7hud.dalis;
        hud.sonuc = r7hud.sonuc; hud.baslik = r7hud.baslik; hud.aciklama = r7hud.aciklama; hud.istatistik = r7hud.istatistik;
        hud.tekrar = r7hud.tekrar; hud.menu = r7hud.menu; hud.hedef = r7hud.hedef; hud.hedefYazi = r7hud.hedefYazi;
        if (hud.sonuc != null) hud.sonuc.SetActive(false);
        foreach (var text in r7hud.GetComponentsInChildren<UnityEngine.UI.Text>(true))
        {
            if (text.name == "RadarTitle") text.text = "FİLO / GEÇİT - 1000 m";
            else if (text.name == "Legend") text.text = kokpit ? "" : "◆ FİLO   • GEÇİT"; // Bölüm 6: şekilli lejant HUD'da çizilir
            else if (text.name == "PhotoControl") text.text = "GÜNDÜZ";
            else if (text.name == "Controls") text.text = "W/S GAZ  |  OKLAR PITCH  |  AD DÖNÜŞ  |  QE ROLL\nF MAKİNELİ  |  B BOMBA (KİLİTLİ HEDEFE)  |  V BOMBA KAMERASI" + (kokpit ? "  |  ESC DURAKLAT" : "");
            else if (text.text.Contains("BULUT KORİDORU")) text.text = text.text.Replace("BULUT KORİDORU", denge ? "DENGE" : kokpit ? "KOKPİT" : "KARTAL GEÇİDİ").Replace("/03", "/0" + bolum).Replace("/ 03", "/ 0" + bolum);
            EditorUtility.SetDirty(text);
        }
        var reticle = r7hud.transform.Find("GunReticle"); if (reticle != null) reticle.gameObject.SetActive(true);

        // ---- Kıyı gündüzü: ışık, gökyüzü, sis
        var gunes = All<Light>(scene).First(l => l.type == LightType.Directional && l.gameObject.activeInHierarchy);
        gunes.intensity = 1.3f; gunes.color = new Color(1f, .94f, .84f); gunes.transform.rotation = Quaternion.Euler(34, 160, 0); gunes.shadows = LightShadows.Soft;
        var sky = Malzeme("Gokyuzu", Color.white, "Skybox/Procedural");
        sky.SetFloat("_SunSize", .035f); sky.SetFloat("_AtmosphereThickness", .95f); sky.SetColor("_SkyTint", new Color(.5f, .62f, .76f)); sky.SetColor("_GroundColor", new Color(.3f, .36f, .4f)); sky.SetFloat("_Exposure", 1.2f);
        RenderSettings.skybox = sky; RenderSettings.sun = gunes;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.62f, .7f, .8f); RenderSettings.ambientEquatorColor = new Color(.5f, .53f, .52f); RenderSettings.ambientGroundColor = new Color(.24f, .24f, .22f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 1000; RenderSettings.fogEndDistance = 5600; RenderSettings.fogColor = new Color(.68f, .75f, .82f);
        foreach (var cam in All<Camera>(scene))
        {
            if (cam.targetTexture != null) { cam.farClipPlane = Mathf.Max(cam.farClipPlane, 3000); continue; }
            cam.clearFlags = CameraClearFlags.Skybox; cam.farClipPlane = 6500;
            EditorUtility.SetDirty(cam);
        }

        foreach (var o in new Object[] { gorev, ucak, ucak.saglik, yuk, kaza, silah, cephane, dm, hud, gunes }) EditorUtility.SetDirty(o);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        SahneListesi();
        MenuyeEkle(bolum);
        EditorSceneManager.OpenScene(sahne, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log($"Bölüm {bolum} hazır: {SeritX.Length} şerit, {gorev.toplamGemi} gemi, {gorev.toplamUcak} düşman uçağı. Sahne: {sahne}");
    }

    // ================= Dünya

    public static float Yukseklik(float x, float z)
    {
        float zs = Kiyi(x);
        float dag = 170 + 430 * Mathf.Pow(Puruz(x, z), 1.2f);
        float y = dag;
        // Geçit: dar, dik duvarlı vadi
        float d = Mathf.Abs(x - GecitX(z));
        float gm = (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Bolum5Harita.TabanYariGenislik, Bolum5Harita.DuvarUzakligi, d))) * (z < zs - 120 ? 1 : 0);
        float taban = 24 + Mathf.PerlinNoise(x * .02f, z * .02f) * 2.5f;
        y = Mathf.Lerp(y, taban, gm);
        // Geçidin güney ağzı: açık ova
        float ova = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(GecitAgziZ + 40, GecitAgziZ - 220, z));
        y = Mathf.Lerp(y, 26 + Mathf.PerlinNoise(x * .006f, z * .006f) * 10, ova);
        // Kumsal: geçidin çıkışından denize inen geniş kıyı
        float ic = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(zs - 430, zs - 260, z));
        float yan = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(640, 880, Mathf.Abs(x)));
        float kumsal = Mathf.Lerp(16, -.8f, Mathf.InverseLerp(zs - 260, zs, z)) + Mathf.PerlinNoise(x * .03f, z * .03f) * .6f;
        y = Mathf.Lerp(y, kumsal, ic * yan);
        // Deniz: kıyıdan sonra derinleşir
        float deniz = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(zs, zs + 170, z));
        return Mathf.Lerp(y, -24, deniz);
    }

    static Terrain Arazi(Transform kok)
    {
        const int res = 513;
        string path = Ara + "/KartalGecidi.asset";
        if (AssetDatabase.LoadAssetAtPath<TerrainData>(path) != null) AssetDatabase.DeleteAsset(path);
        var td = new TerrainData { heightmapResolution = res, alphamapResolution = 512, baseMapResolution = 1024 };
        td.size = new Vector3(AraziBoyu, AraziYukseklik, AraziBoyu);
        var h = new float[res, res];
        for (int iz = 0; iz < res; iz++)
            for (int ix = 0; ix < res; ix++)
            {
                float x = -AraziBoyu / 2 + ix / (float)(res - 1) * AraziBoyu, z = -AraziBoyu / 2 + iz / (float)(res - 1) * AraziBoyu;
                h[iz, ix] = Mathf.Clamp01((Yukseklik(x, z) - AraziAlt) / AraziYukseklik);
            }
        td.SetHeights(0, 0, h);
        var cim = Katman("Cim", Doku("CimDoku", new Color(.29f, .35f, .18f), new Color(.43f, .44f, .25f), 6, 128, 1), 14);
        var kaya = Katman("Kaya", Doku("KayaDoku", new Color(.36f, .33f, .3f), new Color(.57f, .53f, .48f), 9, 128, 2), 22);
        var kum = Katman("Kum", Doku("KumDoku", new Color(.72f, .64f, .47f), new Color(.85f, .78f, .6f), 7, 128, 4), 12);
        var kar = Katman("Kar", Doku("KarDoku", new Color(.82f, .84f, .86f), new Color(.97f, .97f, .98f), 5, 64, 3), 30);
        td.terrainLayers = new[] { cim, kaya, kum, kar };
        int ar = td.alphamapResolution; var al = new float[ar, ar, 4];
        for (int y = 0; y < ar; y++) for (int x = 0; x < ar; x++)
        {
            float nx = x / (float)(ar - 1), ny = y / (float)(ar - 1);
            float dik = td.GetSteepness(nx, ny), yuk = td.GetInterpolatedHeight(nx, ny) + AraziAlt;
            float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(26, 42, dik));
            float s = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(430, 520, yuk)) * (1 - k * .6f);
            float ks = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(9, 3, yuk)) * (1 - k);
            float c = Mathf.Max(0, 1 - k - s - ks);
            al[y, x, 0] = c; al[y, x, 1] = k * (1 - s); al[y, x, 2] = ks; al[y, x, 3] = s;
            float top = al[y, x, 0] + al[y, x, 1] + al[y, x, 2] + al[y, x, 3]; if (top > 0) for (int i = 0; i < 4; i++) al[y, x, i] /= top;
        }
        td.SetAlphamaps(0, 0, al);
        AssetDatabase.CreateAsset(td, path);
        var go = Terrain.CreateTerrainGameObject(td); go.name = "Arazi_KartalGecidi";
        go.transform.SetParent(kok, false); go.transform.position = new Vector3(-AraziBoyu / 2, AraziAlt, -AraziBoyu / 2);
        go.layer = LayerMask.NameToLayer("Arazi");
        var terrain = go.GetComponent<Terrain>();
        terrain.materialTemplate = Malzeme("Arazi", Color.white, "Universal Render Pipeline/Terrain/Lit", 0);
        terrain.heightmapPixelError = 4; terrain.basemapDistance = 1500; terrain.drawInstanced = true;
        terrain.shadowCastingMode = ShadowCastingMode.On;
        return terrain;
    }

    // Kartal Kayası: geçidin koya açılan ucunu gösteren işaret noktası (landmark). Sağ duvarın dibinde durur;
    // uçuş çizgisini ve tankların yol ağını (z > 230) kapatmaz.
    static void KartalKayasi(Transform kok)
    {
        var t = new GameObject("KartalKayasi").transform; t.SetParent(kok, false);
        float z = 180, x = GecitX(z) + 110, zemin = float.MaxValue;
        for (int a = 0; a < 360; a += 45) zemin = Mathf.Min(zemin, Yukseklik(x + Mathf.Sin(a * Mathf.Deg2Rad) * 17, z + Mathf.Cos(a * Mathf.Deg2Rad) * 17)); // yamaçta tabanı havada kalmasın
        t.position = new Vector3(x, zemin - 34, z); // yamaca gömülü: tepedeki kartal başlangıçta ekrana sığar
        var tas = Malzeme("KartalTasi", new Color(.42f, .38f, .34f)); var acik = Malzeme("KartalTasiAcik", new Color(.66f, .6f, .52f));
        float y = 0;
        for (int i = 0; i < 6; i++)
        {
            float boy = 32 - i * 2, gen = 34 - i * 4;
            var p = Parca(t, "Sutun_" + i, PrimitiveType.Cylinder, new Vector3(Mathf.Sin(i) * 3, y + boy / 2, Mathf.Cos(i * 1.7f) * 3), new Vector3(gen, boy / 2, gen * .85f), tas, new Vector3(Mathf.Sin(i * 2) * 4, i * 23, Mathf.Cos(i) * 4));
            p.AddComponent<CapsuleCollider>(); y += boy * .92f;
        }
        // Tepede taştan kartal: gövde, iki açık kanat, baş
        var kartal = new GameObject("Kartal").transform; kartal.SetParent(t, false); kartal.localPosition = new Vector3(0, y + 6, 0); kartal.localRotation = Quaternion.Euler(0, 180, 0);
        Parca(kartal, "Govde", PrimitiveType.Capsule, Vector3.zero, new Vector3(6, 9, 6), acik, new Vector3(20, 0, 0));
        foreach (int s in new[] { -1, 1 })
        {
            Parca(kartal, "Kanat", PrimitiveType.Cube, new Vector3(s * 13, 4, -1), new Vector3(22, 1.6f, 7), acik, new Vector3(0, 0, s * 24));
            Parca(kartal, "KanatUcu", PrimitiveType.Cube, new Vector3(s * 26, 10, -2), new Vector3(9, 1.2f, 5), acik, new Vector3(0, 0, s * 42));
        }
        Parca(kartal, "Bas", PrimitiveType.Sphere, new Vector3(0, 9, 3), new Vector3(4, 4, 5), acik);
        Parca(kartal, "Gaga", PrimitiveType.Cube, new Vector3(0, 8.4f, 6), new Vector3(1.4f, 1.4f, 3), Malzeme("KartalGaga", new Color(.75f, .55f, .2f)), new Vector3(30, 0, 0));
    }

    // Çevresel anlatım: kumsalda eski palet izleri ve boş yakıt varilleri — koya daha önce de araç inmiş.
    static void Kumsal(Transform kok)
    {
        var t = new GameObject("KumsalIzleri").transform; t.SetParent(kok, false);
        var iz = Malzeme("PaletIzi", new Color(.45f, .4f, .3f)); var varil = Malzeme("BosVaril", new Color(.38f, .25f, .14f), parlaklik: .3f, metal: .4f);
        for (int i = 0; i < 3; i++)
        {
            float x = -560 + i * 22, z0 = Kiyi(x) - 6;
            for (int k = 0; k < 9; k++)
            {
                float z = z0 - k * 9, xx = x + k * 1.6f;
                foreach (float s in new[] { -1.6f, 1.6f }) Parca(t, "PaletIzi", PrimitiveType.Cube, new Vector3(xx + s, Yukseklik(xx + s, z) + .03f, z), new Vector3(.8f, .05f, 8.5f), iz, new Vector3(0, -10, 0));
            }
        }
        var variller = new GameObject("BosVariller").transform; variller.SetParent(t, false);
        for (int i = 0; i < 7; i++)
        {
            float x = -610 + (i % 4) * 4.5f + (i / 4) * 2, z = Kiyi(x) - 70 - (i / 4) * 5;
            bool devrik = i % 3 == 1;
            var v = Parca(variller, "BosVaril", PrimitiveType.Cylinder, new Vector3(x, Yukseklik(x, z) + (devrik ? .45f : .9f), z), new Vector3(.9f, .9f, .9f), varil, devrik ? new Vector3(90, i * 40, 0) : new Vector3(0, i * 25, 0));
            v.AddComponent<CapsuleCollider>();
        }
        variller.gameObject.AddComponent<Bolum5Engel>();
    }

    // Hafta 11 · yol bulma: kumsal ızgarası, toplanma noktası ve tankların etrafından dolaşacağı kaya ve enkaz.
    public static readonly Vector3 ToplanmaNoktasi = new Vector3(-40, 0, 340);
    static Bolum5Yol YolAgi(Transform kok)
    {
        var t = new GameObject("KumsalYolAgi").transform; t.SetParent(kok, false);
        var ag = t.gameObject.AddComponent<Bolum5Yol>();
        ag.xAraligi = new Vector2(-720, 720); ag.zAraligi = new Vector2(230, 600); ag.hucre = 5; ag.pay = 3.5f; ag.enAlcak = -1.6f; ag.enYuksek = 30; ag.enDik = 26;
        // Toplanma noktası: geçidin çıkışında kum torbalı bir mevzi ve bayrak direği (insansız, bayraksız sancak: düz renk bez)
        var top = new GameObject("ToplanmaNoktasi").transform; top.SetParent(t, false);
        top.position = new Vector3(ToplanmaNoktasi.x, Yukseklik(ToplanmaNoktasi.x, ToplanmaNoktasi.z), ToplanmaNoktasi.z);
        var kum = Malzeme("KumTorbasi", new Color(.58f, .52f, .38f)); var direk = Malzeme("Direk", new Color(.3f, .28f, .26f)); var bez = Malzeme("IsaretBezi", new Color(.85f, .3f, .15f));
        for (int i = 0; i < 14; i++) { float a = i * 360f / 14 * Mathf.Deg2Rad; Parca(top, "KumTorbasi", PrimitiveType.Cube, new Vector3(Mathf.Sin(a) * 40, .5f, Mathf.Cos(a) * 40), new Vector3(5, 1, 2), kum, new Vector3(0, i * 360f / 14, 0)); }
        Parca(top, "Direk", PrimitiveType.Cylinder, new Vector3(0, 7, 0), new Vector3(.4f, 7, .4f), direk);
        Parca(top, "IsaretBezi", PrimitiveType.Cube, new Vector3(2.4f, 12.5f, 0), new Vector3(4.6f, 2.6f, .1f), bez);
        ag.toplanma = top;
        // Kayalıklar: her şeritten toplanma noktasına giden düz çizginin üstünde; tank etrafından dolaşır.
        var kaya = Malzeme("KumsalKayasi", new Color(.44f, .41f, .37f));
        int arazi = LayerMask.NameToLayer("Arazi");
        for (int i = 0; i < SeritX.Length; i++)
        {
            Vector3 inis = new Vector3(SeritX[i], 0, Kiyi(SeritX[i])), p = Vector3.Lerp(inis, ToplanmaNoktasi, .4f);
            var k = new GameObject("Kayalik_" + (i + 1)).transform; k.SetParent(t, false); k.position = new Vector3(p.x, Yukseklik(p.x, p.z), p.z);
            for (int j = 0; j < 5; j++)
            {
                float a = j * 72 + i * 20; Vector3 o = Quaternion.Euler(0, a, 0) * Vector3.forward * (j == 0 ? 0 : 7.5f);
                float boy = j == 0 ? 15 : 9 + (j % 3) * 2;
                var b = Parca(k, "Kaya", PrimitiveType.Sphere, o + Vector3.up * boy * .25f, new Vector3(boy * 1.3f, boy * .8f, boy), kaya, new Vector3(j * 17, a, j * 9));
                b.AddComponent<SphereCollider>(); b.layer = arazi;
            }
            k.gameObject.AddComponent<Bolum5Engel>();
        }
        // Eski çıkarma gemisi enkazı: kıyıya oturmuş, paslı (çevresel anlatım + engel)
        var enkaz = new GameObject("EskiEnkaz").transform; enkaz.SetParent(t, false);
        float ex = -470, ez = Kiyi(ex) - 40; enkaz.SetPositionAndRotation(new Vector3(ex, Yukseklik(ex, ez) - .8f, ez), Quaternion.Euler(4, 35, -9));
        var pas = Malzeme("Pas", new Color(.38f, .22f, .13f));
        var tekne = Parca(enkaz, "Tekne", PrimitiveType.Cube, new Vector3(0, .8f, 0), new Vector3(9, 2.6f, 26), pas); tekne.AddComponent<BoxCollider>();
        Parca(enkaz, "Kopru", PrimitiveType.Cube, new Vector3(0, 3.2f, -10), new Vector3(6, 3, 3.5f), pas);
        Parca(enkaz, "DevrikRampa", PrimitiveType.Cube, new Vector3(0, -.2f, 15), new Vector3(8, .35f, 6), pas, new Vector3(-12, 0, 0));
        enkaz.gameObject.AddComponent<Bolum5Engel>();
        return ag;
    }

    // ================= Prefablar

    static Bolum5KaraTank KaraTankPrefab()
    {
        var root = new GameObject("KaraTank");
        var model = new GameObject("Model"); model.transform.SetParent(root.transform, false);
        TankGovdesi(model.transform, 1f);
        var col = model.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.25f, 0); col.size = new Vector3(3.8f, 2.6f, 6.8f);
        root.AddComponent<Bolum5KaraTank>();
        return Kaydet(root, "KaraTank").GetComponent<Bolum5KaraTank>();
    }

    // İnsansız tank gövdesi (kapak kapalı).
    static void TankGovdesi(Transform model, float olcek)
    {
        var zirh = Malzeme("TankZirh", new Color(.3f, .32f, .22f)); var palet = Malzeme("TankPalet", new Color(.12f, .12f, .11f));
        var k = new GameObject("Tank").transform; k.SetParent(model, false); k.localScale = Vector3.one * olcek;
        Parca(k, "Govde", PrimitiveType.Cube, new Vector3(0, 1.0f, 0), new Vector3(3.2f, 1.1f, 6.0f), zirh);
        Parca(k, "OnEgim", PrimitiveType.Cube, new Vector3(0, 1.15f, 3.1f), new Vector3(3.2f, .8f, 1.2f), zirh, new Vector3(35, 0, 0));
        foreach (float x in new[] { -1.65f, 1.65f }) Parca(k, "Palet", PrimitiveType.Cube, new Vector3(x, .55f, 0), new Vector3(.8f, 1.1f, 6.6f), palet);
        Parca(k, "Taret", PrimitiveType.Cube, new Vector3(0, 1.95f, -.3f), new Vector3(2.3f, .9f, 2.6f), zirh);
        Parca(k, "Kapak", PrimitiveType.Cylinder, new Vector3(.4f, 2.45f, -.7f), new Vector3(.7f, .08f, .7f), zirh);
        Parca(k, "Namlu", PrimitiveType.Cylinder, new Vector3(0, 2.05f, 2.7f), new Vector3(.24f, 1.7f, .24f), palet, new Vector3(90, 0, 0));
    }

    static Bolum5Gemi GemiPrefab(Bolum5KaraTank tank)
    {
        var root = new GameObject("CikarmaGemisi");
        var model = new GameObject("Model"); model.transform.SetParent(root.transform, false);
        var govde = Malzeme("GemiGovde", new Color(.36f, .4f, .43f), parlaklik: .35f, metal: .2f); var koyu = Malzeme("GemiKoyu", new Color(.2f, .22f, .24f)); var guverte = Malzeme("GemiGuverte", new Color(.3f, .31f, .3f));
        var su = Malzeme("GemiSuHatti", new Color(.32f, .12f, .1f));
        Parca(model.transform, "Tekne", PrimitiveType.Cube, new Vector3(0, .1f, 0), new Vector3(9, 2.6f, 30), govde);
        Parca(model.transform, "SuHatti", PrimitiveType.Cube, new Vector3(0, -.9f, 0), new Vector3(9.1f, .7f, 30.1f), su);
        Parca(model.transform, "Guverte", PrimitiveType.Cube, new Vector3(0, 1.42f, 0), new Vector3(7.6f, .1f, 28), guverte);
        foreach (int s in new[] { -1, 1 }) Parca(model.transform, "Borda", PrimitiveType.Cube, new Vector3(s * 4.3f, 2.6f, -.5f), new Vector3(.4f, 2.4f, 29), govde);
        Parca(model.transform, "Kopru", PrimitiveType.Cube, new Vector3(0, 4.2f, -12.6f), new Vector3(6, 3.6f, 3.6f), govde);
        Parca(model.transform, "KopruCam", PrimitiveType.Cube, new Vector3(0, 4.9f, -10.75f), new Vector3(5, .8f, .1f), Malzeme("GemiCam", new Color(.15f, .22f, .26f), parlaklik: .9f));
        Parca(model.transform, "Direk", PrimitiveType.Cylinder, new Vector3(0, 8.4f, -12.8f), new Vector3(.25f, 2.6f, .25f), koyu);
        Parca(model.transform, "Baca", PrimitiveType.Cylinder, new Vector3(1.6f, 6.6f, -13.4f), new Vector3(1.1f, .9f, 1.1f), koyu);
        // Güvertede 3 tank (yük): inen her tankta biri kaybolur
        var yukler = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            var y = new GameObject("Yuk_" + (i + 1)); y.transform.SetParent(model.transform, false); y.transform.localPosition = new Vector3(0, 1.45f, 8.2f - i * 7.4f);
            TankGovdesi(y.transform, .82f); yukler[i] = y;
        }
        // Rampa: pruvada; kapalıyken dik durur, açılınca kıyıya iner
        var rampa = new GameObject("Rampa").transform; rampa.SetParent(root.transform, false); rampa.localPosition = new Vector3(0, 1.4f, 15.1f);
        Parca(rampa, "RampaLevha", PrimitiveType.Cube, new Vector3(0, 3.1f, .15f), new Vector3(8.2f, 6.2f, .35f), koyu);
        var col = model.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.8f, 0); col.size = new Vector3(9.6f, 5.6f, 31);
        var dumanGo = new GameObject("Duman"); dumanGo.transform.SetParent(root.transform, false); dumanGo.transform.localPosition = new Vector3(0, 6f, -4f); dumanGo.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var hasar = root.AddComponent<Rota5TopHasari>(); hasar.enCokCan = 260;
        var g = root.AddComponent<Bolum5Gemi>();
        g.model = model; g.rampa = rampa; g.yukler = yukler; g.makineliHasari = hasar; g.tankPrefab = tank;
        g.duman = Duman(dumanGo, true, .7f, 7, new Vector2(3, 5.5f), 3.5f, 18);
        g.hiz = 12; g.indirmeAraligi = 4; g.tankSayisi = 3; g.cekilMesafesi = 1150; // boşalan gemi koydan çıkar
        return Kaydet(root, "CikarmaGemisi").GetComponent<Bolum5Gemi>();
    }

    static Bolum5DusmanUcak DusmanUcakPrefab(Mermi mermi)
    {
        var root = new GameObject("DusmanUcak");
        var model = new GameObject("Model"); model.transform.SetParent(root.transform, false);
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
        var d = root.AddComponent<Bolum5DusmanUcak>(); d.model = model; d.namlu = namlu; d.mermiPrefab = mermi; d.makineliHasari = hasar;
        d.duman = Duman(dumanGo, true, .75f, 3.5f, new Vector2(1.2f, 2), 3, 30);
        var sh = d.duman.shape; sh.angle = 3; sh.radius = .3f; var mm = d.duman.main; mm.startSpeed = .5f; mm.gravityModifier = 0;
        d.menzil = 420; d.atisAraligi = .45f; d.hasar = 2; d.sacilma = 1.8f; d.hiz = 34;
        return Kaydet(root, "DusmanUcak").GetComponent<Bolum5DusmanUcak>();
    }

    static Bomba BombaPrefab(Bomba kaynak)
    {
        string path = Pre + "/Bolum5Bomba.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) AssetDatabase.DeleteAsset(path);
        var temp = (GameObject)PrefabUtility.InstantiatePrefab(kaynak.gameObject);
        PrefabUtility.UnpackPrefabInstance(temp, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
        foreach (var c in temp.GetComponents<MonoBehaviour>())
            if (c is Rota7BombaHasari || c is Rota5DepoHasari || c is Bolum4BombaHasari) Object.DestroyImmediate(c);
        temp.AddComponent<Bolum5BombaHasari>();
        var p = PrefabUtility.SaveAsPrefabAsset(temp, path).GetComponent<Bomba>();
        Object.DestroyImmediate(temp);
        return p;
    }

    static GameObject Kaydet(GameObject root, string ad)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(root, Pre + "/" + ad + ".prefab");
        Object.DestroyImmediate(root);
        return p;
    }

    // ================= Yardımcılar (Bölüm 4 kurucusundakilerle aynı; varlıklar Assets/Bolum5 altına yazılır)

    // Denge verisi bir kez oluşturulur; sonra elle (veriye göre) değiştirilir, kurucu üzerine yazmaz.
    public const string DengeYolu = "Assets/Bolum7/Denge/Denge.asset";
    static Bolum7Denge DengeVerisi()
    {
        var d = AssetDatabase.LoadAssetAtPath<Bolum7Denge>(DengeYolu);
        if (d != null) return d;
        if (!AssetDatabase.IsValidFolder("Assets/Bolum7/Denge")) AssetDatabase.CreateFolder("Assets/Bolum7", "Denge");
        d = ScriptableObject.CreateInstance<Bolum7Denge>(); AssetDatabase.CreateAsset(d, DengeYolu); AssetDatabase.SaveAssets();
        return d;
    }

    static void Klasorler()
    {
        foreach (var p in new[] { klasor, Mat, Pre, Ara, Mod })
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
        m.enableInstancing = true;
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
        float n = 0, amp = 1, f = 1f / 1000f, tot = 0;
        for (int o = 0; o < 5; o++)
        {
            float p = Mathf.PerlinNoise(x * f + 51.7f + o * 17, z * f + 23.3f + o * 5);
            if (o < 2) p = 1 - Mathf.Abs(2 * p - 1);
            n += p * amp; tot += amp; amp *= .5f; f *= 2.05f;
        }
        return n / tot;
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

    static void SahneListesi()
    {
        // Sahne yeniden oluşturulunca GUID'i değişir: eski kaydı atıp yenisini (güncel GUID ile) yaz.
        // Yoldan kurulan kayıt eski GUID'i taşıyabiliyor (H-01, ikinci bulgu): GUID'i varlık veritabanından açıkça al,
        // eski kaydı önce listeden çıkar ki Unity değişikliği "aynı yol, değişiklik yok" diye atlamasın.
        AssetDatabase.ImportAsset(sahne, ImportAssetOptions.ForceSynchronousImport);
        var guid = new GUID(AssetDatabase.AssetPathToGUID(sahne));
        var scenes = EditorBuildSettings.scenes.ToList();
        int yer = scenes.FindIndex(s => s.path == sahne);
        if (yer >= 0) { scenes.RemoveAt(yer); EditorBuildSettings.scenes = scenes.ToArray(); }
        var kayit = new EditorBuildSettingsScene(guid, true) { guid = guid };
        if (yer >= 0) scenes.Insert(yer, kayit); else scenes.Add(kayit);
        EditorBuildSettings.scenes = scenes.ToArray();
        var profile = BuildProfile.GetActiveBuildProfile();
        if (profile != null && profile.overrideGlobalScenes)
        {
            var ps = profile.scenes.ToList();
            int py = ps.FindIndex(s => s.path == sahne);
            if (py >= 0) ps[py] = kayit; else ps.Add(kayit);
            profile.scenes = ps.ToArray(); EditorUtility.SetDirty(profile);
        }
    }

    static void MenuyeEkle(int bolum)
    {
        var menuScene = EditorSceneManager.OpenScene(HangarAnaMenu.MenuScene, OpenSceneMode.Single);
        var menu = All<HangarAnaMenu>(menuScene).Single();
        bool degisti = false;
        if (menu.GetComponent<Bolum5Menu>() == null) { menu.gameObject.AddComponent<Bolum5Menu>(); degisti = true; }
        if (bolum >= 6 && menu.GetComponent<Bolum6Menu>() == null) { menu.gameObject.AddComponent<Bolum6Menu>(); degisti = true; }
        if (bolum >= 7 && menu.GetComponent<Bolum7Menu>() == null) { menu.gameObject.AddComponent<Bolum7Menu>(); degisti = true; }
        if (degisti) { EditorSceneManager.MarkSceneDirty(menuScene); EditorSceneManager.SaveScene(menuScene); }
    }
}
