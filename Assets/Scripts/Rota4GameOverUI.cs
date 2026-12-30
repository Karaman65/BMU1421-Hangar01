using UnityEngine;
using UnityEngine.UI;

public sealed class Rota4GameOverUI : MonoBehaviour
{
    public SortieMission mission;
    public GameObject panel;
    public Text statistics;
    public Text headline;
    public Button restartButton;
    private void OnEnable()
    {
        if(mission != null) mission.GameOver += Show;
        if(restartButton != null) restartButton.onClick.AddListener(Restart);
        if(panel != null) panel.SetActive(mission != null && mission.Failed);
        if(mission != null && mission.Failed) Show();
    }
    private void OnDisable()
    {
        if(mission != null) mission.GameOver -= Show;
        if(restartButton != null) restartButton.onClick.RemoveListener(Restart);
    }
    public void Show()
    {
        if(mission == null || !mission.Failed) return;
        int seconds=Mathf.FloorToInt(mission.Elapsed);
        if(headline != null) headline.text=mission.TimedOut ? "SÜRE DOLDU" : "ÇAKILDIN!";
        statistics.text=$"Toplam Puan: {mission.Score}\n\nFotoğraflanan Hedefler: {mission.Completed} / {mission.objectives.Length}\n\nGörev Süresi: {seconds/60:00}:{seconds%60:00}\n\nBaşarısızlık Nedeni\n{mission.CrashReason}";
        panel.SetActive(true);panel.transform.SetAsLastSibling();
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        restartButton.Select();
    }
    private void Restart() { if(mission != null) mission.Restart(); }
}
