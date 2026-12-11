using SpS.MovementSystem;
using System;
using UnityEngine;

namespace SpS.MovementSystem
{
    public enum PlayerRotationType
    {
        Straight = 0,
        Sloppy
    }
}

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Artifacts/Actions/PlayerRotationReplaceAction")]
    public class PlayerRotationReplaceArtifactAction : ArtifactAction
    {
        [SerializeField] PlayerRotationType RotationType;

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
            player.GetComponent<Rotator>().Rotation= RotationType switch
            {
                PlayerRotationType.Straight => new PlayerStraightRotation(rigidbody),
                PlayerRotationType.Sloppy =>
                   new PlayerSloppyRotation(rigidbody, PlayerCharacteristicsContainer.Instance.RotationSpeed),
                _ => throw new ArgumentException($"Unknown enum value: {RotationType}")
            };
        }
    }
}