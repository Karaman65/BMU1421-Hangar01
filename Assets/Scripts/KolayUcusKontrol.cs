using UnityEngine;
using UnityEngine.InputSystem;

public class KolayUcusKontrol : MonoBehaviour
{
    [SerializeField] private float minHiz = 4f;
    [SerializeField] private float maxHiz = 35f;
    [SerializeField] private float pitchHizi = 28f;
    [SerializeField] private float yawHizi = 32f;
    [SerializeField] private float bankHizi = 55f;
    [SerializeField] private float manuelRollHizi = 70f;
    [SerializeField] private float inputYumusatma = 5f;
    [SerializeField] private float gazDegisimHizi = 0.3f;
    [SerializeField, Range(0f, 1f)] private float gaz = 0.5f;
    private float rawGaz, rawPitch, rawTurn, rawRoll;
    private float pitch, turn, roll;
    public float Hiz { get; private set; }
    public float GazOrani => gaz;
    // Send Messages disabled bilesenlere de ulasabilir; pasif mod girdiyi tutmaz.
    public void OnGaz(InputValue v) { if (isActiveAndEnabled) rawGaz = v.Get<float>(); }
    public void OnYunuslama(InputValue v) { if (isActiveAndEnabled) rawPitch = v.Get<float>(); }
    public void OnDonus(InputValue v) { if (isActiveAndEnabled) rawTurn = v.Get<float>(); }
    public void OnYatis(InputValue v) { if (isActiveAndEnabled) rawRoll = v.Get<float>(); }
    private void OnDisable() { rawGaz = rawPitch = rawTurn = rawRoll = pitch = turn = roll = 0f; }
    private void Update()
    {
        float dt = Time.deltaTime;
        float k = 1f - Mathf.Exp(-inputYumusatma * dt);
        pitch = Mathf.Lerp(pitch, rawPitch, k);
        turn = Mathf.Lerp(turn, rawTurn, k);
        roll = Mathf.Lerp(roll, rawRoll, k);
        gaz = Mathf.Clamp01(gaz + rawGaz * gazDegisimHizi * dt);
        float elevation = Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        float limit = pitch >= 0f ? Mathf.InverseLerp(30f, 20f, elevation)
            : Mathf.InverseLerp(-25f, -15f, elevation);
        // Dunya yatay sag ekseni: manuel roll ters pozisyondayken de Up tirmanistir.
        Vector3 right = Vector3.Cross(Vector3.up, transform.forward).normalized;
        if (right.sqrMagnitude > 0.001f)
            transform.Rotate(right, -pitch * pitchHizi * limit * dt, Space.World);
        transform.Rotate(Vector3.up, turn * yawHizi * dt, Space.World);
        if (Mathf.Abs(rawRoll) > 0.01f || Mathf.Abs(roll) > 0.02f)
            transform.Rotate(Vector3.forward, -roll * manuelRollHizi * dt, Space.Self);
        else
        {
            Vector3 levelUp = Vector3.ProjectOnPlane(Vector3.up, transform.forward).normalized;
            if (levelUp.sqrMagnitude > 0.001f)
            {
                float bank = Vector3.SignedAngle(levelUp, transform.up, transform.forward);
                float error = Mathf.DeltaAngle(bank, -turn * 25f);
                float step = Mathf.Clamp(error * 2f, -bankHizi, bankHizi) * dt;
                transform.Rotate(Vector3.forward, step, Space.Self);
            }
        }
        Hiz = Mathf.Lerp(Mathf.Max(0f, minHiz), Mathf.Max(minHiz, maxHiz), gaz);
        transform.position += transform.forward * Hiz * dt;
    }
}
