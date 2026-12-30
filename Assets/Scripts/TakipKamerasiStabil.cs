using UnityEngine;

[RequireComponent(typeof(Camera))]
public class TakipKamerasiStabil : MonoBehaviour
{
    [SerializeField] private Transform hedef;
    [SerializeField] private float mesafe = 12f;
    [SerializeField] private float yukseklik = 4f;
    [SerializeField] private float pozisyonYumusatma = 0.2f;
    [SerializeField] private float donusYumusatma = 5f;
    private Camera kam;
    private KolayUcusKontrol ucus;
    private Vector3 hiz;
    private void OnEnable()
    {
        kam = GetComponent<Camera>();
        ucus = hedef != null ? hedef.GetComponent<KolayUcusKontrol>() : null;
        hiz = Vector3.zero;
    }
    private void LateUpdate()
    {
        if (hedef == null) return;
        Vector3 forward = hedef.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();
        Vector3 istenen = hedef.position - forward * mesafe + Vector3.up * yukseklik;
        transform.position = Vector3.SmoothDamp(transform.position, istenen, ref hiz, pozisyonYumusatma);
        Vector3 yon = hedef.position + forward * 2f + Vector3.up - transform.position;
        if (yon.sqrMagnitude > 0.001f)
        {
            Quaternion rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(yon, Vector3.up), 1f - Mathf.Exp(-donusYumusatma * Time.deltaTime));
            // Ufku sabit tutarken yumusak yaw/pitch takibi; roll birikmez.
            transform.rotation = Quaternion.LookRotation(rotation * Vector3.forward, Vector3.up);
        }
        if (ucus != null)
            kam.fieldOfView = Mathf.Lerp(kam.fieldOfView, Mathf.Lerp(55f, 72f, ucus.GazOrani),
                1f - Mathf.Exp(-3f * Time.deltaTime));
    }
}
