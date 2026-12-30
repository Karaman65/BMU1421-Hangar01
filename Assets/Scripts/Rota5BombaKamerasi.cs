using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// One presentation-only inset. Latest release takes priority, without pausing gameplay.
[DefaultExecutionOrder(500),DisallowMultipleComponent]
public sealed class Rota5BombaKamerasi:MonoBehaviour
{
    public Camera kamera;
    public Rota5UcakReferansi ucak;
    public RectTransform pencere;
    public RawImage goruntu;
    public CanvasGroup grup;
    public Text baslik;
    public RectTransform isaret;
    public bool acik=true;
    public string acmaKapamaBinding="<Keyboard>/v";
    [Range(.18f,.3f)] public float ekranGenisligi=.25f;
    [Min(260)] public float maksimumPanelGenisligi=480;
    [Range(256,1024)] public int cozum=640;
    [Min(.5f)] public float patlamaIzlemeSuresi=2.5f;
    [Min(.03f)] public float kameraSmoothTime=.15f;
    public Bomba Izlenen=>bomba;
    public bool PatlamaIzleniyor=>patlama;
    public int IzlemeSayisi {get;private set;}
    public int IsabetSayisi {get;private set;}
    public int AcmaKapamaSayisi {get;private set;}
    public RenderTexture HedefDoku=>texture;
    Bomba bomba,sonBirakilan;InputAction toggle;RenderTexture texture;
    Text durum;
    Vector3 yon=Vector3.forward,odak,normal=Vector3.up,velocity,tahmin;
    float impactTime,nextPrediction,alphaVelocity;bool patlama,gorunur;
    void OnEnable()
    {
        Rota5PatlamaGorseli.Birakildi-=Birakildi;Rota5PatlamaGorseli.Birakildi+=Birakildi;
        if(toggle==null)toggle=new InputAction("BombCamera",InputActionType.Button,acmaKapamaBinding);
        toggle.performed-=Degistir;toggle.performed+=Degistir;toggle.Enable();
        if(kamera!=null)kamera.enabled=false;
        if(grup!=null)grup.alpha=0;
        if(pencere!=null)pencere.gameObject.SetActive(false);
    }
    void OnDisable()
    {
        Rota5PatlamaGorseli.Birakildi-=Birakildi;
        if(toggle!=null){toggle.performed-=Degistir;toggle.Disable();}
        Kapat();
    }
    void OnDestroy(){toggle?.Dispose();if(durum!=null)Destroy(durum.gameObject);}
    void Degistir(InputAction.CallbackContext context){AcmaKapamaSayisi++;AcikAta(!acik);}
    public void AcikAta(bool value)
    {
        acik=value;
        if(!value)Kapat();
        else if(!gorunur && sonBirakilan!=null)Birakildi(sonBirakilan);
        DurumYenile();
    }
    void Start(){DurumYenile();}
    void DurumYenile()
    {
        if(durum==null && pencere!=null && baslik!=null)
        {
            var go=new GameObject("BombCameraStatus",typeof(RectTransform),typeof(Text));
            go.transform.SetParent(pencere.parent,false);durum=go.GetComponent<Text>();
            var r=durum.rectTransform;r.anchorMin=r.anchorMax=pencere.anchorMax;
            r.pivot=new Vector2(1,.5f);r.anchoredPosition=pencere.anchoredPosition+new Vector2(0,-185);
            r.sizeDelta=new Vector2(350,24);durum.font=baslik.font;durum.fontSize=15;
            durum.alignment=TextAnchor.MiddleRight;durum.raycastTarget=false;
            durum.color=new Color(.9f,.83f,.65f);
        }
        if(durum!=null)durum.text=acik?"BOMBA KAMERASI AÇIK  [V]":"BOMBA KAMERASI KAPALI  [V]";
    }
    void Ayir(){if(bomba!=null)bomba.Carpisti-=Carpma;bomba=null;}
    void Birakildi(Bomba yeni)
    {
        if(yeni==null||yeni.gameObject.scene!=gameObject.scene)return;
        sonBirakilan=yeni;
        if(!acik)return;
        if(kamera==null||grup==null||pencere==null||goruntu==null)
        {Debug.LogError("Bomba kamerasi: eksik kamera/UI referansi.",this);return;}
        bool ilk=!gorunur;Ayir();bomba=yeni;bomba.Carpisti+=Carpma;
        patlama=false;gorunur=true;IzlemeSayisi++;velocity=Vector3.zero;
        yon=Vector3.ProjectOnPlane(yeni.Hiz,Vector3.up).normalized;
        if(yon.sqrMagnitude<.01f)yon=ucak!=null?Vector3.ProjectOnPlane(ucak.fizikKoku.forward,Vector3.up).normalized:Vector3.forward;
        if(yon.sqrMagnitude<.01f)yon=Vector3.forward;
        if(texture==null)
        {
            int width=Mathf.Clamp(cozum,256,1024);
            texture=new RenderTexture(width,Mathf.RoundToInt(width*9f/16),16,RenderTextureFormat.ARGB32){name="Rota5_BombCam_RT",antiAliasing=1,filterMode=FilterMode.Bilinear};texture.Create();
        }
        goruntu.texture=texture;kamera.targetTexture=texture;kamera.enabled=true;
        pencere.gameObject.SetActive(true);nextPrediction=0;Tahmin();DurumYenile();
        Konum(out var position,out var focus);odak=focus;
        if(ilk){kamera.transform.position=position;kamera.transform.rotation=Quaternion.LookRotation(focus-position,Vector3.up);}
        if(baslik!=null)baslik.text="BOMBA KAMERASI  /  CANLI     [V]";
    }
    void Carpma(RaycastHit hit)
    {
        if(patlama)return;Ayir();patlama=true;impactTime=Time.time;IsabetSayisi++;
        tahmin=hit.point;normal=hit.normal;odak=hit.point+Vector3.up*4.5f;
        if(baslik!=null)baslik.text="ISABET  /  PATLAMA               [V]";
        var shake=kamera.GetComponent<Rota5PatlamaSarsintisi>();if(shake!=null)shake.Salla(kamera.transform.position);
    }
    void Tahmin()
    {
        if(bomba==null)return;nextPrediction=Time.time+.2f;
        bool hit=Bomba.TahminEt(bomba.transform.position,bomba.Hiz,ucak!=null?ucak.fizikKoku:null,bomba.carpismaMaskesi,Time.fixedDeltaTime,1250,out var point,out _);
        tahmin=hit?point.point:bomba.transform.position+yon*18-Vector3.up*14;
    }
    void Konum(out Vector3 position,out Vector3 focus)
    {
        Vector3 side=Vector3.Cross(Vector3.up,yon);
        if(patlama)
        {
            focus=tahmin+Vector3.up*4.5f;
            position=tahmin-yon*28+side*16+Vector3.up*18+normal;
        }
        else
        {
            Vector3 p=bomba.transform.position;focus=Vector3.Lerp(p,tahmin,.48f);
            float span=Vector3.Distance(p,tahmin);
            float distance=Mathf.Clamp(span*.5f/Mathf.Tan(kamera.fieldOfView*.5f*Mathf.Deg2Rad)*1.3f,28,280);
            position=focus+(-yon*.78f+side*.4f+Vector3.up*.52f).normalized*distance;
        }
    }
    void LateUpdate()
    {
        if(!gorunur)return;
        bool hold=patlama&&Time.time-impactTime<patlamaIzlemeSuresi;
        bool show=acik&&(bomba!=null||hold);
        grup.alpha=Mathf.SmoothDamp(grup.alpha,show?1:0,ref alphaVelocity,show?.12f:.18f);
        YerlesimYenile();
        if(bomba!=null||patlama)
        {
            if(bomba!=null&&Time.time>=nextPrediction)Tahmin();
            Konum(out var position,out var focus);
            kamera.transform.position=Vector3.SmoothDamp(kamera.transform.position,position,ref velocity,kameraSmoothTime);
            odak=Vector3.Lerp(odak,focus,1-Mathf.Exp(-Time.deltaTime*12));
            Vector3 direction=odak-kamera.transform.position;
            if(direction.sqrMagnitude>.01f)kamera.transform.rotation=Quaternion.Slerp(kamera.transform.rotation,Quaternion.LookRotation(direction,Vector3.up),1-Mathf.Exp(-Time.deltaTime*15));
        }
        if(isaret!=null)
        {
            isaret.gameObject.SetActive(bomba!=null);
            if(bomba!=null)
            {
                Vector3 v=kamera.WorldToViewportPoint(bomba.transform.position);var rect=goruntu.rectTransform.rect;
                isaret.anchoredPosition=new Vector2((Mathf.Clamp01(v.x)-.5f)*rect.width,(Mathf.Clamp01(v.y)-.5f)*rect.height);
            }
        }
        if(!show&&grup.alpha<.005f)Kapat();
    }
    public void YerlesimYenile()
    {
        var canvas=pencere!=null?pencere.parent as RectTransform:null;
        if(canvas==null)return;
        float width=Mathf.Clamp(canvas.rect.width*ekranGenisligi,260,maksimumPanelGenisligi);
        pencere.sizeDelta=new Vector2(width,width*9f/16+30);
    }
    void Kapat()
    {
        Ayir();patlama=false;gorunur=false;alphaVelocity=0;velocity=Vector3.zero;
        if(kamera!=null){kamera.enabled=false;kamera.targetTexture=null;}
        if(grup!=null)grup.alpha=0;if(pencere!=null)pencere.gameObject.SetActive(false);
        if(goruntu!=null)goruntu.texture=null;
        if(texture!=null){texture.Release();Destroy(texture);texture=null;}
    }
}
