using UnityEngine;

[RequireComponent(typeof(Saglik))]
public sealed class Rota5BombaTestHedefi : MonoBehaviour
{
    public int IsabetSayisi { get; private set; }
    private Saglik saglik;
    private void Awake(){saglik=GetComponent<Saglik>();}
    public void Vur(int damage)
    {
        IsabetSayisi++;saglik.Vur(Mathf.Max(0,damage));
        var renderer=GetComponent<Renderer>();
        if(renderer!=null){var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);block.SetColor("_BaseColor",Color.green);renderer.SetPropertyBlock(block);}
    }
}
