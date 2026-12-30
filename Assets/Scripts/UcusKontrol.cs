using UnityEngine;
using UnityEngine.InputSystem;

public class UcusKontrol : MonoBehaviour
{
    [SerializeField] private float enAzHiz = 8f;
    [SerializeField] private float enCokHiz = 42f;
    [SerializeField] private float yunuslamaHizi = 55f;
    [SerializeField] private float yatisHizi = 90f;
    [SerializeField] private float sapmaHizi = 30f;
    [SerializeField] private float yumusatma = 6f;
    private float yunuslama, yatis, sapma, gaz = 0.5f;
    private float hYunuslama, hYatis, hSapma;
    public float Hiz { get; private set; }
    public float GazOrani => gaz;
    public void OnYunuslama(InputValue v) => yunuslama = v.Get<float>();
    public void OnYatis(InputValue v) => yatis = v.Get<float>();
    public void OnSapma(InputValue v) => sapma = v.Get<float>();
    public void OnGaz(InputValue v) => gaz = Mathf.Clamp01(gaz + v.Get<float>() * 0.02f);
    private void Update()
    {
        float dt = Time.deltaTime;
        float k = 1f - Mathf.Exp(-yumusatma * dt);
        hYunuslama = Mathf.Lerp(hYunuslama, yunuslama, k);
        hYatis = Mathf.Lerp(hYatis, yatis, k);
        hSapma = Mathf.Lerp(hSapma, sapma, k);
        transform.Rotate(Vector3.right, hYunuslama * yunuslamaHizi * dt, Space.Self);
        transform.Rotate(Vector3.forward, -hYatis * yatisHizi * dt, Space.Self);
        transform.Rotate(Vector3.up, hSapma * sapmaHizi * dt, Space.World);
        Hiz = Mathf.Lerp(enAzHiz, enCokHiz, gaz);
        transform.position += transform.forward * Hiz * dt;
    }
}
