using UnityEngine;

// Scale only the mesh child. Bomba's root, swept ray and integration are untouched.
[DisallowMultipleComponent]
public sealed class Rota5BombaGorseli : MonoBehaviour
{
    public Transform gorselKok;
    [Min(.1f)] public float gorselOlcegi=2f;
    void Awake()=>Yenile();
    void OnValidate()=>Yenile();
    public void Yenile(){if(gorselKok!=null&&gorselKok!=transform)gorselKok.localScale=Vector3.one*gorselOlcegi;}
}
