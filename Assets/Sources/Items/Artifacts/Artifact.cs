
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(fileName = "Artifact", menuName = "SpS/Artifacts/Artifact")]
    public class Artifact : PropsItem
    {
        [SerializeField] private string Id_;
        [SerializeField] private ArtifactAction[] Actions;

        public string Id => Id_;

        public override void OnSelected()
        {
            base.OnSelected();

            foreach(var action in Actions)
            {
                action.Activate();
            }
        }
    }
}