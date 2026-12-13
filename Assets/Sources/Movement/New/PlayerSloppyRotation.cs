
using UnityEngine;

namespace SpS.MovementSystem
{
    public class PlayerSloppyRotation : IRotation
    {
        private readonly Rigidbody2D Rigidbody;

        public PlayerSloppyRotation(Rigidbody2D rigidbody)
        {
            Rigidbody = rigidbody;
        }

        public void Rotate()
        {
            const float baseAngleMultiplier = 1.5f;

            var rotationAxis = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<float>();
            var maxRotationSpeed = PlayerCharacteristicsContainer.Instance.RotationSpeed;
            var rotation = rotationAxis * PlayerCharacteristicsContainer.Instance.RotationSpeed * baseAngleMultiplier;

            Rigidbody.AddTorque(rotation * Mathf.Deg2Rad * Rigidbody.inertia);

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