using SpS.MovementSystem;
using UnityEngine;

namespace SpS
{
    public class PlayerSloppyMovement : IMovement
    {
        private readonly Rigidbody2D Rigidbody;
        private readonly float MaximalHorizontalSpeed;
        private readonly float MaximalVerticalSpeed;

        public PlayerSloppyMovement(Rigidbody2D rigidbody, float maximalHorizontalSpeed, float maximalVerticalSpeed)
        {
            Rigidbody = rigidbody;
            MaximalHorizontalSpeed = maximalHorizontalSpeed;
            MaximalVerticalSpeed = maximalVerticalSpeed;
        }

        public void Move()
        {
            var verticalMovementAxis = SelectedInputAssetContainer.Instance.VerticalMovementAxisAction.action.ReadValue<float>();
            var horizontalMovementAxis = SelectedInputAssetContainer.Instance.HorizontalMovementAxisAction.action.ReadValue<float>();

            var force = new Vector3(horizontalMovementAxis * PlayerCharacteristicsContainer.Instance.HorizontalSpeed, 
                verticalMovementAxis * PlayerCharacteristicsContainer.Instance.VerticalSpeed);

            Rigidbody.AddRelativeForce(force);

            var velocity = Rigidbody.linearVelocity;
            velocity.x = Mathf.Clamp(velocity.x, -MaximalHorizontalSpeed, MaximalHorizontalSpeed);
            velocity.y = Mathf.Clamp(velocity.y, -MaximalVerticalSpeed, MaximalVerticalSpeed);

            Rigidbody.linearVelocity = velocity;
        }

        public void StopMoving()
        {
            Rigidbody.linearVelocity = Vector2.zero;
        }
    }
}