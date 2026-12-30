using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Render-only offset: follow-camera logic always sees its original stable pose.
[RequireComponent(typeof(Camera)),DisallowMultipleComponent]
public sealed class Rota5PatlamaSarsintisi : MonoBehaviour
{
    [Min(1)] public float menzil=180;
    [Range(.2f,.5f)] public float sure=.4f;
    [Range(0,.2f)] public float konumGenligi=.14f;
    [Range(0,2)] public float aciGenligi=1.1f;
    [Range(0,1)] public float asgariSiddet=.55f;
    public bool sarsintiAcik=true,olaylariDinle=true;
    public float SonSiddet {get;private set;}
    public int SarsintiSayisi {get;private set;}
    Camera kam;Vector3 originalPosition;Quaternion originalRotation;bool offset;
    float baslangic=-10,etki;
    void OnEnable()
    {
        kam=GetComponent<Camera>();Rota5PatlamaGorseli.Patladi+=Patlama;
        RenderPipelineManager.beginCameraRendering+=Basla;RenderPipelineManager.endCameraRendering+=Bitir;
    }
    void OnDisable()
    {
        Rota5PatlamaGorseli.Patladi-=Patlama;
        RenderPipelineManager.beginCameraRendering-=Basla;RenderPipelineManager.endCameraRendering-=Bitir;
        GeriAl();etki=0;
    }
    void Patlama(Scene scene,Vector3 point){if(olaylariDinle&&scene==gameObject.scene)Salla(point);}
    public void Salla(Vector3 point)
    {
        float factor=Mathf.Clamp01(1-Vector3.Distance(transform.position,point)/menzil);
        factor=Mathf.Lerp(asgariSiddet,1,Mathf.SmoothStep(0,1,factor));SonSiddet=factor;
        if(factor<=0)return;
        SarsintiSayisi++;
        etki=Mathf.Max(factor,Time.time-baslangic<sure?etki:0);baslangic=Time.time;
    }
    void Basla(ScriptableRenderContext context,Camera camera)
    {
        if(camera!=kam||offset||Time.timeScale<=0||!sarsintiAcik)return;
        float t=(Time.time-baslangic)/sure;if(t<0||t>=1)return;
        originalPosition=transform.position;originalRotation=transform.rotation;offset=true;
        float envelope=Mathf.Sin(t*Mathf.PI)*Mathf.Pow(1-t,.7f)*etki;
        float n=Time.time-baslangic;
        Vector3 wave=new Vector3(Mathf.Sin(n*57)*.72f+Mathf.Sin(n*83)*.28f,Mathf.Sin(n*47+.6f)*.75f+Mathf.Sin(n*79)*.25f,0);
        transform.position+=transform.TransformDirection(wave)*konumGenligi*envelope;
        transform.rotation*=Quaternion.Euler(wave.y*aciGenligi*envelope,wave.x*aciGenligi*envelope,0);
    }
    void Bitir(ScriptableRenderContext context,Camera camera){if(camera==kam)GeriAl();}
    void GeriAl(){if(!offset)return;transform.SetPositionAndRotation(originalPosition,originalRotation);offset=false;}
}
