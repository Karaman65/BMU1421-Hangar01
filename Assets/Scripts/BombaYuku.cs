using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class BombaYuku : MonoBehaviour
{
    public const int Kapasite=2;
    public const int NominalLib=250; // designation, not a claim of a full aerodynamic model
    public Rota5UcakReferansi ucak;
    public Bomba prefab;
    public Transform birakmaNoktasi;
    public SortieMission gorev;
    public Rota5GorevYoneticisi rota5Gorev;
    public Key birakmaTusu=Key.B;
    [SerializeField] private int kalan=Kapasite;
    [SerializeField, Min(1), Tooltip("Bu uçağın taşıdığı bomba sayısı. Önceki bölümler 2 kullanır.")] private int kapasite=Kapasite;
    public int Kalan=>kalan;
    public int KapasiteDegeri=>kapasite;
    public event Action<int> YukDegisti;
    /// <summary>Bölüm 4 hedef kilidi: bırakılan bombayı bildirir. Önceki bölümler dinlemez.</summary>
    public event Action<Bomba> Birakildi;
    private void Awake(){kalan=kapasite;}
    /// <summary>Bölüm 4: kapasiteyi değiştirir ve yükü doldurur.</summary>
    public void KapasiteAyarla(int yeni){kapasite=Mathf.Max(1,yeni);kalan=kapasite;YukDegisti?.Invoke(kalan);}
    private void Update()
    {
        if(Time.timeScale>0&&birakmaTusu!=Key.None&&Keyboard.current!=null&&Keyboard.current[birakmaTusu].wasPressedThisFrame)Birak(out _);
    }
    public bool Birak(out Bomba bomb)
    {
        bomb=null;
        if(!isActiveAndEnabled||kalan<=0||ucak==null||ucak.govde==null||ucak.fizikKoku==null||prefab==null||birakmaNoktasi==null||(gorev!=null&&gorev.Finished)||(rota5Gorev!=null&&rota5Gorev.Bitti))return false;
        if((ucak.kontrol!=null&&!ucak.kontrol.isActiveAndEnabled)||(ucak.saglik!=null&&ucak.saglik.Can<=0)||(ucak.Agl(out float h)&&h<1))return false;
        Vector3 position=birakmaNoktasi.position;
        bomb=Instantiate(prefab,position,birakmaNoktasi.rotation);
        SceneManager.MoveGameObjectToScene(bomb.gameObject,gameObject.scene);
        bomb.Baslat(ucak.fizikKoku,ucak.BirakmaHizi(position));kalan--;YukDegisti?.Invoke(kalan);Birakildi?.Invoke(bomb);return true;
    }
    internal bool IkmalEt()
    {
        if(kalan!=0||!isActiveAndEnabled||(rota5Gorev!=null&&rota5Gorev.Bitti))return false;
        kalan=kapasite;YukDegisti?.Invoke(kalan);return true;
    }
}
