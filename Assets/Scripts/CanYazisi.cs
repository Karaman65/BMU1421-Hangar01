using UnityEngine;

public class CanYazisi : MonoBehaviour
{
    [SerializeField] private Saglik saglik;
    private void OnEnable()
    {
        if (saglik == null) return;
        saglik.CanDegisti += CanDegisti;
        saglik.Oldu += Oldu;
    }
    private void OnDisable()
    {
        if (saglik == null) return;
        saglik.CanDegisti -= CanDegisti;
        saglik.Oldu -= Oldu;
    }
    private void CanDegisti(int kalan, int enCok) => Debug.Log($"Can: {kalan}/{enCok}");
    private void Oldu() => Debug.Log("Ucak yok oldu.");
}
