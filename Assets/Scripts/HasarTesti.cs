using UnityEngine;
using UnityEngine.InputSystem;

// Yalnizca laboratuvar test bileseni; Ucus action map'inin parcasi degildir.
[RequireComponent(typeof(Saglik))]
public class HasarTesti : MonoBehaviour
{
    [SerializeField] private Saglik saglik;
    private InputAction hasarAction;
    private void Awake()
    {
        if (saglik == null) saglik = GetComponent<Saglik>();
        Hazirla();
    }
    private void OnEnable()
    {
        Hazirla();
        hasarAction.performed -= HasarVer;
        hasarAction.performed += HasarVer;
        hasarAction.Enable();
    }
    private void OnDisable()
    {
        if (hasarAction == null) return;
        hasarAction.performed -= HasarVer;
        hasarAction.Disable();
    }
    private void OnDestroy() => hasarAction?.Dispose();
    private void Hazirla()
    {
        if (saglik == null) saglik = GetComponent<Saglik>();
        if (hasarAction == null)
            hasarAction = new InputAction("HasarTest", InputActionType.Button, "<Keyboard>/h");
    }
    private void HasarVer(InputAction.CallbackContext context)
    {
        if (saglik == null) saglik = GetComponent<Saglik>();
        if (saglik == null)
        {
            Debug.LogError("HasarTesti: Saglik bulunamadi.");
            return;
        }
        Debug.Log("Hasar testi: 10");
        saglik.Vur(10);
    }
}
