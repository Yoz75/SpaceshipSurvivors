
using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Artifact rarity. Each value is weight
    /// </summary>
    public enum ArtifactRarity : long
    {
        // Btw 2 enum members can't have same vlaue, govnokod!
        /*
            Basic = 50%
            Rare = 25%
            Epic = 20%
            Legendary = 5%
        */
        Basic = 50,
        Rare = 25,
        Epic = 20,
        Legendary = 6
    }

    [CreateAssetMenu(fileName = "Artifact", menuName = "Sps/Items/Artifacts/Artifact")]
    public class Artifact : PropsItem
    {
        [SerializeField] private string Id_;
        [SerializeField] private ArtifactRarity Rarity_;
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