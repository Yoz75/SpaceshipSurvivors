using UnityEngine;

namespace SpS
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class LinearVelocityMovement : Movement
    {
        private Rigidbody2D Rigidbody;
        private float MaximalSpeed = float.PositiveInfinity;

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        public override void Move(float xImpulse, float yImpulse)
        {
            Rigidbody.linearVelocity = Vector2.zero;
            Vector2 distanceDelta = (Vector2)transform.right * xImpulse + (Vector2)transform.up * yImpulse;
            distanceDelta *= Time.deltaTime;
            var targetPosition = (Vector2)transform.position + distanceDelta;

            Rigidbody.MovePosition(targetPosition);
        }

        public override void SetMaximalSpeed(float speed)
        {
            MaximalSpeed = speed;
        }

        public override void Rotate(float angle)
        {
            const float rotationMultiplier = 10;

            Rigidbody.angularVelocity = 0;
            transform.eulerAngles += new Vector3(0, 0, angle) * rotationMultiplier;
        }
    }
}