using UnityEngine;

// Visual attachment adapter only. Flight/mission logic remains on the existing Nu_D36 root.
public sealed class Rota5HurricaneGorseli : MonoBehaviour
{
    public BombaYuku yuk;
    public Transform sol,sag;
    void OnEnable(){if(yuk!=null){yuk.YukDegisti+=Sec;Sec(yuk.Kalan);}}
    void OnDisable(){if(yuk!=null)yuk.YukDegisti-=Sec;}
    void Sec(int kalan){if(sol!=null&&sag!=null)yuk.birakmaNoktasi=kalan==1?sag:sol;}
}
