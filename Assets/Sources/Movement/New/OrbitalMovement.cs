using UnityEngine;

namespace SpS.MovementSystem
{
    public class OrbitalMovement : IMovement
    {
        private readonly Transform Transform, Target;
        private readonly float Radius, RotationSpeed;

        private float CurrentAngle;

        public OrbitalMovement(Transform transform, Transform target, float radius, float rotationSpeed)
        {
            Transform = transform;
            Target = target;
            Radius = radius;
            RotationSpeed = rotationSpeed;
        }

        public void Move(float deltaTime)
        {
            CurrentAngle += RotationSpeed * deltaTime;

            var radAngle = CurrentAngle * Mathf.Deg2Rad;

            Vector3 position = Target.position + new Vector3(Mathf.Cos(radAngle), Mathf.Sin(radAngle)) * Radius;
            Transform.position = position;
        }

        public void StopMoving()
        {
            // our body doesn't move outside move method
        }

        public void Dispose()
        {

        }
    }
}