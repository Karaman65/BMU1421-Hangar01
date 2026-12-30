using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// URP assets are global in Unity. Scope a private pipeline to the active Rota4 scene
// during Play only, and restore the previous quality override when leaving it.
public sealed class Rota4RenderQuality : MonoBehaviour
{
    public UniversalRenderPipelineAsset pipeline;
    private RenderPipelineAsset previous;
    private bool applied;
    private void OnEnable()
    {
        if(!Application.isPlaying)return;
        SceneManager.activeSceneChanged+=SceneChanged;Refresh();
    }
    private void SceneChanged(Scene previousScene,Scene nextScene) { Refresh(); }
    private void Refresh()
    {
        if(SceneManager.GetActiveScene()==gameObject.scene && pipeline!=null)
        {
            if(applied)return;
            previous=QualitySettings.renderPipeline;QualitySettings.renderPipeline=pipeline;applied=true;
        }
        else Restore();
    }
    private void Restore()
    {
        if(!applied)return;
        if(QualitySettings.renderPipeline==pipeline)QualitySettings.renderPipeline=previous;
        applied=false;
    }
    private void OnDisable() { SceneManager.activeSceneChanged-=SceneChanged;Restore(); }
}
