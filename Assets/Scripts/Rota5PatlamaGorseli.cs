using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Presentation-only subscriber. No overlap queries, damage, forces or mission calls.
[RequireComponent(typeof(Bomba)),DisallowMultipleComponent]
public sealed class Rota5PatlamaGorseli : MonoBehaviour
{
    public Material ates,duman,sok;
    [Range(.25f,3f)] public float gorselOlcek=1f;
    public static event Action<Scene,Vector3> Patladi;
    public static event Action<Bomba> Birakildi;
    Bomba bomba;bool kullanildi;
    void OnEnable(){bomba=GetComponent<Bomba>();bomba.Carpisti+=Carpma;}
    // Start runs after BombaYuku has assigned inherited velocity and the scene.
    void Start(){Birakildi?.Invoke(bomba);}
    void OnDisable(){if(bomba!=null)bomba.Carpisti-=Carpma;}
    void Carpma(RaycastHit hit)
    {
        if(kullanildi)return;kullanildi=true;
        Olustur(hit.point,hit.normal,gameObject.scene);
        Patladi?.Invoke(gameObject.scene,hit.point);
    }
    public GameObject Olustur(Vector3 point,Vector3 normal,Scene scene)
    {
        if(ates==null||duman==null||sok==null)return null;
        normal=normal.sqrMagnitude>.01f?normal.normalized:Vector3.up;
        var root=new GameObject("Rota5_PatlamaVFX");root.layer=2;
        SceneManager.MoveGameObjectToScene(root,scene);
        root.transform.SetPositionAndRotation(point+normal*.12f,Quaternion.FromToRotation(Vector3.up,normal));
        root.transform.localScale=Vector3.one*gorselOlcek;
        var flash=System(root,"01_Flash",ates,1,.16f,.16f,7,9,0,0);
        Colorize(flash,new Color(3.5f,2.3f,.85f),new Color(2,1,.2f),1f,0);
        Grow(flash,.3f,1.3f);
        var fire=System(root,"02_Fireball",ates,22,.65f,1.05f,2.2f,4.7f,1.7f,5.5f);
        var shape=fire.shape;shape.radius=.65f;shape.angle=58;
        Colorize(fire,new Color(2.7f,1.5f,.36f),new Color(1.05f,.18f,.015f),.95f,0);
        Grow(fire,.35f,1.7f);Turbulence(fire,.65f);
        var smoke=System(root,"03_RisingSmoke",duman,26,4.6f,7.2f,3,5.5f,.4f,2.1f);
        smoke.transform.localPosition=Vector3.up*1.4f;
        shape=smoke.shape;shape.radius=1.6f;shape.angle=24;
        Colorize(smoke,new Color(.13f,.12f,.105f),new Color(.32f,.3f,.27f),.82f,0);
        Grow(smoke,.5f,2.3f);Turbulence(smoke,1.15f);
        var rise=smoke.velocityOverLifetime;rise.enabled=true;rise.space=ParticleSystemSimulationSpace.World;
        rise.x=new ParticleSystem.MinMaxCurve(.35f);rise.y=new ParticleSystem.MinMaxCurve(2.4f);rise.z=new ParticleSystem.MinMaxCurve(.15f);
        var dust=System(root,"04_GroundDust",duman,30,1.8f,3.2f,1.3f,2.7f,3,7);
        shape=dust.shape;shape.angle=83;shape.radius=.75f;
        Colorize(dust,new Color(.48f,.39f,.27f),new Color(.55f,.48f,.37f),.42f,0);
        Grow(dust,.4f,2.4f);
        var drag=dust.limitVelocityOverLifetime;drag.enabled=true;drag.limit=2;drag.dampen=.45f;
        var debris=System(root,"05_Debris",duman,18,.65f,1.6f,.055f,.14f,5,13);
        shape=debris.shape;shape.angle=65;shape.radius=.5f;
        var main=debris.main;main.gravityModifier=1;
        Colorize(debris,new Color(.24f,.18f,.11f),new Color(.12f,.1f,.08f),1,0);
        var wave=System(root,"06_Shockwave",sok,1,.55f,.55f,26,26,0,0);
        wave.transform.localRotation=Quaternion.Euler(-90,0,0);
        wave.transform.localPosition=Vector3.up*.06f;
        wave.GetComponent<ParticleSystemRenderer>().alignment=ParticleSystemRenderSpace.Local;
        Colorize(wave,new Color(.85f,.72f,.49f),new Color(.6f,.53f,.42f),.3f,0);
        Grow(wave,.06f,1);
        foreach(var ps in root.GetComponentsInChildren<ParticleSystem>())ps.Play(false);
        Destroy(root,8.5f);
        return root;
    }
    static ParticleSystem System(GameObject root,string name,Material material,int count,float lifeMin,float lifeMax,float sizeMin,float sizeMax,float speedMin,float speedMax)
    {
        var go=new GameObject(name);go.layer=2;go.transform.SetParent(root.transform,false);
        var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.loop=false;main.playOnAwake=false;main.duration=.1f;
        main.startLifetime=new ParticleSystem.MinMaxCurve(lifeMin,lifeMax);
        main.startSize=new ParticleSystem.MinMaxCurve(sizeMin,sizeMax);
        main.startSpeed=new ParticleSystem.MinMaxCurve(speedMin,speedMax);
        main.startRotation=new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);
        main.maxParticles=count;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.scalingMode=ParticleSystemScalingMode.Hierarchy;
        var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
        var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=35;shape.radius=.05f;shape.rotation=new Vector3(-90,0,0);
        var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        renderer.maxParticleSize=1;renderer.sortMode=ParticleSystemSortMode.Distance;
        return ps;
    }
    static void Colorize(ParticleSystem ps,Color start,Color end,float alpha,float endAlpha)
    {
        var gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(start,0),new GradientColorKey(end,.75f)},
            new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(alpha,.08f),new GradientAlphaKey(alpha*.65f,.5f),new GradientAlphaKey(endAlpha,1)});
        var color=ps.colorOverLifetime;color.enabled=true;color.color=gradient;
    }
    static void Grow(ParticleSystem ps,float from,float to)
    {
        var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,from,1,to));
    }
    static void Turbulence(ParticleSystem ps,float strength)
    {
        var noise=ps.noise;noise.enabled=true;noise.strength=strength;noise.frequency=.22f;noise.scrollSpeed=.25f;noise.quality=ParticleSystemNoiseQuality.Low;noise.octaveCount=1;
    }
}
