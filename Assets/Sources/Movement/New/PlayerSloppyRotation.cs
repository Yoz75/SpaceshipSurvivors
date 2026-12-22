
using UnityEngine;

namespace SpS.MovementSystem
{
    public class PlayerSloppyRotation : IRotation
    {
        private readonly Rigidbody2D Rigidbody;
        private readonly Camera Camera;

        public PlayerSloppyRotation(Rigidbody2D rigidbody, Camera camera)
        {
            Rigidbody = rigidbody;
            Camera = camera;
        }

        public void Rotate(float deltaTime)
        {
            var mouseScreenPosition = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<Vector2>();
            var mouseWorldPosition = (Vector2)Camera.ScreenToWorldPoint(mouseScreenPosition);

            Vector2 direction = mouseWorldPosition - Rigidbody.position;

            float angleDifference = Vector2.SignedAngle(Rigidbody.transform.up, direction);

            var absAngle = Mathf.Abs(angleDifference);
            const float minimalDelta = 3f;

            if(absAngle < minimalDelta)
            {
                const float stopAngularDamping = 10f;
                Rigidbody.angularDamping = stopAngularDamping;
                return;
            }
            else
            {
                const float defaultAngularDamping = 0.05f;
                Rigidbody.angularDamping = defaultAngularDamping;
            }

            var maxRotationSpeed = PlayerCharacteristicsContainer.Instance.RotationSpeed;
            float rotationDirection = angleDifference > 0 ? 1 : angleDifference == 0 ? 0 : -1;

            Rigidbody.AddTorque(maxRotationSpeed * rotationDirection * Mathf.Deg2Rad * Rigidbody.inertia);

            float velocity = Rigidbody.angularVelocity;
            velocity = Mathf.Clamp(velocity, -maxRotationSpeed, maxRotationSpeed);

            Rigidbody.angularVelocity = velocity;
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