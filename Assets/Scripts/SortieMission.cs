using System;

using UnityEngine;

using UnityEngine.SceneManagement;

// Independent Week 4 mission: earlier weeks' trigger/observer exercise is unchanged.
public sealed class SortieMission : MonoBehaviour
{
    [Serializable] public sealed class Objective
    {
        public string title;
        public Transform landmark;
        public Rota4KesifHedefi trigger;
        public Vector3 aimOffset = new Vector3(0, 12, 0);
        [NonSerialized] public bool photographed;
        public Vector3 Aim => landmark.position + aimOffset;
    }
    public Rota4UcakKontrol aircraft;
    public Rota4CrashDetector crashDetector;
    public Camera view;
    public Radar radar;
    public Transform runway;
    [Min(1)] public float sortieDuration = 150f;
    [Min(0)] public int landingBonus = 30;
    [Min(0)] public int noDamageBonus = 40;
    public Saglik health;
    public float Remaining => Mathf.Max(0, sortieDuration - Elapsed);
    public bool TimedOut { get; private set; }
    public int PhotoScore => Completed * 100;
    public int LandingScore { get; private set; }
    public int NoDamageScore { get; private set; }
    private bool damaged;
    public Objective[] objectives = Array.Empty<Objective>();

    public event Action Changed;
    public event Action Photographed;
    public event Action GameOver;
    public bool Failed { get; private set; }
    public string CrashReason { get; private set; }
    public int Score { get; private set; }
    public int Completed { get; private set; }
    public float Elapsed { get; private set; }
    public bool Finished { get; private set; }
    public bool Returning => Completed == objectives.Length && objectives.Length > 0;
    public string Feedback { get; private set; } = "W / SHIFT: GAZ  |  PISTTE HIZLAN, ASAGI OK: KALKIS";


    private float landingTime, feedbackUntil;

    private void Awake()
    {

        foreach (var target in objectives) target.photographed = false;
    }
    private void OnEnable()
    {
        if (health != null) health.CanDegisti += HealthChanged;
        if(crashDetector != null) { crashDetector.Crashed -= OnCrash; crashDetector.Crashed += OnCrash; }
        foreach(var target in objectives)
            if(target.trigger != null) { target.trigger.Fotograflandi -= OnRecon; target.trigger.Fotograflandi += OnRecon; }
    }
    private void OnDisable()
    {
        if (health != null) health.CanDegisti -= HealthChanged;
        if(crashDetector != null) crashDetector.Crashed -= OnCrash;
        foreach(var target in objectives)
            if(target.trigger != null) target.trigger.Fotograflandi -= OnRecon;
    }
    private void HealthChanged(int current, int maximum) { if(current < maximum) damaged=true; }
    private void OnRecon(Rota4KesifHedefi source)
    {
        foreach(var target in objectives)
            if(target.trigger == source) { RegisterPhoto(target); return; }
    }
    private void Update()
    {
        if (aircraft == null || view == null || Finished) return;
        AdvanceClock(Time.deltaTime);
        if(Finished) return;

        if (Returning)
        {
            Vector3 local = runway.InverseTransformPoint(aircraft.transform.position);
            bool landed = Mathf.Abs(local.x) < 10 && Mathf.Abs(local.z) < 150
                && aircraft.Yerde && aircraft.Hiz < 8f;
            landingTime = landed ? landingTime + Time.deltaTime : 0;
            if (landingTime > 1.5f) CompleteSortie();
        }
        if (Time.time > feedbackUntil)
            Feedback = Returning ? "USSE DON / PISTE IN / SPACE ILE 8 m/s ALTINA YAVASLA"
                : "KEŞİF HEDEFİNİN ÜZERİNDEN UÇ / OTOMATİK FOTOĞRAF";
    }
    // Shared by Update and deterministic timer tests; no simulated gameplay measurements.
    public void AdvanceClock(float delta)
    {
        if(Finished) return;
        Elapsed = Mathf.Min(sortieDuration, Elapsed + Mathf.Max(0, delta));
        if(Remaining <= 0) { TimedOut=true; OnCrash("Görev süresi doldu"); }
    }
    public bool RegisterPhoto(Objective target)
    {
        if (Finished || target == null || target.photographed || Array.IndexOf(objectives, target) < 0) return false;
        target.photographed = true; Completed++; Score += 100;
        Feedback = "FOTOĞRAF ÇEKİLDİ +100"; feedbackUntil = Time.time + 2;
        Photographed?.Invoke(); Changed?.Invoke(); return true;
    }
    private void CompleteSortie()
    {
        if (Finished || !Returning) return;
        Finished = true; LandingScore=landingBonus; NoDamageScore=damaged ? 0 : noDamageBonus;
        Score += LandingScore + NoDamageScore;
        if(crashDetector != null) crashDetector.enabled = false;
        aircraft.enabled = false;
        var body = aircraft.GetComponent<Rigidbody>();
        if (body != null) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; body.isKinematic = true; }
        Changed?.Invoke();
    }
    private void OnCrash(string reason)
    {
        if(Finished) return;
        Failed = true; Finished = true; CrashReason = reason;
        landingTime = 0;
        if(crashDetector != null) crashDetector.enabled=false;
        if(aircraft != null) {
            aircraft.enabled=false;
            var body=aircraft.GetComponent<Rigidbody>();
            if(body != null) { if(!body.isKinematic) {body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;} body.isKinematic=true; }
        }
        Feedback = "GÖREV BAŞARISIZ";
        Changed?.Invoke(); GameOver?.Invoke();
    }
    public void Restart()
    {
        if (!Finished) return;
        Time.timeScale=1;
        var scene = gameObject.scene;
        if (Application.CanStreamedLevelBeLoaded(scene.path)) SceneManager.LoadScene(scene.path);
        else Debug.LogError("Rota4 etkin Build Profile sahne listesinde bulunamadi.");
    }
}


