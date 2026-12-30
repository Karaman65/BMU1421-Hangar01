using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class CanHUD : MonoBehaviour
{
    [SerializeField] private Saglik saglik;
    [SerializeField] private int enCokCan = 100;
    [SerializeField] private Text canYazisi;
    [SerializeField] private CanvasGroup hasarKenarlari;
    private Saglik dinlenen;
    private float flash;
    private int oncekiCan;
    private bool basladi;
    private void OnEnable()
    {
        AboneligiKaldir();
        dinlenen = saglik;
        if (dinlenen == null) return;
        dinlenen.CanDegisti += CanDegisti;
        dinlenen.Oldu += Oldu;
        // Start ilk karede tum Awake cagrilarindan sonra gercek cani okur.
        Guncelle(basladi ? dinlenen.Can : enCokCan, enCokCan);
    }
    private void Start()
    {
        basladi = true;
        if (saglik != null) Guncelle(saglik.Can, enCokCan);
    }
    private void OnDisable()
    {
        AboneligiKaldir();
        flash = 0f;
        if (hasarKenarlari != null) hasarKenarlari.alpha = 0f;
    }
    private void AboneligiKaldir()
    {
        if (dinlenen == null) return;
        dinlenen.CanDegisti -= CanDegisti;
        dinlenen.Oldu -= Oldu;
        dinlenen = null;
    }
    private void CanDegisti(int kalan, int maksimum)
    {
        if (kalan < oncekiCan) flash = .2f;
        Guncelle(kalan, maksimum);
    }
    private void Guncelle(int kalan, int maksimum)
    {
        enCokCan = maksimum;
        oncekiCan = kalan;
        if (canYazisi != null)
            canYazisi.text = kalan > 0 ? $"CAN\n{kalan} / {maksimum}" : $"CAN\n0 / {maksimum}\nUCAK DEVRE DISI";
    }
    private void Oldu() { Guncelle(0, enCokCan); }
    private void Update()
    {
        flash = Mathf.Max(0f, flash - Time.unscaledDeltaTime);
        if (hasarKenarlari != null) hasarKenarlari.alpha = .24f * (flash / .2f);
    }
}
