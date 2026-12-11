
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
            var rotationAxis = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<float>();
            var rotation = rotationAxis * PlayerCharacteristicsContainer.Instance.RotationSpeed;

            Rigidbody.AddTorque(rotation);

            float velocity = Rigidbody.angularVelocity;
            velocity = Mathf.Clamp(velocity, -MaxRotationSpeed, MaxRotationSpeed);
        }

        public void StopRotating()
        {
            Rigidbody.angularVelocity = 0;
        }
    }
}