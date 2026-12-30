using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public class GorevYoneticisi : MonoBehaviour
{
    [SerializeField] private PuanCuzdani cuzdan;
    [SerializeField] private UsBolgesi usBolgesi;
    public int Kalan { get; private set; }
    public bool DonusFazi { get; private set; }
    public event System.Action<int> KalanDegisti;
    public event System.Action<int> GorevBitti;
    private bool bitti;
    private readonly HashSet<KesifHedefi> beklenen = new HashSet<KesifHedefi>();
    private void OnEnable() => KesifHedefi.Fotograflandi += Fotograf;
    private void OnDisable() => KesifHedefi.Fotograflandi -= Fotograf;
    private void Start()
    {
        foreach (var hedef in gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<KesifHedefi>(true)))
            if (hedef.AnaHedef && !hedef.Alindi) beklenen.Add(hedef);
        Kalan = beklenen.Count;
        DonusFazi = Kalan == 0;
        if (usBolgesi != null) usBolgesi.gameObject.SetActive(DonusFazi);
        KalanDegisti?.Invoke(Kalan);
    }
    private void Fotograf(int puan, bool anaHedef)
    {
        if (bitti || !anaHedef || !beklenen.Remove(KesifHedefi.SonKaynak)) return;
        Kalan = beklenen.Count;
        KalanDegisti?.Invoke(Kalan);
        if (Kalan == 0)
        {
            DonusFazi = true;
            if (usBolgesi != null) usBolgesi.gameObject.SetActive(true);
        }
    }
    public void UsseVarildi()
    {
        if (bitti || !DonusFazi || cuzdan == null) return;
        bitti = true;
        cuzdan.InisPuaniEkle();
        if (usBolgesi != null) usBolgesi.gameObject.SetActive(false);
        GorevBitti?.Invoke(cuzdan.Puan);
    }
}
