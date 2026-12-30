using UnityEngine;

[DisallowMultipleComponent]
public class PuanCuzdani : MonoBehaviour
{
    [SerializeField] private int inisPuani = 30;
    [SerializeField] private int hasarsizPuani = 40;
    [SerializeField, Range(100, 2000)] private int hurricaneEsigi = 400;
    [SerializeField] private Saglik saglik;
    public int Puan { get; private set; }
    public event System.Action<int> PuanDegisti;
    public event System.Action UcakAcildi;
    private bool ucakAcildi, inisOdendi, hasarAlindi;
    private void OnEnable()
    {
        KesifHedefi.Fotograflandi += Fotograf;
        if (saglik != null) saglik.CanDegisti += CanDegisti;
    }
    private void OnDisable()
    {
        KesifHedefi.Fotograflandi -= Fotograf;
        if (saglik != null) saglik.CanDegisti -= CanDegisti;
    }
    private void CanDegisti(int kalan, int enCok) { if (kalan < enCok) hasarAlindi = true; }
    private void Fotograf(int miktar, bool anaHedef)
    {
        var kaynak = KesifHedefi.SonKaynak;
        if (kaynak != null && kaynak.gameObject.scene == gameObject.scene) Ekle(miktar);
    }
    public void InisPuaniEkle()
    {
        if (inisOdendi) return;
        inisOdendi = true;
        Ekle(inisPuani + (!hasarAlindi && saglik != null && saglik.Can > 0 ? hasarsizPuani : 0));
    }
    private void Ekle(int miktar)
    {
        Puan += Mathf.Max(0, miktar);
        PuanDegisti?.Invoke(Puan);
        if (!ucakAcildi && Puan >= hurricaneEsigi)
        {
            ucakAcildi = true;
            UcakAcildi?.Invoke();
            Debug.Log("Hawker Hurricane acildi.");
        }
    }
}
