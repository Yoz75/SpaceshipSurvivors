using CSC;
using UnityEngine;

namespace SpS
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class RangedAttackerMovement : Movement
    {
        [SerializeField] private float Range, Tolerance;
        [SerializeField] private string TargetTag;
        private Transform Target;
        private Rigidbody2D Rigidbody;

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
            Target = GameObject.FindGameObjectWithTag(TargetTag).GetComponent<Transform>();
        }

        public override void Move(float xImpulse, float yImpulse)
        {
            Vector2 currentPosition = Rigidbody.position;
            Vector2 targetPosition = Target.position;

            Vector2 toTarget = targetPosition - currentPosition;
            float distance = toTarget.magnitude;

            Vector2 direction = toTarget.normalized;

            // Сила импульса (модуль)
            float impulseStrength = new Vector2(xImpulse, yImpulse).magnitude;

            if(distance > Range + Tolerance)
            {
                Rigidbody.linearVelocity = direction * impulseStrength;
            }
            else if(distance < Range - Tolerance)
            {
                Rigidbody.linearVelocity = -direction * impulseStrength;
            }
            else
            {
                Rigidbody.linearVelocity = Vector2.zero;
            }
        }

        public override void Rotate(float angle)
        {
            throw new System.NotImplementedException();
        }

        private void Update()
        {
            if(IsPaused) Rigidbody.linearVelocity = Vector2.zero;
        }

        public override void SetMaximalSpeed(float speed)
        {
        }
    }
}