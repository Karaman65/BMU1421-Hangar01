using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(200)]
public sealed class Rota5GorevHUD : MonoBehaviour
{
    public Rota5GorevYoneticisi gorev;
    public SortieHUD kokpit; // Existing art/instrument bindings only; its Week4 updater is disabled in Rota5.
    public Camera kamera;
    public RectTransform[] isaretler;
    public Text[] etiketler;
    public GameObject sonucPaneli;
    public Text baslik,altBaslik,istatistik;
    public Button yeniden;
    void OnEnable(){if(yeniden!=null)yeniden.onClick.AddListener(Restart);if(gorev!=null)gorev.GorevBitti+=Sonuc;}
    void OnDisable(){if(yeniden!=null)yeniden.onClick.RemoveListener(Restart);if(gorev!=null)gorev.GorevBitti-=Sonuc;}
    void Restart(){gorev.YenidenBaslat();}
    void Sonuc()
    {
        baslik.text=gorev.Kazandi?"GÖREV TAMAM":gorev.Neden=="SÜRE DOLDU"?"SÜRE DOLDU":"GÖREV BAŞARISIZ";
        altBaslik.text="SINIR HATTI / ROTA 05";
        int t=Mathf.FloorToInt(gorev.GecenSure);
        istatistik.text=$"Toplam puan: {gorev.Puan}\nİmha edilen depolar: {gorev.YokEdilen}/{gorev.depolar.Length}\n\nAtılan bomba: {gorev.AtilanBomba}\nKullanılan ikmal: {gorev.KullanilanIkmal}/{gorev.enCokIkmal}\nUçak canı: {gorev.ucak.saglik.Can}\n\nGörev süresi: {t/60:00}:{t%60:00}\n\n{gorev.Neden}";
        sonucPaneli.SetActive(true);sonucPaneli.transform.SetAsLastSibling();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;yeniden.Select();
    }
    void LateUpdate(){Yenile();}
    public void Yenile()
    {
        if(gorev==null||kokpit==null)return;
        var plane=gorev.ucus;float speed=plane.Hiz*3.6f,altitude=Mathf.Max(0,plane.transform.position.y);
        kokpit.speedText.text=$"{speed:000}\n<size=13>km/h</size>";kokpit.altitudeText.text=$"{altitude:0000}\n<size=13>METRE</size>";
        kokpit.throttleText.text=$"GAZ {plane.Gaz*100:0}%";
        kokpit.speedNeedle.localEulerAngles=new Vector3(0,0,180-Mathf.Clamp01(speed/180)*270);
        kokpit.altitudeNeedle.localEulerAngles=new Vector3(0,0,180-Mathf.Clamp01(altitude/1000)*270);
        kokpit.throttleKnob.anchoredPosition=new Vector2(0,Mathf.Lerp(-60,60,plane.Gaz));
        float heading=plane.transform.eulerAngles.y;kokpit.headingText.text=$"{heading:000}°";kokpit.compassTape.anchoredPosition=new Vector2(-heading*2,0);
        int seconds=Mathf.CeilToInt(gorev.KalanSure);kokpit.timerText.text=$"{seconds/60:00}:{seconds%60:00}";
        kokpit.timerText.color=seconds<=10?new Color(.75f,.05f,.025f):new Color(.18f,.18f,.12f);
        kokpit.missionText.fontSize=18;
        kokpit.missionText.text=$"DEPOLAR {gorev.YokEdilen}/{gorev.depolar.Length}\nBOMBA {gorev.yuk.Kalan}/2 · PUAN {gorev.Puan}";
        kokpit.scoreText.text=gorev.ucak.saglik.Can.ToString();kokpit.prompt.text=gorev.IkmalDurumu;
        bool detected=false;foreach(var gun in gorev.toplar)if(gun.radar!=null&&gun.radar.Goruyor)detected=true;
        kokpit.warning.gameObject.SetActive(!gorev.Bitti&&detected);
        if(detected)kokpit.warning.color=new Color(1,.4f,.27f,.7f+.3f*Mathf.Sin(Time.unscaledTime*5));
        for(int i=0;i<isaretler.Length;i++)
        {
            var depot=gorev.depolar[i];isaretler[i].gameObject.SetActive(!gorev.Bitti&&!depot.YokEdildi);
            if(!gorev.Bitti&&!depot.YokEdildi){Marker(isaretler[i],depot.transform.position+Vector3.up*10);etiketler[i].text=$"DEPO {i+1}\n{Vector3.Distance(plane.transform.position,depot.transform.position):0} m";}
        }
        kokpit.baseMarker.gameObject.SetActive(!gorev.Bitti&&gorev.yuk.Kalan==0&&gorev.KullanilanIkmal<gorev.enCokIkmal);
        if(kokpit.baseMarker.gameObject.activeSelf){Marker(kokpit.baseMarker,gorev.pist.position+Vector3.up*5);kokpit.baseLabel.text="ÜS / İKMAL";}
        Blip(kokpit.radarGun,gorev.toplar[0].transform.position);Blip(kokpit.radarBase,gorev.pist.position);
    }
    void Marker(RectTransform marker,Vector3 point)
    {
        Vector3 v=kamera.WorldToViewportPoint(point);if(v.z<0){v.x=1-v.x;v.y=.5f;}
        var rect=((RectTransform)transform).rect;
        marker.anchoredPosition=new Vector2((Mathf.Clamp(v.x,.19f,.87f)-.5f)*rect.width,(Mathf.Clamp(v.y,.26f,.83f)-.5f)*rect.height);
        marker.localScale=Vector3.one*(v.z<0?.65f:1);
    }
    void Blip(RectTransform blip,Vector3 point)
    {
        Vector3 forward=Vector3.ProjectOnPlane(gorev.ucak.fizikKoku.forward,Vector3.up);if(forward.sqrMagnitude<.001f)forward=Vector3.forward;
        Vector3 local=Quaternion.Inverse(Quaternion.LookRotation(forward))*(point-gorev.ucak.fizikKoku.position);
        blip.anchoredPosition=Vector2.ClampMagnitude(new Vector2(local.x,local.z)/600*66,66);
    }
}
