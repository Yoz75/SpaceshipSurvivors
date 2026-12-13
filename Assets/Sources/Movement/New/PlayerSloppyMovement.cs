using SpS.MovementSystem;
using UnityEngine;

namespace SpS
{
    public class PlayerSloppyMovement : IMovement
    {
        private readonly Rigidbody2D Rigidbody;

        public PlayerSloppyMovement(Rigidbody2D rigidbody)
        {
            Rigidbody = rigidbody;
        }

        public void Move(float deltaTime)
        {
            var verticalMovementAxis = SelectedInputAssetContainer.Instance.VerticalMovementAxisAction.action.ReadValue<float>();
            var horizontalMovementAxis = SelectedInputAssetContainer.Instance.HorizontalMovementAxisAction.action.ReadValue<float>();

            var maximalHorizontalSpeed = PlayerCharacteristicsContainer.Instance.HorizontalSpeed;
            var maximalVerticalSpeed = PlayerCharacteristicsContainer.Instance.VerticalSpeed;

            var force = new Vector3(horizontalMovementAxis * maximalHorizontalSpeed, 
                verticalMovementAxis * maximalVerticalSpeed);

            Rigidbody.AddRelativeForce(force);

            var velocity = Rigidbody.linearVelocity;
            velocity.x = Mathf.Clamp(velocity.x, -maximalHorizontalSpeed, maximalHorizontalSpeed);
            velocity.y = Mathf.Clamp(velocity.y, -maximalVerticalSpeed, maximalVerticalSpeed);

            Rigidbody.linearVelocity = velocity;
        }

        public void StopMoving()
        {
            Rigidbody.linearVelocity = Vector2.zero;
        }

        public void Dispose()
        {

        }
    }
}