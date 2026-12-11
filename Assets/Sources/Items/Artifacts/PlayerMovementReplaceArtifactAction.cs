using SpS.MovementSystem;
using System;
using UnityEngine;

namespace SpS.MovementSystem
{
    public enum PlayerMovementType
    {
        Straight = 0,
        Sloppy
    }
}

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Artifacts/Actions/PlayerMovementReplaceAction")]
    public class PlayerMovementReplaceArtifactAction : ArtifactAction
    {
        [SerializeField] MovementSystem.PlayerMovementType MovementType;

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
                MovementSystem.PlayerMovementType.Straight => new PlayerStraightMovement(rigidbody),
                MovementSystem.PlayerMovementType.Sloppy =>
                   new PlayerSloppyMovement(rigidbody, PlayerCharacteristicsContainer.Instance.HorizontalSpeed, PlayerCharacteristicsContainer.Instance.VerticalSpeed),
                _ => throw new ArgumentException($"Unknown enum value: {MovementType}")
            };
        }
    }
}