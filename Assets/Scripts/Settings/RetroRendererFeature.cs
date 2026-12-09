using UnityEngine;
using UnityEngine.Rendering.Universal;

// Same as URP's "Full Screen Pass Renderer Feature", but it runs only on the LAST camera
// of a stack. This way the retro effect is applied once, after the HeldItemCamera has
// drawn the broom, and the broom gets the effect too.
public class RetroRendererFeature : FullScreenPassRendererFeature
{
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // Only game cameras (not the Scene view), and only the camera that draws the final image
        if (renderingData.cameraData.cameraType != CameraType.Game || !renderingData.cameraData.resolveFinalTarget)
            return;

        base.AddRenderPasses(renderer, ref renderingData);
    }
}
