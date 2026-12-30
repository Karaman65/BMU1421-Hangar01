using UnityEngine;
// Animator owns pivot rotation. This component only changes the state parameter and light outputs.
public sealed class Rota7Fener:MonoBehaviour {
 public Rota7Gorev gorev;public Animator animator;public Light lamba;public Light[] spotlar;public Renderer[] huzmeler;
 public bool Yandi=>gorev!=null&&!gorev.Gece;
 void Update(){bool on=Yandi;animator.SetBool("Yandi",on);lamba.intensity=on?3:.3f;for(int i=0;i<spotlar.Length;i++){spotlar[i].enabled=on;huzmeler[i].enabled=on;}}
}
