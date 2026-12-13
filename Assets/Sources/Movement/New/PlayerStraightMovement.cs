
using UnityEngine;

namespace SpS.MovementSystem
{
    public sealed class PlayerStraightMovement : IMovement
    {
        private readonly Rigidbody2D Rigidbody;

        public PlayerStraightMovement(Rigidbody2D rigidbody)
        {
            Rigidbody = rigidbody;
        }

        public void Move(float deltaTime)
        {
            var verticalMovementAxis = SelectedInputAssetContainer.Instance.VerticalMovementAxisAction.action.ReadValue<float>();
            var horizontalMovementAxis = SelectedInputAssetContainer.Instance.HorizontalMovementAxisAction.action.ReadValue<float>();

            var verticalSpeed = verticalMovementAxis * PlayerCharacteristicsContainer.Instance.VerticalSpeed;
            var horizontalSpeed = horizontalMovementAxis * PlayerCharacteristicsContainer.Instance.HorizontalSpeed;

            Rigidbody.linearVelocity = horizontalSpeed * Rigidbody.transform.right + verticalSpeed * Rigidbody.transform.up;
        }

        public void StopMoving()
        {
            Rigidbody.linearVelocity = Vector3.zero;
        }

        public void Dispose()
        {

        }
    }
}