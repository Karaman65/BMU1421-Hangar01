using UnityEngine;

// Makineli mermisini sınırlar. Rota5KanatSilahlari her FixedUpdate'te en çok bir atış yapar;
// bu bileşen ondan önce çalışır (-50) ve sayı bitince silahı kapatır: sıfırda ateş yoktur.
[DefaultExecutionOrder(-50), DisallowMultipleComponent]
public sealed class Bolum4Cephane : MonoBehaviour
{
    public Rota5KanatSilahlari silah;
    public BombaYuku bomba;
    [Min(0)] public int mermiSiniri = 1200;
    [Min(1), Tooltip("Bölüm 4'te uçağın taşıdığı bomba sayısı.")] public int bombaSiniri = 10;
    int baslangic;

    void Awake() { if (bomba != null) bomba.KapasiteAyarla(bombaSiniri); }
    public int KalanMermi => silah == null ? 0 : Mathf.Max(0, mermiSiniri - (silah.AtisSayisi - baslangic));
    public int KalanBomba => bomba == null ? 0 : bomba.Kalan;
    public int Atilan => silah == null ? 0 : silah.AtisSayisi - baslangic;

    void Start() { if (silah != null) baslangic = silah.AtisSayisi; }

    void FixedUpdate() { Kontrol(); }
    void Update() { Kontrol(); }

    void Kontrol()
    {
        if (silah == null) return;
        if (KalanMermi <= 0 && silah.enabled) silah.enabled = false;
    }
}
