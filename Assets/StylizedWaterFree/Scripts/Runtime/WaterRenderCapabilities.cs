using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StylizedWaterFree
{
    /// <summary>Detects camera capabilities without changing cameras or pipeline assets.</summary>
    public static class WaterRenderCapabilities
    {
        private static readonly int TextureFlags = Shader.PropertyToID("_SWF_CameraTextures");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Install()
        {
            RenderPipelineManager.beginCameraRendering -= BeginCamera;
            RenderPipelineManager.beginCameraRendering += BeginCamera;
            Shader.SetGlobalVector(TextureFlags, Vector4.zero);
        }

        private static void BeginCamera(ScriptableRenderContext context, Camera camera)
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            bool depth = false, color = false;
            if (asset != null)
            {
                if (camera.cameraType == CameraType.SceneView)
                {
                    // URP 14 ignores AdditionalCameraData overrides for Scene View.
                    // Depth is forced on; the opaque copy follows the pipeline asset.
                    // Never sample a stale Game camera color texture when no copy ran.
                    bool supported = asset.scriptableRenderer is UniversalRenderer;
                    depth = supported;
                    color = supported && asset.supportsCameraOpaqueTexture;
                }
                else if (camera.TryGetComponent<UniversalAdditionalCameraData>(out var data))
                {
                    bool supported = data.scriptableRenderer is UniversalRenderer && data.renderType == CameraRenderType.Base;
                    depth = supported && data.requiresDepthTexture;
                    color = supported && data.requiresColorTexture;
                }
                else
                {
                    depth = asset.supportsCameraDepthTexture;
                    color = asset.supportsCameraOpaqueTexture;
                }
            }
            Shader.SetGlobalVector(TextureFlags, new Vector4(depth ? 1 : 0, color ? 1 : 0, 0, 0));
        }
    }
}
