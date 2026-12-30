using UnityEngine;
using UnityEngine.UI;

// Additive footer only: original replay listeners and mission statistics stay intact.
public sealed class HangarGorevGezinme:MonoBehaviour
{
    public SortieMission rota4;
    public Rota5GorevYoneticisi rota5;
    public Button anaMenu,sonraki;
    void OnEnable(){anaMenu.onClick.AddListener(Menu);sonraki.onClick.AddListener(Sonraki);Yenile();}
    void OnDisable(){anaMenu.onClick.RemoveListener(Menu);sonraki.onClick.RemoveListener(Sonraki);}
    void LateUpdate()=>Yenile();
    void Yenile()
    {
        bool next=rota4!=null&&rota4.Finished&&!rota4.Failed;
        sonraki.gameObject.SetActive(next);var r=anaMenu.GetComponent<RectTransform>();r.anchoredPosition=new Vector2(next?-105:0,0);
    }
    void Menu(){if((rota4!=null&&rota4.Finished)||(rota5!=null&&rota5.Bitti))HangarAnaMenu.Yukle(HangarAnaMenu.MenuScene);}
    void Sonraki(){if(rota4!=null&&rota4.Finished&&!rota4.Failed)HangarAnaMenu.Yukle(HangarAnaMenu.Level2);}
}
