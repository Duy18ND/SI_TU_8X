using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SiTu8X.Core
{
    /// <summary>
    /// T32: keeps the built game near 60 fps. Fast GPUs follow the monitor instead of racing at 300 fps and heating up;
    /// integrated GPUs draw slightly fewer pixels (the HUD stays sharp). Never runs in the Editor, where it would edit the assets.
    /// </summary>
    public static class DisplayTuning
    {
        private const float IntegratedRenderScale = 0.8f;
        private const int IntegratedShadowCascades = 2;
        private const int IntegratedFrameCap = 60;
        private const int SmallVideoMemoryMb = 2048;

        public static void Apply()
        {
            if (Application.isEditor) return;

            if (!IsIntegratedGpu())
            {
                QualitySettings.vSyncCount = 1;
                return;
            }

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = IntegratedFrameCap;
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
            if (pipeline == null) return;
            pipeline.renderScale = IntegratedRenderScale;
            pipeline.shadowCascadeCount = IntegratedShadowCascades;
        }

        private static bool IsIntegratedGpu()
        {
            string gpu = SystemInfo.graphicsDeviceName;
            bool isIntel = gpu.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isArcCard = gpu.IndexOf("Arc", StringComparison.OrdinalIgnoreCase) >= 0;
            return (isIntel && !isArcCard) || SystemInfo.graphicsMemorySize < SmallVideoMemoryMb;
        }
    }
}
