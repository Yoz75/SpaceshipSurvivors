using SpS.MovementSystem;
using System;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Artifacts/Actions/Player Movement Replace Action")]
    public class PlayerMovementReplaceArtifactAction : ArtifactAction
    {
        [SerializeField] MovementType MovementType;

        public override void Activate()
        {
            const string playerTag = "Player";
            var player = GameObject.FindGameObjectWithTag(playerTag);
            if(player == null)
            {
                Debug.LogError("Couldn't find an object iwht Player tag!");
                return;
            }

            var rigidbody = player.GetComponent<Rigidbody2D>();
            player.GetComponent<Mover>().Movement = MovementType switch
            {
                MovementType.Straight => new PlayerStraightMovement(rigidbody),
                MovementType.Sloppy =>
                   new PlayerSloppyMovement(rigidbody),
                _ => throw new ArgumentException($"Unknown or unsupported player movement type: {MovementType}")
            };
        }
    }
}