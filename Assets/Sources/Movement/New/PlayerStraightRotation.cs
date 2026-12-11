using SpS.MovementSystem;
using UnityEngine;

namespace SpS
{
    public class PlayerStraightRotation : IRotation
    {
        private readonly Rigidbody2D Rigidbody;

        public PlayerStraightRotation(Rigidbody2D rigidbody)
        {
            Rigidbody = rigidbody;
        }

        public void Rotate()
        {
            var rotationAxis = SelectedInputAssetContainer.Instance.RotationAxisAction.action.ReadValue<float>();
            var rotation = rotationAxis * PlayerCharacteristicsContainer.Instance.RotationSpeed;

            Rigidbody.angularVelocity = 0;
            Rigidbody.transform.eulerAngles += new Vector3(0, 0, rotation);
        }

        public void StopRotating()
        {
            Rigidbody.angularVelocity = 0;
        }
    }
}