using UnityEngine;

// Bounded timestamped ring buffer; no growing lists or per-frame allocations.
[DefaultExecutionOrder(-200), DisallowMultipleComponent]
public sealed class UcakSesGecmisi : MonoBehaviour
{
    public Rota4UcakKontrol ucak;
    [Min(1)] public float kayitSuresi=16;
    struct Sample {public double time; public Vector3 position;public float throttle;}
    private readonly Sample[] samples=new Sample[8192];
    private int start,count;
    private Sample At(int i)=>samples[(start+i)%samples.Length];
    private void OnEnable(){Temizle();}
    public void Temizle(){start=count=0;}
    private void LateUpdate(){if(ucak!=null)Kaydet(Time.timeAsDouble,ucak.transform.position,ucak.Gaz);}
    public void Kaydet(double time,Vector3 position,float throttle)
    {
        if(count>0 && time<At(count-1).time){start=count=0;}
        var sample=new Sample{time=time,position=position,throttle=throttle};
        if(count>0 && time==At(count-1).time){samples[(start+count-1)%samples.Length]=sample;return;}
        // Keep one sample before the retention boundary for interpolation.
        while(count>2 && time-At(1).time>kayitSuresi){start=(start+1)%samples.Length;count--;}
        if(count==samples.Length){start=(start+1)%samples.Length;count--;}
        samples[(start+count)%samples.Length]=sample;count++;
    }
    public bool Ornekle(double time,out Vector3 position,out float throttle)
    {
        position=default;throttle=0;
        if(count==0 || time<At(0).time || time>At(count-1).time)return false;
        int low=0,high=count-1;
        while(low<high){int mid=(low+high+1)/2;if(At(mid).time<=time)low=mid;else high=mid-1;}
        var a=At(low);var b=At(Mathf.Min(low+1,count-1));
        float t=b.time>a.time?(float)((time-a.time)/(b.time-a.time)):0;
        position=Vector3.LerpUnclamped(a.position,b.position,t);throttle=Mathf.LerpUnclamped(a.throttle,b.throttle,t);return true;
    }
}
