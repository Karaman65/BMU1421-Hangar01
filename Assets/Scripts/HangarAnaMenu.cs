using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class HangarAnaMenu:MonoBehaviour
{
    public const string MenuScene="Assets/Generated/MainMenu/MainMenu.unity";
    public const string Level1="Assets/Generated/Rota4/Rota4.unity",Level2="Assets/Generated/Rota5/Rota5.unity";
    public GameObject anaPanel,bolumPanel,kontrolPanel,sifirlaOnay;
    public Button basla,bolumSec,kontroller,cikis,bolum1,bolum2,geriBolum,geriKontrol,sifirla,onay,iptal;
    public Text ilerleme,bolumIlerleme,bolum2Yazi;
    public Image ilerlemeCubugu,bolumCubugu;
    public bool QuitRequested {get;private set;}
    void Start(){Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;AnaSayfa();}
    void OnEnable()
    {
        basla.onClick.AddListener(Basla);bolumSec.onClick.AddListener(BolumSec);kontroller.onClick.AddListener(Kontroller);cikis.onClick.AddListener(Cikis);
        bolum1.onClick.AddListener(Basla);bolum2.onClick.AddListener(IkinciBolum);geriBolum.onClick.AddListener(AnaSayfa);geriKontrol.onClick.AddListener(AnaSayfa);
        sifirla.onClick.AddListener(OnayIste);onay.onClick.AddListener(Sifirla);iptal.onClick.AddListener(Vazgec);
    }
    void OnDisable()
    {
        basla.onClick.RemoveListener(Basla);bolumSec.onClick.RemoveListener(BolumSec);kontroller.onClick.RemoveListener(Kontroller);cikis.onClick.RemoveListener(Cikis);
        bolum1.onClick.RemoveListener(Basla);bolum2.onClick.RemoveListener(IkinciBolum);geriBolum.onClick.RemoveListener(AnaSayfa);geriKontrol.onClick.RemoveListener(AnaSayfa);
        sifirla.onClick.RemoveListener(OnayIste);onay.onClick.RemoveListener(Sifirla);iptal.onClick.RemoveListener(Vazgec);
    }
    void Paneller(GameObject panel){anaPanel.SetActive(panel==anaPanel);bolumPanel.SetActive(panel==bolumPanel);kontrolPanel.SetActive(panel==kontrolPanel);sifirlaOnay.SetActive(false);Yenile();}
    public void AnaSayfa(){Paneller(anaPanel);basla.Select();}
    void BolumSec(){Paneller(bolumPanel);bolum1.Select();}
    void Kontroller(){Paneller(kontrolPanel);geriKontrol.Select();}
    public void Yenile()
    {
        int points=Rota4Career.SavedPoints;
        ilerleme.text=bolumIlerleme.text=$"KARİYER PUANI: {points}  •  İKİ BÖLÜM DE AÇIK";
        ilerlemeCubugu.transform.parent.gameObject.SetActive(false);
        bolumCubugu.transform.parent.gameObject.SetActive(false);
        bolum2.interactable=true;
        bolum2Yazi.text="02  SINIR HATTI\n<size=20>Bombardıman • İkmal • Hurricane</size>";
    }
    void Basla()=>Yukle(Level1);
    void IkinciBolum()=>Yukle(Level2);
    void OnayIste(){sifirlaOnay.SetActive(true);sifirlaOnay.transform.SetAsLastSibling();iptal.Select();}
    void Vazgec(){sifirlaOnay.SetActive(false);sifirla.Select();}
    void Sifirla(){if(!sifirlaOnay.activeSelf)return;Rota4Career.ResetSavedProgress();Bolum7KayitDosyasi.IlerlemeyiSifirla();Vazgec();Yenile();}
    void Cikis(){QuitRequested=true;Application.Quit();}
    public static bool Yukle(string path)
    {
        if(!Application.CanStreamedLevelBeLoaded(path)){Debug.LogError("Build Profile sahnesi eksik: "+path);return false;}
        Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;SceneManager.LoadScene(path);return true;
    }
}
