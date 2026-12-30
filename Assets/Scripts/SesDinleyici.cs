using UnityEngine;

public sealed class SesDinleyici : MonoBehaviour
{
    public const float SesHizi=343f;
    public UcakSesGecmisi gecmis;
    [Min(0)] public float menzil=1500;
    [Range(0,1)] public float gazEsigi=.25f;
    [SerializeField] private bool duyuyor;
    [SerializeField, Tooltip("Saniye; yayim konumundan aliciya mesafe / 343.")] private float gecikme;
    [SerializeField] private Vector3 duyulanKonum;
    [SerializeField, Tooltip("Gercek ve duyulan konum arasindaki mesafe, metre.")] private float sapma;
    public bool Duyuyor=>duyuyor;
    public float Gecikme=>gecikme;
    public Vector3 DuyulanKonum=>duyulanKonum;
    public float Sapma=>sapma;
    private void LateUpdate(){Algila(Time.timeAsDouble);}
    private void OnDisable(){Sifirla();}
    private void Sifirla(){duyuyor=false;gecikme=0;duyulanKonum=default;sapma=0;}
    public void Algila(double now)
    {
        Sifirla();
        if(gecmis==null || gecmis.ucak==null || !gecmis.isActiveAndEnabled || !gecmis.ucak.isActiveAndEnabled || gecmis.ucak.Gaz<gazEsigi)return;
        Vector3 actual=gecmis.ucak.transform.position;
        float range=Mathf.Max(0,menzil);
        float distance=Vector3.Distance(actual,transform.position);
        if(distance>range)return;
        // Retarded emission time solves tau=|position(now-tau)-listener(now)|/343.
        // Iteration accounts for motion during sound travel, then interpolates samples.
        float delay=distance/SesHizi;
        Vector3 heard=actual;float throttle=0;
        for(int i=0;i<8;i++)
        {
            if(!gecmis.Ornekle(now-delay,out heard,out throttle))return;
            float next=Vector3.Distance(heard,transform.position)/SesHizi;
            if(Mathf.Abs(next-delay)<.00001f){delay=next;break;}delay=next;
        }
        if(!gecmis.Ornekle(now-delay,out heard,out throttle) || throttle<gazEsigi || Vector3.Distance(heard,transform.position)>range)return;
        duyuyor=true;gecikme=delay;duyulanKonum=heard;sapma=Vector3.Distance(actual,heard);
    }
    private void OnDrawGizmos()
    {
        if(gecmis==null || gecmis.ucak==null)return;
        var old=Gizmos.color;
        Gizmos.color=Color.green;Gizmos.DrawWireSphere(gecmis.ucak.transform.position,3);
        if(duyuyor){Gizmos.color=Color.magenta;Gizmos.DrawWireSphere(duyulanKonum,3);Gizmos.DrawLine(transform.position,duyulanKonum);Gizmos.color=Color.yellow;Gizmos.DrawLine(gecmis.ucak.transform.position,duyulanKonum);}
        Gizmos.color=old;
    }
}
