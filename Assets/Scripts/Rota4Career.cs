using System;
using UnityEngine;

// Rota4-only cumulative wallet. Scene score resets; career survives a new sortie.
public sealed class Rota4Career : MonoBehaviour
{
    public const string PointsKey = "BMU1421.Rota4.CareerPoints.v1";
    public const string UnlockKey = "BMU1421.Rota4.Hurricane.v1";
    public const string RewardKey = "BMU1421.Rota4.LastReward.v1";
    public const int Level2Threshold=1110;
#if UNITY_EDITOR
    // Automated tests use separate keys; real student progress is never reset by tests.
    public static string TestPrefix {get;set;}="";
#endif
    private static string Key(string key)
    {
#if UNITY_EDITOR
        return TestPrefix+key;
#else
        return key;
#endif
    }
    public static int SavedPoints=>Mathf.Max(0,PlayerPrefs.GetInt(Key(PointsKey),0));
    public static bool Level2Unlocked=>true; // Scores remain records, never access gates.
    public static void ResetSavedProgress()
    {
        foreach(string key in new[]{PointsKey,UnlockKey,RewardKey})PlayerPrefs.DeleteKey(Key(key));
        PlayerPrefs.Save();
    }
    public SortieMission mission;
    [Range(100,2000)] public int hurricaneThreshold = 1110;
    public int TotalPoints { get; private set; }
    public bool HurricaneUnlocked { get; private set; }
    public event Action UcakAcildi;
    public event Action<int> PuanDegisti;
    private bool settled;
    private string sortieId;
    private void Awake()
    {
        sortieId=Guid.NewGuid().ToString("N");TotalPoints=SavedPoints;
        HurricaneUnlocked=true;
    }
    private void OnEnable() { if(mission!=null) mission.Changed+=Settle; }
    private void OnDisable() { if(mission!=null) mission.Changed-=Settle; }
    private void Settle()
    {
        if(!Application.isPlaying || settled || mission==null || !mission.Finished || mission.Failed) return;
        settled=true;
        if(PlayerPrefs.GetString(Key(RewardKey),"")==sortieId)return;
        TotalPoints=(int)Math.Min(int.MaxValue,(long)SavedPoints+Mathf.Max(0,mission.Score));
        PlayerPrefs.SetInt(Key(PointsKey),TotalPoints);PlayerPrefs.SetString(Key(RewardKey),sortieId);
        PuanDegisti?.Invoke(TotalPoints);
        if(!HurricaneUnlocked && TotalPoints>=hurricaneThreshold)
        {
            HurricaneUnlocked=true;PlayerPrefs.SetInt(Key(UnlockKey),1);
            UcakAcildi?.Invoke();Debug.Log("Hawker Hurricane açıldı.");
        }
        PlayerPrefs.Save();
    }
}
