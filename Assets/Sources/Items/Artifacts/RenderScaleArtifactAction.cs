
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SpS
{
    [CreateAssetMenu(menuName ="SpS/Artifacts/Actions/Render Scale Action")]
    public class RenderScaleArtifactAction : ArtifactAction
    {
        [SerializeField] private int TargetHeight;

        public override void Activate()
        {
            var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(asset == null)
            {
                throw new System.NullReferenceException("URP Asset is null! WE ARE IN FUCKING HDRP??q!??!?!?!?");
            }

            float height = Screen.height;

            float targetScale = TargetHeight / height;

            asset.renderScale = targetScale;
        }
    }
}