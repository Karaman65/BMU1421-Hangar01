using UnityEngine;
using UnityEngine.SceneManagement;

// Sensor choice is independent of projectile motion and the unchanged health class.
[DefaultExecutionOrder(100)]
public sealed class TopcuAtes : MonoBehaviour
{
    public Rota5Radar radar;
    public SesDinleyici ses;
    public Transform namlu,atesNoktasi;
    public Mermi mermiPrefab;
    public Saglik hedefSaglik;
    public SortieMission gorev;
    public Rota5GorevYoneticisi rota5Gorev;
    [Min(.1f)] public float atisAraligi=.6f;
    [Min(0)] public int hasar=25;
    [Range(0,30),Tooltip("Derece. 6 varsayilan bir dengeleme degeridir; foyde sayi verilmemistir.")] public float bandDisiSacilma=6f;
    private double sonrakiAtis;
    // Same altitude reference as the existing flight HUD: world Y, metres.
    public float Sacilma(float irtifa)=>irtifa<15?bandDisiSacilma:irtifa<=460?0:bandDisiSacilma*.7f;
    public bool HedefSec(out Vector3 position)
    {
        position=default;
        if(radar!=null&&radar.isActiveAndEnabled&&radar.Goruyor&&radar.hedef!=null){position=radar.hedef.position;return true;}
        if(ses!=null&&ses.isActiveAndEnabled&&ses.Duyuyor){position=ses.DuyulanKonum;return true;}
        return false;
    }
    private void LateUpdate()
    {
        if(mermiPrefab==null||hedefSaglik==null||hedefSaglik.Can<=0||atesNoktasi==null||(gorev!=null&&gorev.Finished)||(rota5Gorev!=null&&rota5Gorev.Bitti)||!HedefSec(out var target))return;
        Vector3 aim=target-(namlu!=null?namlu.position:atesNoktasi.position);
        if(aim.sqrMagnitude<.001f)return;
        if(namlu!=null)namlu.rotation=Quaternion.LookRotation(aim.normalized,Vector3.up);
        if(Time.timeAsDouble<sonrakiAtis)return;
        sonrakiAtis=Time.timeAsDouble+Mathf.Max(.1f,atisAraligi);
        Vector3 direction=(target-atesNoktasi.position).normalized;
        float spread=Sacilma(hedefSaglik.transform.position.y);
        if(spread>0)
        {
            // Uniform solid-angle cone; no directional bias or rectangular spread.
            float cos=Mathf.Lerp(1,Mathf.Cos(spread*Mathf.Deg2Rad),Random.value);
            float sin=Mathf.Sqrt(Mathf.Max(0,1-cos*cos)),angle=Random.value*Mathf.PI*2;
            direction=Quaternion.LookRotation(direction)*new Vector3(sin*Mathf.Cos(angle),sin*Mathf.Sin(angle),cos);
        }
        var bullet=Instantiate(mermiPrefab,atesNoktasi.position,Quaternion.LookRotation(direction));
        SceneManager.MoveGameObjectToScene(bullet.gameObject,gameObject.scene);
        bullet.hasar=hasar;bullet.Baslat(transform,hedefSaglik,direction);
    }
}
