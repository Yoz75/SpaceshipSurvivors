using CSC;
using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Moves gameobject in one of directions listed in <see cref="MoveDirection"/> by adding force to
    /// Rigidbody2D
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Rigidbody2DMovement : Movement
    {
        private Rigidbody2D Rigidbody;
        private float MaximalSpeed = float.PositiveInfinity;

        private bool IsPaused;

        private void Start()
        {
            GameState.Instance.StateChanged += (state) =>
            {
                if(state == State.Pause)
                {
                    IsPaused = true;
                }
                else
                {
                    IsPaused = false;
                }
            };

            Rigidbody = GetComponent<Rigidbody2D>();
            Rigidbody.gravityScale = 0;
        }

        public override void SetMaximalSpeed(float speed)
        {
            MaximalSpeed = speed;
        }

        public override void Move(float xImpulse, float yImpulse)
        {
            Rigidbody.linearVelocity = Vector2.ClampMagnitude(Rigidbody.linearVelocity, MaximalSpeed);
            Vector2 force = new Vector2(xImpulse, yImpulse);

            Rigidbody.AddRelativeForce(force);
        }

        public override void Rotate(float angle)
        {
            Rigidbody.AddTorque(angle);
            /*float angleRad = angle * Mathf.Deg2Rad;
            float torque = Rigidbody.inertia * (2f * angleRad / (Time.deltaTime * Time.deltaTime));

            Rigidbody.AddTorque(torque, ForceMode2D.Force);*/
        }

        private void Update()
        {
            if(IsPaused) Rigidbody.linearVelocity = Vector2.zero;
        }
    }
}