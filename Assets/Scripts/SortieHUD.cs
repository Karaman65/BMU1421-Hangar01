using UnityEngine;
using UnityEngine.UI;

// Every instrument is a separate UI element. No full-screen concept image is used.
public sealed class SortieHUD : MonoBehaviour
{
    public SortieMission mission;
    public Text missionText, scoreText, timerText, speedText, altitudeText, throttleText, headingText, prompt, warning;
    public RectTransform speedNeedle, altitudeNeedle, throttleKnob, compassTape;
    public RectTransform[] markers;
    public Text[] markerLabels;
    public Image[] markerImages;
    public RectTransform baseMarker;
    public Text baseLabel;
    public GameObject completePanel;
    public Text completeText;
    public Image flash;
    public RectTransform radarGun, radarBase;
    private float flashTime;
    private void OnEnable() { if (mission != null) { mission.Photographed += OnPhoto; mission.Changed += RefreshDisplay; } }
    private void OnDisable() { if (mission != null) { mission.Photographed -= OnPhoto; mission.Changed -= RefreshDisplay; } }
    private void OnPhoto() { flashTime = .22f; }
    private void LateUpdate() { RefreshDisplay(); }

    public void RefreshDisplay()
    {
        if (mission == null || mission.aircraft == null || mission.view == null) return;
        var plane = mission.aircraft;
        float speed = plane.Hiz * 3.6f, altitude = Mathf.Max(0, plane.transform.position.y);
        speedText.text = $"{speed:000}\n<size=13>km/h</size>";
        altitudeText.text = $"{altitude:0000}\n<size=13>METRE</size>";
        throttleText.text = $"GAZ {plane.Gaz * 100:0}%";
        // Source needle points NE; rotate that orientation onto a 270 degree sweep.
        speedNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(speed / 180) * 270);
        altitudeNeedle.localEulerAngles = new Vector3(0, 0, 180 - Mathf.Clamp01(altitude / 1000) * 270);
        throttleKnob.anchoredPosition = new Vector2(0, Mathf.Lerp(-60, 60, plane.Gaz));
        float heading = plane.transform.eulerAngles.y;
        headingText.text = $"{heading:000}°";
        compassTape.anchoredPosition = new Vector2(-heading * 2f, 0);
        int seconds = Mathf.CeilToInt(mission.Remaining);
        timerText.color = mission.Remaining <= 10 ? new Color(.75f,.05f,.025f) : new Color(.18f,.18f,.12f);
        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";
        scoreText.text = mission.Score.ToString("0000");
        missionText.text = $"{mission.Completed} / {mission.objectives.Length}  KESIF\n" + (mission.Returning ? "USSE DONUS" : "ILK SORTIE");
        prompt.text = mission.Feedback;
        bool detected = !mission.Finished && mission.radar != null && mission.radar.Goruyor;
        warning.gameObject.SetActive(detected);
        if (detected) warning.color = new Color(1,.4f,.27f,.7f + .3f * Mathf.Sin(Time.unscaledTime * 5));
        for (int i = 0; i < markers.Length; i++)
        {
            var t = mission.objectives[i];
            markers[i].gameObject.SetActive(!t.photographed && !mission.Finished);
            if (t.photographed) continue;
            PositionMarker(markers[i], t.Aim);
            markerLabels[i].text = $"{t.title}\n{Vector3.Distance(plane.transform.position,t.Aim):0} m";
            markerImages[i].color = new Color(1,.88f,.6f,.85f);
        }
        baseMarker.gameObject.SetActive(mission.Returning && !mission.Finished);
        if (mission.Returning) { PositionMarker(baseMarker, mission.runway.position + Vector3.up * 6); baseLabel.text = "US / INIS\n" + Vector3.Distance(plane.transform.position, mission.runway.position).ToString("0") + " m"; }
        UpdateBlip(radarGun, mission.radar != null ? mission.radar.transform.position : plane.transform.position);
        UpdateBlip(radarBase, mission.runway.position);
        completePanel.SetActive(mission.Finished && !mission.Failed);
        if (mission.Finished && !mission.Failed) completeText.text = $"SORTIE TAMAM\n\nTOPLAM  {mission.Score} PUAN\n\nKEŞİF  {mission.Completed}/{mission.objectives.Length}   +{mission.PhotoScore}\nİNİŞ  +{mission.LandingScore}\nHASARSIZ  +{mission.NoDamageScore}\n\nSÜRE  {Mathf.FloorToInt(mission.Elapsed)/60:00}:{Mathf.FloorToInt(mission.Elapsed)%60:00}";
        flashTime = Mathf.Max(0, flashTime - Time.unscaledDeltaTime);
        flash.color = new Color(1, .96f, .82f, flashTime * 1.2f);
    }
    private void PositionMarker(RectTransform marker, Vector3 world)
    {
        Vector3 v = mission.view.WorldToViewportPoint(world);
        if (v.z < 0) { v.x = 1-v.x; v.y = .5f; }
        marker.anchoredPosition = new Vector2((Mathf.Clamp(v.x,.19f,.87f)-.5f)*1920,(Mathf.Clamp(v.y,.26f,.83f)-.5f)*1080);
        marker.localScale = Vector3.one * (v.z < 0 ? .65f : 1);
    }
    private void UpdateBlip(RectTransform blip, Vector3 world)
    {
        Vector3 forward = mission.aircraft.transform.forward; forward.y = 0;
        if (forward.sqrMagnitude < .001f) forward = Vector3.forward;
        var rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        Vector3 local = Quaternion.Inverse(rotation) * (world - mission.aircraft.transform.position);
        blip.anchoredPosition = Vector2.ClampMagnitude(new Vector2(local.x,local.z) / 600 * 66,66);
    }
}

