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

        private void Start()
        {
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

        private void Update()
        {
            
        }

        public override void SetMaximalSpeed(float speed)
        {
        }
    }
}