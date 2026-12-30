using System;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
public sealed class Rota4CrashDetector : MonoBehaviour
{
    public Rota4UcakKontrol flight;
    public Transform runway;
    public Renderer waterSurface;
    [Header("Kalkis sonrasi etkinlesme")]
    [SerializeField, Min(0)] private float armClearance = 1f;
    [SerializeField, Min(0)] private float armDelay = .2f;
    [Header("Temas esikleri")]
    [SerializeField, Min(0)] private float maxLandingSink = 4.5f;
    [SerializeField, Min(0)] private float maxLandingSpeed = 38f;
    [SerializeField, Range(0,90)] private float maxLandingPitch = 20f;
    [SerializeField, Range(0,90)] private float maxLandingBank = 18f;
    [SerializeField, Min(0)] private float obstacleImpactSpeed = 3f;
    [SerializeField, Range(0,90)] private float maxSurfaceSlope = 35f;
    [SerializeField] private bool armed;
    public bool Armed => armed;
    public bool HasCrashed { get; private set; }
    public string Reason { get; private set; }
    public event Action<string> Crashed;
    private Rigidbody body;
    private Vector3 beforeVelocity, beforeAngular;
    private float clearTime, lastGroundContact = float.NegativeInfinity;

    private void Awake() { body = GetComponent<Rigidbody>(); armed = false; }
    private void FixedUpdate()
    {
        if (HasCrashed || flight == null || !flight.enabled || body.isKinematic) return;
        // Sample before the physics solver removes the impact velocity.
        beforeVelocity = body.linearVelocity; beforeAngular = body.angularVelocity;
        if (!armed)
        {
            bool clear = !flight.Yerde && beforeVelocity.magnitude > 8f;
            if (flight.ZeminBul(transform.position + Vector3.up * .5f, armClearance + .5f, out _)) clear = false;
            clearTime = clear ? clearTime + Time.fixedDeltaTime : 0;
            if (clearTime >= armDelay) armed = true;
        }
        // The existing ocean is visual geometry, without a collider. Detect entering
        // its horizontal surface within its actual renderer footprint, not terrain height.
        if (armed && waterSurface != null)
        {
            Bounds b = waterSurface.bounds; Vector3 p = body.position;
            if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z
                && p.y <= waterSurface.transform.position.y + .15f)
                Crash("Suya çarpma");
        }
    }
    private void OnCollisionEnter(Collision collision) { Contact(collision); }
    private void OnCollisionStay(Collision collision) { Contact(collision); }
    private void Contact(Collision collision)
    {
        if (!armed || HasCrashed || flight == null || !flight.enabled) return;
        if (collision.collider.transform.IsChildOf(transform) || collision.gameObject.scene != gameObject.scene) return;
        bool terrainOrRunway = collision.collider is TerrainCollider
            || (runway != null && collision.collider.transform.IsChildOf(runway));
        float pitch = Mathf.Asin(Mathf.Clamp(transform.forward.y,-1,1)) * Mathf.Rad2Deg;
        Vector3 horizon = Vector3.ProjectOnPlane(Vector3.up,transform.forward);
        float bank = horizon.sqrMagnitude > .001f ? Vector3.SignedAngle(horizon,transform.up,transform.forward) : 90;
        bool newTouchdown = Time.fixedTime - lastGroundContact > Mathf.Max(.08f,Time.fixedDeltaTime*2);
        bool groundContact = false;
        for(int i=0;i<collision.contactCount;i++)
        {
            var contact = collision.GetContact(i);
            bool landingSurface = terrainOrRunway && contact.normal.y >= Mathf.Cos(maxSurfaceSlope*Mathf.Deg2Rad);
            Vector3 pointVelocity = beforeVelocity + Vector3.Cross(beforeAngular,contact.point-body.worldCenterOfMass);
            float closingSpeed = Mathf.Max(0,-Vector3.Dot(pointVelocity,contact.normal),
                Mathf.Abs(Vector3.Dot(collision.relativeVelocity,contact.normal)));
            float sink = Mathf.Max(0,-beforeVelocity.y,-collision.relativeVelocity.y);
            string reason = EvaluateImpact(landingSurface,newTouchdown,sink,
                Vector3.ProjectOnPlane(beforeVelocity,Vector3.up).magnitude,closingSpeed,pitch,bank);
            if(reason != null) { Crash(reason); return; }
            groundContact |= landingSurface;
        }
        if(groundContact) lastGroundContact = Time.fixedTime;
    }
    // A pure classification seam also allows Editor tests without inventing Collision data.
    public string EvaluateImpact(bool landingSurface,bool newTouchdown,float sink,float speed,float closing,float pitch,float bank)
    {
        if (!landingSurface) return closing >= obstacleImpactSpeed ? "Engele veya dik yamaca çarpma" : null;
        if (newTouchdown)
        {
            if(sink > maxLandingSink) return "Sert iniş: aşırı düşey hız";
            if(speed > maxLandingSpeed) return "Aşırı hızlı yer teması";
            if(Mathf.Abs(pitch)>maxLandingPitch) return "Yer temasında aşırı burun açısı";
            if(Mathf.Abs(bank)>maxLandingBank) return "Yer temasında aşırı kanat yatışı";
        }
        // A normal rollout is not reclassified as a new high-speed landing each tick.
        else if(closing > 1.5f && (Mathf.Abs(bank)>60 || Mathf.Abs(pitch)>60)) return "Yerde devrilme";
        return null;
    }
    private void Crash(string reason)
    {
        if(!armed || HasCrashed) return;
        HasCrashed = true; Reason = reason;
        flight.enabled = false;
        if(!body.isKinematic) { body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero; }
        body.isKinematic=true;
        Crashed?.Invoke(reason);
    }
}
