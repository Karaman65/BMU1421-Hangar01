using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Isolated test effect. Does not define/replace Patlama or modify mission scores.
[RequireComponent(typeof(Bomba))]
public sealed class Rota5BombaEtkisi : MonoBehaviour
{
    [Min(0)] public float yaricap=12;
    [Min(0)] public int hasar=100;
    [Min(.01f)] public float goruntuSuresi=.3f;
    public bool testHasari=true,gorsel=true;
    public Material efektMalzemesi;
    private Bomba bomb;
    private bool kullanildi;
    private void OnEnable(){bomb=GetComponent<Bomba>();if(bomb!=null)bomb.Carpisti+=Carpma;}
    private void OnDisable(){if(bomb!=null)bomb.Carpisti-=Carpma;}
    private void Carpma(RaycastHit hit)
    {
        if(kullanildi)return;kullanildi=true;
        if(testHasari)
        {
            var unique=new HashSet<Rota5BombaTestHedefi>();
            foreach(var c in Physics.OverlapSphere(hit.point,yaricap,~0,QueryTriggerInteraction.Ignore))
            {var target=c.GetComponentInParent<Rota5BombaTestHedefi>();if(target!=null&&unique.Add(target))target.Vur(hasar);}
        }
        if(gorsel&&efektMalzemesi!=null)
        {
            var fx=GameObject.CreatePrimitive(PrimitiveType.Sphere);fx.name="Rota5_BombaTestEtkisi";fx.layer=2;
            fx.GetComponent<Collider>().isTrigger=true;Destroy(fx.GetComponent<Collider>());
            fx.transform.position=hit.point;fx.transform.localScale=Vector3.one*yaricap*2;
            fx.GetComponent<Renderer>().sharedMaterial=efektMalzemesi;
            SceneManager.MoveGameObjectToScene(fx,gameObject.scene);Destroy(fx,goruntuSuresi);
        }
    }
}
