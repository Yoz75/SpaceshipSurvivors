using UnityEngine;

namespace SpS.MovementSystem
{
    public sealed class Rotator : MonoBehaviour
    {
        public IRotation Rotation;

        private void FixedUpdate()
        {
            Rotation.Rotate();
        }
    }
}