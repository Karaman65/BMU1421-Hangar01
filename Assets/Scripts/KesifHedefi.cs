using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public class KesifHedefi : MonoBehaviour
{
    // bool: ana gorev hedefi mi? Bu asamada uc hedef de ana hedeftir.
    public static event System.Action<int, bool> Fotograflandi;
    public static KesifHedefi SonKaynak { get; private set; }
    [SerializeField] private int puan = 100;
    [SerializeField] private bool anaHedef = true;
    private bool alindi;
    public bool Alindi => alindi;
    public bool AnaHedef => anaHedef;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StatikSifirla() { Fotograflandi = null; SonKaynak = null; }
    private void Awake()
    {
        var box = GetComponent<BoxCollider>();
        box.isTrigger = true; box.size = new Vector3(30, 180, 30); box.center = new Vector3(0, 90, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        var pilot = other.GetComponentInParent<UcusKontrol>();
        if (alindi || pilot == null || !pilot.isActiveAndEnabled || pilot.gameObject.scene != gameObject.scene) return;
        alindi = true;
        GetComponent<BoxCollider>().enabled = false;
        foreach (var visual in GetComponentsInChildren<Renderer>()) visual.enabled = false;
        SonKaynak = this;
        try { Fotograflandi?.Invoke(puan, anaHedef); }
        finally { SonKaynak = null; }
    }
}
