using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public class UsBolgesi : MonoBehaviour
{
    [SerializeField] private GorevYoneticisi gorev;
    private bool girildi;
    private void Awake()
    {
        var box = GetComponent<BoxCollider>();
        box.isTrigger = true; box.size = new Vector3(55, 220, 55); box.center = new Vector3(0, 110, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        var pilot = other.GetComponentInParent<UcusKontrol>();
        if (girildi || gorev == null || !gorev.DonusFazi || pilot == null || !pilot.isActiveAndEnabled
            || pilot.gameObject.scene != gameObject.scene) return;
        girildi = true;
        gorev.UsseVarildi();
    }
}
