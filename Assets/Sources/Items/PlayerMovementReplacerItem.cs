
using UnityEngine;

namespace SpS
{
    public enum PlayerMovementType
    {
        Rigidbody2D = 0,
        LinearVelocity
    }

    [CreateAssetMenu(menuName = "SpS/Props/Items/PlayerMovementReplacer Item")]
    public class TransformPlayerMovementReplacerItem : Item
    {
        [SerializeField] private PlayerMovementType MovementType;
        private const string PlayerTag = "Player";

        public override void OnSelected()
        {
            PlayerMover playerMover = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerMover>();

            Movement movement = null;
            switch(MovementType)
            {
                case PlayerMovementType.Rigidbody2D:
                    Destroy(playerMover.GetComponent<Movement>());
                    playerMover.Movement = playerMover.gameObject.AddComponent<Rigidbody2DMovement>();
                    break;
                case PlayerMovementType.LinearVelocity:
                    Destroy(playerMover.GetComponent<Movement>());
                    playerMover.Movement = playerMover.gameObject.AddComponent<LinearVelocityMovement>();
                    break;
            }
        }
    }
}