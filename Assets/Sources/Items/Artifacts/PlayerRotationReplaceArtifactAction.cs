using SpS.MovementSystem;
using System;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Artifacts/Actions/Player Rotation Replace Action")]
    public class PlayerRotationReplaceArtifactAction : ArtifactAction
    {
        [SerializeField] private string CameraTag;
        [SerializeField] RotationType RotationType;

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
                RotationType.Straight => new PlayerStraightRotation(rigidbody, GameObject.FindGameObjectWithTag("CameraTag").GetComponent<Camera>()),
                RotationType.Sloppy =>
                   new PlayerSloppyRotation(rigidbody, GameObject.FindGameObjectWithTag("CameraTag").GetComponent<Camera>()),
                _ => throw new ArgumentException($"Unknown or unsupported player rotation type: {RotationType}")
            };
        }
    }
}