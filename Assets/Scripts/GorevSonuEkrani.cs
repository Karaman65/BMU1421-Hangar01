using UnityEngine;
using UnityEngine.SceneManagement;

public class GorevSonuEkrani : MonoBehaviour
{
    [SerializeField] private GorevYoneticisi gorev;
    [SerializeField] private UcusKontrol ucus;
    private bool goster, yukleniyor;
    private int puan;
    private string hata;
    private const string Rota4 = "Assets/Generated/Rota4/Rota4.unity";
    private void OnEnable() { if (gorev != null) gorev.GorevBitti += Bitir; }
    private void OnDisable() { if (gorev != null) gorev.GorevBitti -= Bitir; }
    private void Bitir(int toplam)
    {
        puan = toplam; goster = true;
        if (ucus != null) ucus.enabled = false;
    }
    private void OnGUI()
    {
        if (!goster) return;
        GUILayout.BeginArea(new Rect((Screen.width - 340) / 2f, (Screen.height - 190) / 2f, 340, 190), GUI.skin.box);
        GUILayout.Label("SORTIE TAMAM");
        GUILayout.Label("Toplam puan: " + puan);
        GUI.enabled = !yukleniyor;
        if (GUILayout.Button("YENİ SORTIE"))
        {
            if (gameObject.scene.path != Rota4 || !Application.CanStreamedLevelBeLoaded(Rota4))
                hata = "Rota4, etkin Build Profile sahne listesinde bulunamadi.";
            else { yukleniyor = true; SceneManager.LoadScene(Rota4, LoadSceneMode.Single); }
        }
        GUI.enabled = true;
        if (!string.IsNullOrEmpty(hata)) GUILayout.Label(hata);
        GUILayout.EndArea();
    }
}
