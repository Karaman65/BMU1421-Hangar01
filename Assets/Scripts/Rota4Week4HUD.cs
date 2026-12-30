using UnityEngine;
using UnityEngine.UI;

// Additive UI: keeps the working cockpit/instruments intact.
public sealed class Rota4Week4HUD : MonoBehaviour
{
    public SortieHUD hud;
    public Rota4Career career;
    public Text photoPopup, careerText;
    public Image[] arrows;
    public GameObject briefing;
    public Button openBriefing, closeBriefing;
    private float photoTime;
    private float oldTimeScale=1;
    private void OnEnable()
    {
        if(hud==null || hud.mission==null || openBriefing==null || closeBriefing==null) return;
        hud.mission.Photographed+=Photo;
        if(career!=null) career.UcakAcildi+=Unlocked;
        openBriefing.onClick.AddListener(Open);closeBriefing.onClick.AddListener(Close);
    }
    private void OnDisable()
    {
        if(hud!=null && hud.mission!=null) hud.mission.Photographed-=Photo;
        if(career!=null) career.UcakAcildi-=Unlocked;
        if(openBriefing!=null) openBriefing.onClick.RemoveListener(Open);
        if(closeBriefing!=null) closeBriefing.onClick.RemoveListener(Close);
        if(briefing!=null && briefing.activeSelf) Time.timeScale=oldTimeScale;
    }
    private void Photo() { photoTime=1.6f; photoPopup.text="FOTOĞRAF ÇEKİLDİ +100"; }
    private void Unlocked() { photoTime=3;photoPopup.text="HAWKER HURRICANE AÇILDI"; }
    private void Open() { if(hud.mission.Finished) return;oldTimeScale=Time.timeScale;Time.timeScale=0;briefing.SetActive(true);briefing.transform.SetAsLastSibling();closeBriefing.Select(); }
    private void Close() { briefing.SetActive(false);Time.timeScale=oldTimeScale; }
    private void LateUpdate()
    {
        if(hud==null || hud.mission==null || career==null) return;
        photoTime=Mathf.Max(0,photoTime-Time.unscaledDeltaTime);
        photoPopup.gameObject.SetActive(photoTime>0 && !hud.mission.Failed);
        photoPopup.color=new Color(1,.89f,.6f,Mathf.Clamp01(photoTime*2));
        photoPopup.rectTransform.anchoredPosition=new Vector2(0,130+(1-Mathf.Clamp01(photoTime/1.6f))*55);
        photoPopup.transform.localScale=Vector3.one*(1+.12f*Mathf.Sin(Mathf.Clamp01(photoTime/1.6f)*Mathf.PI));
        careerText.text=career.HurricaneUnlocked ? "HAWKER HURRICANE AÇIK" : $"HURRICANE  {career.TotalPoints} / {career.hurricaneThreshold}";
        for(int i=0;i<arrows.Length;i++)
        {
            bool isBase=i==hud.mission.objectives.Length;
            bool show=!hud.mission.Finished && (isBase ? hud.mission.Returning : !hud.mission.objectives[i].photographed);
            Vector3 world=isBase ? hud.mission.runway.position+Vector3.up*6 : hud.mission.objectives[i].Aim;
            Vector3 p=hud.mission.view.WorldToViewportPoint(world);
            bool outside=p.z<=0 || p.x<.19f || p.x>.87f || p.y<.26f || p.y>.83f;
            arrows[i].gameObject.SetActive(show && outside);
            if(!show || !outside) continue;
            Vector2 direction=new Vector2(p.x-.5f,p.y-.5f);
            if(p.z<0) direction=-direction;
            if(direction.sqrMagnitude<.0001f) direction=Vector2.down;
            direction.Normalize();
            float t=Mathf.Min(620/Mathf.Max(.001f,Mathf.Abs(direction.x)),270/Mathf.Max(.001f,Mathf.Abs(direction.y)));
            arrows[i].rectTransform.anchoredPosition=direction*t;
            arrows[i].rectTransform.localEulerAngles=new Vector3(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg-45);
        }
        openBriefing.gameObject.SetActive(!hud.mission.Finished);
    }
}
