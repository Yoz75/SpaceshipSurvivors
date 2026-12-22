using SpS.MovementSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace SpS
{
    public class PlayerStraightRotation : IRotation
    {
        private readonly Rigidbody2D Rigidbody;
        private readonly Camera Camera;

        public PlayerStraightRotation(Rigidbody2D rigidbody, Camera camera)
        {
            Rigidbody = rigidbody;
            Camera = camera;
        }

        public void Rotate()
        {
            var mouseScreenPosition = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<Vector2>();
            var mouseWorldPosition = (Vector2)Camera.ScreenToWorldPoint(mouseScreenPosition);

            Vector2 direction = mouseWorldPosition - Rigidbody.position;

            float angleDifference = Vector2.SignedAngle(Rigidbody.transform.up, direction);

            var absAngle = Mathf.Abs(angleDifference);
            const float minimalDelta = 3f;

            if(absAngle < minimalDelta)
            {
                Rigidbody.angularVelocity = 0;
                return;
            }

            float rotationDirection = angleDifference > 0 ? 1 : angleDifference == 0 ? 0 : -1;
            Rigidbody.angularVelocity = rotationDirection * PlayerCharacteristicsContainer.Instance.RotationSpeed;
        }

        public void StopRotating()
        {
            Rigidbody.angularVelocity = 0;
        }

        public void Dispose()
        {

        }
    }
}