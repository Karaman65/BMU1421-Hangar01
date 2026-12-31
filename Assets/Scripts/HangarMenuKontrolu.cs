#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Real Play/UI/scene tests; mission completion is a controlled method fixture, not flight testing.
public sealed class HangarMenuKontrolu:MonoBehaviour
{
    const string Dir="MenuChecks/";int failures;
    void Check(bool value,string message){File.AppendAllText(Dir+"play.txt",(value?"PASS: ":"FAIL: ")+message+"\n");if(!value)failures++;}
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Dir);File.WriteAllText(Dir+"play.txt","Actual Unity Play Mode: EventSystem button clicks, scenes, isolated PlayerPrefs and controlled mission-result fixtures. Not manual flights or built-executable quit testing.\n");
        var saved=new[]{Rota4Career.PointsKey,Rota4Career.UnlockKey,Rota4Career.RewardKey}.ToDictionary(k=>k,k=>(PlayerPrefs.HasKey(k),PlayerPrefs.GetInt(k,-1),PlayerPrefs.GetString(k,"")));
        Bolum7KayitDosyasi.Klasor=Path.GetFullPath(Dir+"Kayit"); // İLERLEMEYİ SIFIRLA kayit.json'ı da sıfırlar: gerçek kayda dokunma
        Rota4Career.TestPrefix="BMU1421.MenuTest.";Rota4Career.ResetSavedProgress();
        var run=Run();while(true){bool next;object value=null;try{next=run.MoveNext();if(next)value=run.Current;}catch(Exception e){Check(false,e.ToString());break;}if(!next)break;yield return value;}
        Rota4Career.TestPrefix="";Bolum7KayitDosyasi.Klasor=null;
        Check(saved.All(pair=>PlayerPrefs.HasKey(pair.Key)==pair.Value.Item1&&PlayerPrefs.GetInt(pair.Key,-1)==pair.Value.Item2&&PlayerPrefs.GetString(pair.Key,"")==pair.Value.Item3),"Actual student career keys untouched by isolated tests");
        File.WriteAllText(Dir+"done.txt","failures="+failures);
    }
    IEnumerator Run()
    {
        Check(UnityEditor.EditorBuildSettings.scenes[0].path==HangarAnaMenu.MenuScene&&UnityEditor.EditorBuildSettings.scenes[0].enabled,"MainMenu is enabled Build scene0");
        SceneManager.LoadScene(0);yield return null;yield return null;
        var menu=FindFirstObjectByType<HangarAnaMenu>();
        Check(menu!=null&&SceneManager.GetActiveScene().path==HangarAnaMenu.MenuScene,"Startup scene0 opens proper Main Menu");
        Check(!Rota4Career.Level2Unlocked&&Rota4Career.SavedPoints==0,"Fresh progress: Level1 available, Level2 locked at0/1110");
        Snapshot(menu.GetComponent<Canvas>(),Camera.main,Dir+"menu-home.png");
        Click(menu.kontroller);yield return null;Check(menu.kontrolPanel.activeSelf,"Controls button opens actual flight/bomb instructions");Click(menu.geriKontrol);yield return null;
        Click(menu.bolumSec);yield return null;Check(menu.bolumPanel.activeSelf&&!menu.bolum2.interactable&&menu.bolum2Yazi.text.Contains("KİLİTLİ"),"Level selection displays lock and progress");
        Snapshot(menu.GetComponent<Canvas>(),Camera.main,Dir+"menu-locked.png");
        ExecuteEvents.Execute(menu.bolum2.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
        Check(SceneManager.GetActiveScene().path==HangarAnaMenu.MenuScene&&!HangarAnaMenu.Yukle(HangarAnaMenu.Level2),"Locked Level2 rejects both UI click and transition helper");
        Click(menu.geriBolum);yield return null;Click(menu.basla);yield return null;yield return null;
        var m=FindFirstObjectByType<SortieMission>();Check(m!=null&&m.isActiveAndEnabled,"Start Game loads existing Rota4");
        Complete(m);yield return null;yield return null;
        Check(Rota4Career.SavedPoints==370&&!Rota4Career.Level2Unlocked,"Successful Rota4 rewards370; threshold remains1110");
        var career=FindFirstObjectByType<Rota4Career>();var settle=typeof(Rota4Career).GetMethod("Settle",BindingFlags.Instance|BindingFlags.NonPublic);
        settle.Invoke(career,null);settle.Invoke(career,null);
        var changed=(Action)typeof(SortieMission).GetField("Changed",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(m);changed?.Invoke();
        Check(Rota4Career.SavedPoints==370,"Repeated finish callbacks cannot award duplicate points");
        var nav=FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single();Check(!nav.sonraki.gameObject.activeSelf,"Next Level hidden before unlock");
        var success=FindFirstObjectByType<SortieHUD>();var replay=success.completePanel.GetComponentsInChildren<Button>(true).Single(b=>b.name=="Restart");
        Click(replay);yield return null;yield return null;m=FindFirstObjectByType<SortieMission>();
        Check(m.Score==0&&!m.Finished&&Rota4Career.SavedPoints==370&&!m.aircraft.GetComponent<Rigidbody>().isKinematic,"Original Replay restarts Rota4 while preserving career");
        m.RegisterPhoto(m.objectives[0]);m.AdvanceClock(m.sortieDuration+1);yield return null;
        Check(m.Failed&&m.Score==100&&Rota4Career.SavedPoints==370,"Failed sortie photo score does not enter cumulative wallet");
        nav=FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single();Check(!nav.sonraki.gameObject.activeSelf,"Failure never offers Next Level");Click(nav.anaMenu);yield return null;yield return null;
        menu=FindFirstObjectByType<HangarAnaMenu>();Check(menu!=null&&menu.ilerleme.text.Contains("370"),"Result Main Menu button works and reloads saved progress");
        Click(menu.sifirla);yield return null;Check(menu.sifirlaOnay.activeSelf&&Rota4Career.SavedPoints==370,"Reset first asks confirmation");Click(menu.iptal);yield return null;Check(!menu.sifirlaOnay.activeSelf&&Rota4Career.SavedPoints==370,"Cancel reset preserves career");
        Click(menu.sifirla);yield return null;Click(menu.onay);yield return null;Check(Rota4Career.SavedPoints==0&&!Rota4Career.Level2Unlocked,"Confirmed reset clears only career/unlock/reward keys");
        // Three real successful mission-method completions, not direct PlayerPrefs point injection.
        for(int i=1;i<=3;i++)
        {
            if(i==1){Click(menu.bolumSec);yield return null;Click(menu.bolum1);}else Click(menu.basla);
            yield return null;yield return null;m=FindFirstObjectByType<SortieMission>();Complete(m);yield return null;yield return null;
            Check(Rota4Career.SavedPoints==i*370,"Successful sortie cumulative points "+(i*370));
            nav=FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single();
            if(i<3){Check(!nav.sonraki.gameObject.activeSelf,"Next remains hidden below1110");Click(nav.anaMenu);yield return null;yield return null;menu=FindFirstObjectByType<HangarAnaMenu>();}
        }
        Check(Rota4Career.Level2Unlocked&&nav.sonraki.gameObject.activeSelf,"Three successes unlock Level2 and show valid Next button");
        Snapshot(FindFirstObjectByType<SortieHUD>().GetComponent<Canvas>(),m.view,Dir+"result-next.png");
        Click(nav.sonraki);yield return null;yield return null;
        var r5=FindFirstObjectByType<Rota5GorevYoneticisi>();
        Check(r5!=null&&r5.ucus.enabled&&r5.yuk.Kalan==2&&r5.toplar.Length==3,"Unlocked Next loads intact Rota5 with two bombs and three guns");
        var pip=FindFirstObjectByType<Rota5BombaKamerasi>();var frame=FindFirstObjectByType<Rota5GorevHUD>().transform.Find("CockpitFrame").GetComponent<Image>();
        Check(pip!=null&&!pip.kamera.enabled&&frame.type==Image.Type.Tiled,"Responsive cockpit and bomb camera preserved");
        r5.Guncelle(r5.baslangicSuresi+1);yield return null;
        nav=FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single();Check(!nav.sonraki.gameObject.activeSelf,"No nonexistent Next Level offered after Level2 failure");
        Click(FindFirstObjectByType<Rota5GorevHUD>().yeniden);yield return null;yield return null;r5=FindFirstObjectByType<Rota5GorevYoneticisi>();
        Check(!r5.Bitti&&r5.Puan==0&&r5.yuk.Kalan==2&&r5.ucak.saglik.Can==100,"Original Level2 Replay resets mission/health/ammunition");
        foreach(var d in r5.depolar)d.Vur(d.enCokCan);yield return null;
        nav=FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single();
        Check(r5.Kazandi&&r5.Puan==400&&!nav.sonraki.gameObject.activeSelf&&Rota4Career.SavedPoints==1110,"Level2 success preserves career and has Replay/Main Menu, no Next");
        Click(nav.anaMenu);yield return null;yield return null;menu=FindFirstObjectByType<HangarAnaMenu>();
        Click(menu.bolumSec);Check(menu.bolum2.interactable&&menu.bolumIlerleme.text.Contains("1110"),"Menu reload retains unlocked Level2 and full progress");
        Snapshot(menu.GetComponent<Canvas>(),Camera.main,Dir+"menu-unlocked.png");
        Click(menu.bolum2);yield return null;yield return null;r5=FindFirstObjectByType<Rota5GorevYoneticisi>();Check(r5!=null,"Unlocked level-selection button loads Level2");
        r5.Guncelle(r5.baslangicSuresi+1);yield return null;Click(FindObjectsByType<HangarGorevGezinme>(FindObjectsSortMode.None).Single().anaMenu);yield return null;yield return null;
        menu=FindFirstObjectByType<HangarAnaMenu>();Click(menu.cikis);Check(menu.QuitRequested,"Quit button invokes Application.Quit; Editor correctly remains running");
        Check(Rota4Career.SavedPoints==1110,"Isolated1110 reward saved for separate-process persistence test");PlayerPrefs.Save();
    }
    static void Complete(SortieMission mission)
    {
        foreach(var target in mission.objectives)mission.RegisterPhoto(target);
        typeof(SortieMission).GetMethod("CompleteSortie",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(mission,null);
    }
    void Click(Button button)
    {
        Check(button!=null&&button.isActiveAndEnabled&&button.interactable&&button.targetGraphic.raycastTarget,"Clickable: "+(button!=null?button.name:"null"));
        if(button==null)return;Canvas.ForceUpdateCanvases();var point=RectTransformUtility.WorldToScreenPoint(null,button.GetComponent<RectTransform>().position);
        var data=new PointerEventData(EventSystem.current){position=point,button=PointerEventData.InputButton.Left};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
        Check(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform)),"UI raycast reaches button: "+button.name);
        ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Snapshot(Canvas canvas,Camera camera,string path)
    {
        var rt=new RenderTexture(1920,1080,24);var active=RenderTexture.active;var target=camera.targetTexture;var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;
        try{camera.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=rt;var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());Destroy(image);}
        finally{camera.targetTexture=target;canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;RenderTexture.active=active;Canvas.ForceUpdateCanvases();rt.Release();Destroy(rt);}
    }
}
#endif
