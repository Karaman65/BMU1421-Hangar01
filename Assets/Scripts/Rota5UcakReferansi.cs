using UnityEngine;

// One explicit binding point for a future supplied visual model; no Hurricane asset is fabricated.
[DisallowMultipleComponent]
public sealed class Rota5UcakReferansi : MonoBehaviour
{
    public Transform fizikKoku,gorselKok;
    public Rigidbody govde;
    public Behaviour kontrol;
    public Saglik saglik;
    public LayerMask zeminMaskesi=1;
    public bool Agl(out float height)
    {
        height=0;if(fizikKoku==null)return false;
        if(!Bomba.Tara(fizikKoku.position+Vector3.up*.05f,Vector3.down*10000,fizikKoku,zeminMaskesi,out var hit))return false;
        height=Mathf.Max(0,fizikKoku.position.y-hit.point.y);return true;
    }
    public Vector3 BirakmaHizi(Vector3 point)=>govde!=null?govde.GetPointVelocity(point):Vector3.zero;
}
