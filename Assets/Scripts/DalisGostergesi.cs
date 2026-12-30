using UnityEngine;
using UnityEngine.UI;

public sealed class DalisGostergesi : MonoBehaviour
{
    public Rota5UcakReferansi ucak;
    public BombaYuku yuk;
    public SortieMission gorev;
    public Rota5GorevYoneticisi rota5Gorev;
    public Camera gorus;
    public Text metin,impactText;
    public Image panel,impact;
    [Min(.05f)] public float tahminAraligi=.2f;
    public float DalisAcisi { get; private set; }
    public float AGL { get; private set; }
    public bool PencereUygun { get; private set; }
    public bool NoktaVar { get; private set; }
    public Vector3 TahminiNokta { get; private set; }
    private float nextPrediction,impactTime;
    private void LateUpdate(){Yenile();}
    public void Yenile(bool zorla=false)
    {
        if(ucak==null||ucak.fizikKoku==null||yuk==null||metin==null)return;
        bool active=(gorev==null||!gorev.Finished)&&(rota5Gorev==null||!rota5Gorev.Bitti);panel.gameObject.SetActive(active);
        if(!active){impact.gameObject.SetActive(false);return;}
        DalisAcisi=Mathf.Asin(Mathf.Clamp(-ucak.fizikKoku.forward.y,-1,1))*Mathf.Rad2Deg;
        bool ground=ucak.Agl(out float h);AGL=h;
        PencereUygun=ground&&DalisAcisi>=44.99f&&DalisAcisi<=70.01f&&h>=119.99f&&h<=260.01f;
        bool ready=PencereUygun&&yuk.Kalan>0;
        panel.color=ready?new Color(.65f,1,.65f,.95f):new Color(.86f,.79f,.65f,.95f);
        metin.text=$"DALIŞ {DalisAcisi:0.0}° · AGL {(ground?h.ToString("0"):"--")} m\nBOMBA {yuk.Kalan}/{yuk.KapasiteDegeri} · 250 lb · {yuk.birakmaTusu}\n"+(yuk.Kalan==0?"YÜK TÜKENDİ":ready?"BIRAKMA PENCERESİ UYGUN":"45–70° / 120–260 m AGL");
        if(zorla||Time.unscaledTime>=nextPrediction)
        {
            nextPrediction=Time.unscaledTime+tahminAraligi;NoktaVar=false;
            if(yuk.prefab!=null&&yuk.birakmaNoktasi!=null)
            {
                var p=yuk.birakmaNoktasi.position;
                NoktaVar=Bomba.TahminEt(p,ucak.BirakmaHizi(p),ucak.fizikKoku,yuk.prefab.carpismaMaskesi,Time.fixedDeltaTime,Mathf.CeilToInt(yuk.prefab.maksOmur/Time.fixedDeltaTime),out var hit,out impactTime);
                if(NoktaVar)TahminiNokta=hit.point;
            }
        }
        bool visible=NoktaVar&&yuk.Kalan>0&&gorus!=null;
        Vector3 view=visible?gorus.WorldToViewportPoint(TahminiNokta):Vector3.zero;
        visible&=view.z>0&&view.x>=0&&view.x<=1&&view.y>=0&&view.y<=1;
        impact.gameObject.SetActive(visible);
        if(visible)
        {
            var size=((RectTransform)transform).rect.size;
            impact.rectTransform.anchoredPosition=new Vector2((view.x-.5f)*size.x,(view.y-.5f)*size.y);
            impact.color=ready?Color.green:new Color(1,.75f,.2f);
            impactText.text=$"TAHMİN {impactTime:0.0} s";
        }
    }
}
