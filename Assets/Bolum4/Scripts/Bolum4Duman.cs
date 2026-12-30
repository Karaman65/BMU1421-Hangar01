using UnityEngine;

// Motorun arkasından ince, yarı saydam siyah duman. Uçak vuruldukça koyulaşır ve kalınlaşır.
[DisallowMultipleComponent]
public sealed class Bolum4Duman : MonoBehaviour
{
    public Saglik saglik;
    public ParticleSystem duman;
    public int enCokCan = 100;
    [Range(0, 1)] public float hafifAlfa = .16f, agirAlfa = .75f;
    public float hafifOran = 14, agirOran = 60;

    void Update()
    {
        if (saglik == null || duman == null) return;
        float hasar = 1f - Mathf.Clamp01(saglik.Can / (float)Mathf.Max(1, enCokCan));
        var e = duman.emission; e.rateOverTime = Mathf.Lerp(hafifOran, agirOran, hasar);
        var m = duman.main;
        m.startColor = new Color(.05f, .05f, .05f, Mathf.Lerp(hafifAlfa, agirAlfa, hasar));
        m.startSize = new ParticleSystem.MinMaxCurve(Mathf.Lerp(.5f, 1.4f, hasar), Mathf.Lerp(.9f, 2.6f, hasar));
        if (!duman.isPlaying) duman.Play();
    }
}
