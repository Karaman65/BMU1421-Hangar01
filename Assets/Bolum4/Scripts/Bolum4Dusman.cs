using UnityEngine;
using UnityEngine.SceneManagement;

// Tek sınıf, üç düşman türü. Her tür kendi prefab'ından gelir (Assets/Bolum4/Prefablar).
// Her düşman tek bombayla susar (kilit + güdümlü bomba).
// Tank: makineli işlemez, yalnız bombayla susar; trene ateş eder.
// Uçaksavar: bomba ya da makineliyle susar, yalnız alçaktaki uçağa ateş eder.
// Düşman uçağı: bomba ya da makineliyle susar, hem trene hem oyuncuya ateş eder; vurulunca dumanla geri çekilir, düşmez.
// Oyunda insan yoktur (GDD §9.3): araçlar boş/insansız görünür.
[DisallowMultipleComponent]
public sealed class Bolum4Dusman : MonoBehaviour
{
    public enum Tur { Tank, Ucaksavar, Ucak }
    public Tur tur;
    [Header("Bağlantılar (Gorev Start'ta tamamlar)")]
    public Bolum4Gorev gorev;
    public Mermi mermiPrefab;
    [Tooltip("Gövde: belirene kadar gizli kalan görsel ve çarpışma kökü.")] public GameObject model;
    public Transform taret, namlu;
    public ParticleSystem duman;
    public Rota5TopHasari makineliHasari;

    [Header("Ortaya çıkış")]
    [Tooltip("Tren hat üzerinde bu mesafeye gelince belirir (metre).")] public float belirmeS;
    public int bolge;

    [Header("Ateş")]
    [Min(10)] public float menzil = 450;
    [Min(.05f)] public float atisAraligi = 2.5f;
    [Min(0)] public int hasar = 3;
    [Range(0, 15)] public float sacilma = 1.5f;
    [Tooltip("Uçaksavar yalnız uçak bu yüksekliğin (yerden) altındayken ateş eder.")] public float alcakIrtifa = 220;

    [Header("Uçak uçuşu")]
    public float ucakHizi = 34, donusHizi = 55, yorungeYaricapi = 230, yorungeYuksekligi = 110;

    public bool Belirdi { get; private set; }
    public bool Susturuldu { get; private set; }
    public float SusmaZamani { get; private set; } = -1;

    double sonrakiAtis; float yorungeAci; bool hedefOyuncu; float cekilme;

    void Start()
    {
        if (gorev == null) gorev = FindFirstObjectByType<Bolum4Gorev>();
        if (makineliHasari == null) makineliHasari = GetComponent<Rota5TopHasari>();
        if (model != null) model.SetActive(false);
        if (duman != null) duman.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        yorungeAci = Random.value * 360f;
        sonrakiAtis = Time.timeAsDouble + 1.5 + Random.value;
    }

    void Update()
    {
        if (gorev == null || gorev.Bitti) return;
        if (!Belirdi)
        {
            if (gorev.tren.Ilerleme >= belirmeS) Belir();
            else return;
        }
        if (!Susturuldu && makineliHasari != null && makineliHasari.Imha) Sustur();
        if (tur == Tur.Ucak) Uc();
        if (Susturuldu) return;
        Ates();
    }

    void Belir()
    {
        Belirdi = true;
        if (model != null) model.SetActive(true);
        if (tur == Tur.Ucak)
        {
            // Trenin önünden, yüksekten gelir.
            var r = gorev.tren.ray; float s = Mathf.Min(r.Uzunluk, gorev.tren.Ilerleme + 1100);
            Vector3 p = r.Konum(s) + Vector3.up * 260 + Vector3.Cross(Vector3.up, r.Yon(s)) * (bolge % 2 == 0 ? 180 : -180) * (transform.GetSiblingIndex() % 2 == 0 ? 1 : -1);
            transform.position = p;
            transform.rotation = Quaternion.LookRotation(gorev.tren.Konum - p);
        }
    }

    /// <summary>Bomba isabetinde (her tür) ya da makineli hasarı dolunca (uçaksavar, uçak) çağrılır.</summary>
    public void Sustur()
    {
        if (Susturuldu) return;
        Susturuldu = true; SusmaZamani = Time.time;
        if (duman != null) duman.Play(true);
        if (tur != Tur.Ucak)
        {
            // Susan araç kararır ve tüter; enkaz çarpışması yerinde kalır.
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer) continue;
                var b = new MaterialPropertyBlock(); r.GetPropertyBlock(b); b.SetColor("_BaseColor", new Color(.1f, .09f, .08f)); r.SetPropertyBlock(b);
            }
        }
        gorev.DusmanSustu(this);
    }

    float ZemindenYukseklik(Vector3 p)
    {
        var t = Terrain.activeTerrain; if (t == null) return p.y;
        return p.y - (t.SampleHeight(p) + t.transform.position.y);
    }

    void Uc()
    {
        float dt = Time.deltaTime; Vector3 hedef;
        if (Susturuldu)
        {
            // Geri çekil: trenden uzaklaş, tırman; bir süre sonra görüş dışında kaybol.
            cekilme += dt;
            Vector3 uzak = transform.position - gorev.tren.Konum; uzak.y = 0;
            if (uzak.sqrMagnitude < 1) uzak = transform.forward;
            hedef = transform.position + uzak.normalized * 400 + Vector3.up * 160;
            if (cekilme > 22 && model != null) { model.SetActive(false); if (duman != null) duman.Stop(true, ParticleSystemStopBehavior.StopEmitting); enabled = false; }
        }
        else
        {
            Vector3 oyuncu = gorev.ucak.fizikKoku.position;
            hedefOyuncu = Vector3.Distance(oyuncu, transform.position) < 550 && gorev.ucak.saglik.Can > 0;
            if (hedefOyuncu) hedef = oyuncu + gorev.OyuncuHizi * 1.2f;
            else
            {
                yorungeAci += ucakHizi / Mathf.Max(50, yorungeYaricapi) * Mathf.Rad2Deg * dt;
                Vector3 off = Quaternion.Euler(0, yorungeAci, 0) * Vector3.forward * yorungeYaricapi;
                hedef = gorev.tren.Konum + off + Vector3.up * yorungeYuksekligi;
                // Yörüngedeyken arada trene dalış: burun trene dönük olsun.
                if (Mathf.Repeat(yorungeAci, 360) < 70) hedef = gorev.tren.Konum + Vector3.up * 35;
            }
        }
        Vector3 istenen = hedef - transform.position;
        if (ZemindenYukseklik(transform.position) < 60) istenen.y = Mathf.Max(istenen.y, istenen.magnitude * .6f);
        if (istenen.sqrMagnitude < 1) istenen = transform.forward;
        Quaternion hedefDonus = Quaternion.LookRotation(istenen.normalized, Vector3.up);
        float onceYaw = transform.eulerAngles.y;
        Quaternion yeni = Quaternion.RotateTowards(Quaternion.LookRotation(transform.forward, Vector3.up), hedefDonus, donusHizi * dt);
        float yawHizi = Mathf.DeltaAngle(onceYaw, yeni.eulerAngles.y) / Mathf.Max(.0001f, dt);
        transform.rotation = yeni * Quaternion.Euler(0, 0, Mathf.Clamp(-yawHizi * .9f, -50, 50));
        transform.position += transform.forward * ucakHizi * (Susturuldu ? .8f : 1f) * dt;
    }

    void Ates()
    {
        if (mermiPrefab == null) return;
        Vector3 cikis = namlu != null ? namlu.position : transform.position + Vector3.up * 2;
        Saglik hedefSaglik; Vector3 hedefNokta, hedefHiz;
        var oyuncu = gorev.ucak;
        switch (tur)
        {
            case Tur.Tank:
                hedefSaglik = gorev.tren.Saglik; hedefNokta = gorev.TrenHedefNoktasi(cikis); hedefHiz = gorev.tren.HizVektoru; break;
            case Tur.Ucaksavar:
                hedefSaglik = oyuncu.saglik; hedefNokta = oyuncu.fizikKoku.position + oyuncu.fizikKoku.up * .8f; hedefHiz = gorev.OyuncuHizi;
                if (ZemindenYukseklik(hedefNokta) > alcakIrtifa) { Nisan(hedefNokta - cikis); return; }
                break;
            default:
                if (hedefOyuncu) { hedefSaglik = oyuncu.saglik; hedefNokta = oyuncu.fizikKoku.position; hedefHiz = gorev.OyuncuHizi; }
                else { hedefSaglik = gorev.tren.Saglik; hedefNokta = gorev.TrenHedefNoktasi(cikis); hedefHiz = gorev.tren.HizVektoru; }
                break;
        }
        if (hedefSaglik == null || hedefSaglik.Can <= 0) return;
        float mesafe = Vector3.Distance(cikis, hedefNokta);
        if (mesafe > menzil) return;
        // Basit öncelikli nişan: mermi varana kadar hedefin gideceği yer.
        Vector3 onde = hedefNokta + hedefHiz * (mesafe / Mermi.Hiz);
        Vector3 yon = (onde - cikis).normalized;
        Nisan(yon);
        if (tur == Tur.Ucak && Vector3.Angle(transform.forward, yon) > 30) return;
        if (Time.timeAsDouble < sonrakiAtis) return;
        sonrakiAtis = Time.timeAsDouble + atisAraligi * Random.Range(.85f, 1.15f);
        if (sacilma > 0) yon = Quaternion.Euler(Random.Range(-sacilma, sacilma), Random.Range(-sacilma, sacilma), 0) * yon;
        var m = Instantiate(mermiPrefab, cikis, Quaternion.LookRotation(yon));
        SceneManager.MoveGameObjectToScene(m.gameObject, gameObject.scene);
        m.hasar = hasar; m.Baslat(transform, hedefSaglik, yon);
        if (namlu != null && namlu.childCount > 0) { var flas = namlu.GetComponentInChildren<ParticleSystem>(); if (flas != null) flas.Play(); }
    }

    void Nisan(Vector3 yon)
    {
        if (taret == null || yon.sqrMagnitude < .001f) return;
        Vector3 yatay = Vector3.ProjectOnPlane(yon, Vector3.up);
        if (yatay.sqrMagnitude > .001f) taret.rotation = Quaternion.Slerp(taret.rotation, Quaternion.LookRotation(yatay, Vector3.up), Time.deltaTime * 3);
        if (namlu != null && tur == Tur.Ucaksavar) namlu.rotation = Quaternion.Slerp(namlu.rotation, Quaternion.LookRotation(yon, Vector3.up), Time.deltaTime * 4);
    }
}
