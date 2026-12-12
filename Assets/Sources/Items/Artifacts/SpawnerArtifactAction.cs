using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Artifacts/Actions/Spawner Action")]
    public class SpawnerArtifactAction : ArtifactAction
    {
        [SerializeField] private GameObject Prefab;

        public override void Activate()
        {
            Instantiate(Prefab);
        }
    }
}