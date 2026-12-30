using System;
using UnityEngine;

// Rota5 implementation, not the unavailable instructor MuhimmatMevzii asset.
public sealed class Rota5MuhimmatDeposu : MonoBehaviour
{
    [Min(1)] public int enCokCan=100;
    public Rota5GorevYoneticisi gorev;
    [Tooltip("Strict assignment mode: only bombs damage this depot.")] public bool sadeceBomba=false;
    [Range(0,2)] public float mermiHasarCarpani=2f/3f;
    public Rota5IsabetEfektleri efekt;
    public int MermiVur(int miktar){if(sadeceBomba)return 0;int before=Can;Azalt(Mathf.RoundToInt(miktar*mermiHasarCarpani),true);return before-Can;}
    public void BombaVur(int miktar){if(miktar>0)Azalt(Mathf.Max(Can,miktar),false);}

    public int Can {get;private set;}
    public bool YokEdildi=>Can<=0;
    public event Action<Rota5MuhimmatDeposu> YokOldu;
    void Awake(){Can=enCokCan;}
    public void Vur(int miktar){Azalt(miktar,true);}
    void Azalt(int miktar,bool patlamaGoster)
    {
        if(YokEdildi||miktar<=0||(gorev!=null&&gorev.Bitti))return;
        Can=Mathf.Max(0,Can-miktar);if(Can>0)return;
        if(patlamaGoster&&efekt!=null)efekt.Imha(this);
        foreach(var r in GetComponentsInChildren<Renderer>())r.enabled=false;
        foreach(var c in GetComponentsInChildren<Collider>())c.enabled=false;
        YokOldu?.Invoke(this);
    }
}
