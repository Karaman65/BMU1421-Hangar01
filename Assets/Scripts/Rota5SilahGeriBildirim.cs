using UnityEngine;
using UnityEngine.UI;
[DefaultExecutionOrder(650)]
public sealed class Rota5SilahGeriBildirim:MonoBehaviour {
 public Rota5KanatSilahlari silah;public Camera kamera;public RectTransform nisan;public Text isabet,can;
 public int OnaySayisi{get;private set;}float hitUntil,healthUntil;Rota5TopHasari hedef;Rota5MuhimmatDeposu depo;
 void OnEnable(){if(silah!=null){silah.IsabetOnaylandi+=Onay;silah.DepoIsabetOnaylandi+=DepoOnay;}}
 void OnDisable(){if(silah!=null){silah.IsabetOnaylandi-=Onay;silah.DepoIsabetOnaylandi-=DepoOnay;}}
 void Onay(Rota5TopHasari target,int damage,Vector3 point){if(damage<=0)return;OnaySayisi++;hedef=target;depo=null;hitUntil=Time.time+.2f;healthUntil=Time.time+2.5f;}
 void DepoOnay(Rota5MuhimmatDeposu target,int damage,Vector3 point){if(damage<=0)return;OnaySayisi++;depo=target;hedef=null;hitUntil=Time.time+.2f;healthUntil=Time.time+2.5f;}
 void LateUpdate(){if(silah==null||kamera==null||nisan==null)return;var parent=nisan.parent as RectTransform;var v=kamera.WorldToViewportPoint(silah.NisanNoktasi);bool visible=v.z>0&&v.x>0&&v.x<1&&v.y>0&&v.y<1&&!silah.gorev.Bitti;
 nisan.gameObject.SetActive(visible);nisan.anchoredPosition=new Vector2((v.x-.5f)*parent.rect.width,(v.y-.5f)*parent.rect.height);
 isabet.gameObject.SetActive(visible&&Time.time<hitUntil);isabet.rectTransform.anchoredPosition=nisan.anchoredPosition;
 can.gameObject.SetActive(visible&&(hedef!=null||depo!=null)&&Time.time<healthUntil);can.rectTransform.anchoredPosition=nisan.anchoredPosition+Vector2.down*70;
 if(hedef!=null)can.text=hedef.Imha?"UÇAKSAVAR DEVRE DIŞI":$"UÇAKSAVAR  {hedef.Can} / {hedef.enCokCan}";
 if(depo!=null)can.text=depo.YokEdildi?"DEPO İMHA EDİLDİ":$"DEPO  {depo.Can} / {depo.enCokCan}";
 }
}
