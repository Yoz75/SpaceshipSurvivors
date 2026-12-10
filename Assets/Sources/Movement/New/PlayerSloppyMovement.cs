using SpS.MovementSystem;
using UnityEngine;

namespace SpS
{
    public class PlayerSloppyMovement : IMovement
    {
        private Rigidbody2D Rigidbody;
        private float MaximalHorizontalSpeed = float.PositiveInfinity;
        private float MaximalVerticalSpeed = float.PositiveInfinity;

        public PlayerSloppyMovement(Rigidbody2D rigidbody, float maximalHorizontalSpeed, float maximalVerticalSpeed)
        {
            Rigidbody = rigidbody;
            MaximalHorizontalSpeed = maximalHorizontalSpeed;
            MaximalVerticalSpeed = maximalVerticalSpeed;
        }

        public void Move()
        {
            Rigidbody.AddRelativeForce(Vector2.one);

            var velocity = Rigidbody.linearVelocity;
            velocity.x = Mathf.Clamp(velocity.x, -MaximalHorizontalSpeed, MaximalHorizontalSpeed);
            velocity.y = Mathf.Clamp(velocity.y, -MaximalVerticalSpeed, MaximalVerticalSpeed);
        }

        public void StopMoving()
        {
            Rigidbody.linearVelocity = Vector2.zero;
        }
    }
}