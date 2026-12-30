using UnityEngine;
using UnityEngine.UI;
// Additive third-level entry; existing menu design/listeners and saves remain intact.
public sealed class Rota7Menu:MonoBehaviour {
 public const string ScenePath="Assets/Generated/Rota7/Bolum3_Gece.unity";HangarAnaMenu menu;Button third;
 void Start(){menu=GetComponent<HangarAnaMenu>();third=Instantiate(menu.bolum2,menu.bolum2.transform.parent);third.name="Level3";third.onClick=new Button.ButtonClickedEvent();third.onClick.AddListener(()=>HangarAnaMenu.Yukle(ScenePath));third.interactable=true;third.GetComponentInChildren<Text>().text="03  BULUT KORİDORU\n<size=20>Gece • Işıldaklar • Köprü</size>";Layout(menu.bolum1,225);Layout(menu.bolum2,55);Layout(third,-115);}
 void Layout(Button b,float y){var r=b.GetComponent<RectTransform>();r.sizeDelta=new Vector2(540,135);r.anchoredPosition=new Vector2(0,y);}
 void LateUpdate(){if(menu!=null){menu.ilerleme.text=menu.bolumIlerleme.text=$"KARİYER PUANI: {Rota4Career.SavedPoints} • 3 BÖLÜM AÇIK";}}
}
