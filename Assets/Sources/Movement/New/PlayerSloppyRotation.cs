
using UnityEngine;

namespace SpS.MovementSystem
{
    public class PlayerSloppyRotation : IRotation
    {
        private readonly Rigidbody2D Rigidbody;
        private readonly float MaxRotationSpeed;

        public PlayerSloppyRotation(Rigidbody2D rigidbody, float maxRotationSpeed)
        {
            Rigidbody = rigidbody;
            MaxRotationSpeed = maxRotationSpeed;
        }

        public void Rotate()
        {
            const float baseAngleMultiplier = 1.5f;

            var rotationAxis = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<float>();
            var rotation = rotationAxis * PlayerCharacteristicsContainer.Instance.RotationSpeed * baseAngleMultiplier;

            Rigidbody.AddTorque(rotation * Mathf.Deg2Rad * Rigidbody.inertia);

            float velocity = Rigidbody.angularVelocity;
            velocity = Mathf.Clamp(velocity, -MaxRotationSpeed, MaxRotationSpeed);

            Rigidbody.angularVelocity = velocity;
        }

        public void StopRotating()
        {
            Rigidbody.angularVelocity = 0;
        }
    }
}