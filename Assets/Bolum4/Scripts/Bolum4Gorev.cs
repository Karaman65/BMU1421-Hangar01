using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bölüm 4 · Kurşun Dağları görev akışı:
// kalkış (trenin üstünde, havada) → üç ateş bölgesi → tren güvenli bölgede → üsse dön → Görev tamam.
// Başarısızlık: trenin canı biterse "TREN DURDU", uçağın canı biterse "VURULDUN"; bölüm baştan başlar.
[DefaultExecutionOrder(-20), DisallowMultipleComponent]
public sealed class Bolum4Gorev : MonoBehaviour
{
    public enum Asama { Koru, UsseDon, Bitti }

    [Header("Oyuncu uçağı (Bölüm 3'teki uçak)")]
    public Rota4UcakKontrol ucus;
    public Rota5UcakReferansi ucak;
    public Rota4CrashDetector kaza;
    public BombaYuku yuk;
    public Bolum4Cephane cephane;
    public int ucakEnCokCan = 100;
    [Header("Dünya")]
    public Bolum4Tren tren;
    public Transform us, guvenliBolge;
    [Min(50)] public float usYaricapi = 260, usYuksekligi = 110;
    public Bolum4Dusman[] dusmanlar;
    public string[] bolgeAdlari = { "DAR VADİ", "VİYADÜK", "SON VİRAJ" };
    [Tooltip("Ateş bölgelerinin hat üzerindeki başlangıç/bitiş mesafeleri (m).")] public Vector2[] bolgeAraliklari;
    [Header("Başlangıç")]
    public float baslangicHizi = 34, baslangicGazi = .78f;
    [Min(0)] public float yenidenBaslamaGecikmesi = 4f;

    public Asama Durum { get; private set; } = Asama.Koru;
    public bool Bitti => Durum == Asama.Bitti;
    public bool Kazandi { get; private set; }
    public string Neden { get; private set; } = "";
    public float Sure { get; private set; }
    public int Susturulan { get; private set; }
    public int ToplamDusman => dusmanlar == null ? 0 : dusmanlar.Length;
    public float YenidenBaslamaKalan { get; private set; }
    public event Action Degisti;
    public event Action<string> Bildirim;

    void OnEnable()
    {
        if (ucak != null && ucak.saglik != null) ucak.saglik.Oldu += UcakDustu;
        if (tren != null && tren.GetComponent<Saglik>() != null) tren.GetComponent<Saglik>().Oldu += TrenDurdu;
        if (kaza != null) kaza.Crashed += Cakildi;
    }
    void OnDisable()
    {
        if (ucak != null && ucak.saglik != null) ucak.saglik.Oldu -= UcakDustu;
        if (tren != null && tren.GetComponent<Saglik>() != null) tren.GetComponent<Saglik>().Oldu -= TrenDurdu;
        if (kaza != null) kaza.Crashed -= Cakildi;
    }

    public Bolum4BombaKilidi Kilit { get; private set; }
    public void Duyur(string s) => Bildirim?.Invoke(s);

    void Start()
    {
        Time.timeScale = 1;
        Kilit = GetComponent<Bolum4BombaKilidi>();
        if (Kilit == null) Kilit = gameObject.AddComponent<Bolum4BombaKilidi>();
        Kilit.gorev = this;
        // Rota4UcakKontrol Awake'te hızı sıfırlar; görev uçak trenin üstünde, havadayken başlar.
        if (ucus != null) ucus.HavadaBaslat(baslangicGazi, ucus.transform.forward * baslangicHizi);
        var kam = FindFirstObjectByType<UcakTakipKamerasi>();
        if (kam != null && ucak != null)
        {
            Vector3 f = Vector3.ProjectOnPlane(ucak.fizikKoku.forward, Vector3.up).normalized;
            kam.transform.position = ucak.fizikKoku.position - f * 13 + Vector3.up * 4.5f;
            kam.transform.rotation = Quaternion.LookRotation(ucak.fizikKoku.position - kam.transform.position);
        }
        Bildirim?.Invoke("TRENİ KORU");
    }

    /// <summary>Oyuncunun konumdan ölçülen hızı: düşman nişanı bunu kullanır (kinematik/ışınlanma durumunda da doğru).</summary>
    public Vector3 OyuncuHizi { get; private set; }
    Vector3 oncekiKonum; bool konumVar;
    void FixedUpdate()
    {
        if (ucak == null || ucak.fizikKoku == null) return;
        Vector3 p = ucak.fizikKoku.position;
        if (konumVar) OyuncuHizi = Vector3.Lerp(OyuncuHizi, (p - oncekiKonum) / Time.fixedDeltaTime, .5f);
        oncekiKonum = p; konumVar = true;
    }

    void UcakDustu() => Bitir(false, "VURULDUN");
    void TrenDurdu() => Bitir(false, "TREN DURDU");
    void Cakildi(string s) => Bitir(false, "VURULDUN — ÇAKILDIN: " + s);

    public int AktifBolge
    {
        get
        {
            if (bolgeAraliklari == null || tren == null) return -1;
            for (int i = 0; i < bolgeAraliklari.Length; i++)
            {
                if (tren.Ilerleme >= bolgeAraliklari[i].x && tren.Ilerleme <= bolgeAraliklari[i].y) return i;
                // Bölge süresi bitse de hâlâ ateş eden düşman varsa çatışma sürer.
                if (tren.Ilerleme > bolgeAraliklari[i].y && BolgedeAtesEden(i)) return i;
            }
            return -1;
        }
    }
    bool BolgedeAtesEden(int b)
    {
        foreach (var d in dusmanlar) if (d != null && d.bolge == b && d.Belirdi && !d.Susturuldu && Vector3.Distance(d.transform.position, tren.Konum) < d.menzil) return true;
        return false;
    }
    public int SiradakiBolge
    {
        get
        {
            if (bolgeAraliklari == null) return -1;
            for (int i = 0; i < bolgeAraliklari.Length; i++) if (tren.Ilerleme < bolgeAraliklari[i].x) return i;
            return -1;
        }
    }

    public string GorevMetni
    {
        get
        {
            switch (Durum)
            {
                case Asama.UsseDon: return "TREN GÜVENDE — ÜSSE DÖN";
                case Asama.Bitti: return Neden;
            }
            int a = AktifBolge;
            if (a >= 0) return $"ATEŞ BÖLGESİ {a + 1}: {bolgeAdlari[a]} — DÜŞMANLARI SUSTUR";
            int n = SiradakiBolge;
            return n >= 0 ? $"SAKİN — SIRADAKİ: {bolgeAdlari[n]} ({Mathf.Max(0, (bolgeAraliklari[n].x - tren.Ilerleme) / Mathf.Max(.1f, tren.Hiz)):0} sn)" : "SON DÜZLÜK — TRENİ GÜVENLİ BÖLGEYE GÖTÜR";
        }
    }

    /// <summary>Trenin, atıcıya en yakın aracının merkezi.</summary>
    public Vector3 TrenHedefNoktasi(Vector3 atici)
    {
        Transform best = null; float bd = float.MaxValue;
        foreach (var a in tren.araclar) { float d = (a.position - atici).sqrMagnitude; if (d < bd) { bd = d; best = a; } }
        return best != null ? best.position + Vector3.up * 1.8f : tren.Konum;
    }

    public void DusmanSustu(Bolum4Dusman d)
    {
        if (Bitti) return;
        Susturulan++;
        Bildirim?.Invoke(d.tur == Bolum4Dusman.Tur.Tank ? "TANK SUSTU" : d.tur == Bolum4Dusman.Tur.Ucaksavar ? "UÇAKSAVAR SUSTU" : "DÜŞMAN UÇAĞI GERİ ÇEKİLİYOR");
        Degisti?.Invoke();
    }

    public void BombaPatladi(Vector3 nokta, int susan)
    {
        if (susan >= 2) Bildirim?.Invoke($"TEK BOMBA, {susan} HEDEF!");
        else if (susan == 0) Bildirim?.Invoke("BOMBA ISKA — HEDEFE KİLİTLENİP BIRAK");
    }

    void Update()
    {
        if (Bitti) return;
        Sure += Time.deltaTime;
        if (Durum == Asama.Koru && tren.Vardi)
        {
            Durum = Asama.UsseDon; Bildirim?.Invoke("TREN GÜVENLİ BÖLGEDE — ÜSSE DÖN"); Degisti?.Invoke();
        }
        if (Durum == Asama.UsseDon && UsteMi()) Bitir(true, "GÖREV TAMAM — ÜSSE DÖNDÜN");
    }

    public bool UsteMi()
    {
        if (us == null || ucak == null) return false;
        Vector3 p = ucak.fizikKoku.position, d = p - us.position; d.y = 0;
        return d.magnitude <= usYaricapi && p.y - us.position.y <= usYuksekligi;
    }

    public float UsMesafesi => us == null || ucak == null ? 0 : Vector3.Distance(Vector3.ProjectOnPlane(ucak.fizikKoku.position - us.position, Vector3.up), Vector3.zero);

    public void Bitir(bool basari, string neden)
    {
        if (Bitti) return;
        Durum = Asama.Bitti; Kazandi = basari; Neden = neden;
        if (ucus != null) ucus.enabled = false;
        if (yuk != null) yuk.enabled = false;
        if (kaza != null) kaza.enabled = false;
        if (cephane != null && cephane.silah != null) cephane.silah.enabled = false;
        if (ucak != null && ucak.govde != null)
        {
            var rb = ucak.govde;
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            rb.isKinematic = true;
        }
        foreach (var root in gameObject.scene.GetRootGameObjects())
        {
            foreach (var b in root.GetComponentsInChildren<Bomba>()) Destroy(b.gameObject);
            foreach (var m in root.GetComponentsInChildren<Mermi>()) Destroy(m.gameObject);
        }
        Degisti?.Invoke();
        if (!basari) StartCoroutine(BastanBasla());
    }

    IEnumerator BastanBasla()
    {
        YenidenBaslamaKalan = yenidenBaslamaGecikmesi;
        while (YenidenBaslamaKalan > 0) { yield return null; YenidenBaslamaKalan -= Time.unscaledDeltaTime; }
        Yeniden();
    }

    public void Yeniden()
    {
        Time.timeScale = 1;
        string path = gameObject.scene.path;
        if (Application.CanStreamedLevelBeLoaded(path)) SceneManager.LoadScene(path);
        else SceneManager.LoadScene(gameObject.scene.buildIndex >= 0 ? gameObject.scene.buildIndex : 0);
    }
}
