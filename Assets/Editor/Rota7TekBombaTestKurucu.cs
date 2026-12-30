using System.IO;
using UnityEditor;
using UnityEngine;
public static class Rota7TekBombaTestKurucu
{
    public static void Batch(){Directory.CreateDirectory("BridgeOneChecks");Rota7SanatKurucu.Apply();Rota7SanatKurucu.Apply();File.Delete("BridgeOneChecks/done.txt");SessionState.SetBool("BridgeOne",true);EditorApplication.EnterPlaymode();}
    [InitializeOnLoadMethod] static void Init(){EditorApplication.playModeStateChanged+=s=>{if(s!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool("BridgeOne",false))return;SessionState.SetBool("BridgeOne",false);new GameObject("Bridge collision verification").AddComponent<Rota7TekBombaDeneyi>();EditorApplication.update+=Watch;};}
    static void Watch(){if(!File.Exists("BridgeOneChecks/done.txt"))return;EditorApplication.update-=Watch;EditorApplication.Exit(File.ReadAllText("BridgeOneChecks/done.txt")=="failures=0"?0:1);}
}
