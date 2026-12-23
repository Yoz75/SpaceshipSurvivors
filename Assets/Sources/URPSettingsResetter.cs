using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SpS
{
    public class URPSettingsResetter : MonoBehaviour
    {
        private void Awake()
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(asset == null)
            {
                throw new System.NullReferenceException("URP Asset is null! WE ARE IN FUCKING HDRP??q!??!?!?!?");
            }

            asset.renderScale = 1f;
        }
    }
}