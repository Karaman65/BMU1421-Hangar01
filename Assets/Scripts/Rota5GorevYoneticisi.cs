using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Rota5GorevYoneticisi : MonoBehaviour
{
    public Rota5UcakReferansi ucak;
    public Rota4UcakKontrol ucus;
    public Rota4CrashDetector kaza;
    public BombaYuku yuk;
    public Transform pist;
    public Rota5MuhimmatDeposu[] depolar;
    public TopcuAtes[] toplar;
    [Min(0),Tooltip("Hafta5 foyu depo puani belirtmiyor. 100, Rota4 ana hedef degerinden alinan ayarlanabilir proje tercihidir.")] public int depoPuani=100;
    public int Puan {get;private set;}
    [Min(1)] public float baslangicSuresi=180;
    [Min(0)] public float ikmalEkSuresi=90;
    [Min(0)] public int enCokIkmal=2;
    [Min(.1f)] public float ikmalBekleme=3;
    [Min(0)] public float ikmalHizi=3;
    [Min(10)] public float ayrilmaMesafesi=200;
    public bool Bitti {get;private set;}
    public bool Kazandi {get;private set;}
    public string Neden {get;private set;}="";
    public float KalanSure {get;private set;}
    public float GecenSure {get;private set;}
    public int KullanilanIkmal {get;private set;}
    public int AtilanBomba {get;private set;}
    public int YokEdilen=>yikilan.Count;
    public float IkmalIlerlemesi=>Mathf.Clamp01(bekleme/Mathf.Max(.1f,ikmalBekleme));
    public bool UstenAyrildi {get;private set;}
    public event Action Degisti;
    public event Action GorevBitti;
    readonly HashSet<Rota5MuhimmatDeposu> yikilan=new HashSet<Rota5MuhimmatDeposu>();
    float bekleme;int oncekiYuk;
    public string IkmalDurumu=>Bitti?Neden:KullanilanIkmal>=enCokIkmal?"İKMAL HAKKI TÜKENDİ":
        yuk.Kalan>0?$"İKMAL {enCokIkmal-KullanilanIkmal} HAK · ÖNCE BOMBALARI KULLAN":
        !UstenAyrildi?"İKMAL İÇİN ÖNCE ÜSTEN UZAKLAŞ":
        bekleme>0?$"İKMAL %{IkmalIlerlemesi*100:0}":"ÜSSE İN · SPACE İLE DUR · 3 SANİYE BEKLE";
    void Awake(){KalanSure=baslangicSuresi;}
    void OnEnable()
    {
        if(ucak!=null&&ucak.saglik!=null)ucak.saglik.Oldu+=SaglikBitti;
        if(kaza!=null)kaza.Crashed+=Kaza;
        if(yuk!=null){oncekiYuk=yuk.Kalan;yuk.YukDegisti+=YukDegisti;}
        if(depolar!=null)foreach(var d in depolar)if(d!=null)d.YokOldu+=DepoYikildi;
    }
    void OnDisable()
    {
        if(ucak!=null&&ucak.saglik!=null)ucak.saglik.Oldu-=SaglikBitti;
        if(kaza!=null)kaza.Crashed-=Kaza;
        if(yuk!=null)yuk.YukDegisti-=YukDegisti;
        if(depolar!=null)foreach(var d in depolar)if(d!=null)d.YokOldu-=DepoYikildi;
    }
    void YukDegisti(int value){if(!Bitti&&value<oncekiYuk)AtilanBomba+=oncekiYuk-value;oncekiYuk=value;Degisti?.Invoke();}
    void SaglikBitti(){Bitir(false,"UÇAK VURULDU");}
    void Kaza(string reason){Bitir(false,"ÇAKILDIN! — "+reason);}
    void DepoYikildi(Rota5MuhimmatDeposu d)
    {
        if(Bitti||Array.IndexOf(depolar,d)<0||!yikilan.Add(d))return;
        Puan+=Mathf.Max(0,depoPuani);
        Degisti?.Invoke();if(yikilan.Count==depolar.Length&&depolar.Length>0)Bitir(true,"TÜM MÜHİMMAT DEPOLARI İMHA EDİLDİ");
    }
    void Update(){Guncelle(Time.deltaTime);}
    // Same clock/eligibility path used by Update and controlled Play fixtures.
    public void Guncelle(float dt)
    {
        if(Bitti)return;
        dt=Mathf.Max(0,dt);GecenSure+=Mathf.Min(dt,KalanSure);KalanSure=Mathf.Max(0,KalanSure-dt);
        if(KalanSure<=0){Bitir(false,"SÜRE DOLDU");return;}
        if(ucak==null||ucus==null||pist==null||yuk==null)return;
        Vector3 local=pist.InverseTransformPoint(ucak.fizikKoku.position);
        bool ground=ucak.Agl(out float agl);
        if(!ucus.Yerde&&ground&&agl>5&&new Vector2(local.x,local.z).magnitude>ayrilmaMesafesi)UstenAyrildi=true;
        float tilt=Vector3.Angle(ucak.fizikKoku.up,Vector3.up);
        bool eligible=UstenAyrildi&&KullanilanIkmal<enCokIkmal&&yuk.Kalan==0&&ucus.Yerde&&ground&&agl<3
            &&Mathf.Abs(local.x)<9&&Mathf.Abs(local.z)<145&&ucak.govde.linearVelocity.magnitude<=ikmalHizi&&tilt<18;
        bekleme=eligible?bekleme+dt:0;
        if(bekleme>=ikmalBekleme&&yuk.IkmalEt())
        {KullanilanIkmal++;KalanSure+=ikmalEkSuresi;UstenAyrildi=false;bekleme=0;Degisti?.Invoke();}
    }
    void Bitir(bool success,string reason)
    {
        if(Bitti)return;Bitti=true;Kazandi=success;Neden=reason;bekleme=0;
        if(ucus!=null)ucus.enabled=false;if(kaza!=null)kaza.enabled=false;if(yuk!=null)yuk.enabled=false;
        if(ucak!=null&&ucak.govde!=null){var rb=ucak.govde;if(!rb.isKinematic){rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;}rb.isKinematic=true;}
        if(toplar!=null)foreach(var gun in toplar)if(gun!=null)gun.enabled=false;
        foreach(var root in gameObject.scene.GetRootGameObjects())
        {
            foreach(var b in root.GetComponentsInChildren<Bomba>()){b.enabled=false;Destroy(b.gameObject);}
            foreach(var m in root.GetComponentsInChildren<Mermi>()){m.enabled=false;Destroy(m.gameObject);}
        }
        Degisti?.Invoke();GorevBitti?.Invoke();
    }
    public void YenidenBaslat()
    {
        if(!Bitti)return;
        string path=gameObject.scene.path;
        if(!Application.CanStreamedLevelBeLoaded(path)){Debug.LogError("Rota5 etkin Build Profile sahne listesinde bulunamadı.");return;}
        Time.timeScale=1;SceneManager.LoadScene(path);
    }
}
