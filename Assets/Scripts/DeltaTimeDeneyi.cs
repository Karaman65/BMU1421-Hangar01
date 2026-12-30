using UnityEngine;

// UcusKontrol ile ayni anda calistirmayin. Deney sonunda bu bileseni kapatin.
public class DeltaTimeDeneyi : MonoBehaviour
{
    [SerializeField] private int hedefFPS = 30;
    [SerializeField] private bool deltaTimeKullan = false;
    [SerializeField] private float deltaTimesizAdim = 0.2f;
    [SerializeField] private float deltaTimeHizi = 12f;
    private int oncekiVSync, oncekiFPS;
    private bool ayarlandi;
    private void Awake() { if (enabled) Ayarla(); }
    private void OnEnable() { Ayarla(); }
    private void Ayarla()
    {
        // Disabled MonoBehaviour Awake alabilir; normal ucusun FPS'ini degistirme.
        if (!ayarlandi)
        {
            oncekiVSync = QualitySettings.vSyncCount;
            oncekiFPS = Application.targetFrameRate;
            ayarlandi = true;
        }
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = hedefFPS;
    }
    private void OnDisable()
    {
        if (!ayarlandi) return;
        QualitySettings.vSyncCount = oncekiVSync;
        Application.targetFrameRate = oncekiFPS;
        ayarlandi = false;
    }
    private void Update()
    {
        transform.position += transform.forward * (deltaTimeKullan
            ? deltaTimeHizi * Time.deltaTime : deltaTimesizAdim);
    }
}
