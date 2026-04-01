using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Moves body to target
    /// </summary>
    [RequireComponent (typeof(Rigidbody2D))]
    public class PursuerMovement : Movement
    {
        public Transform Target;
        [SerializeField] private string TargetTag;
        private Rigidbody2D Rigidbody;
        private float MaximalSpeed;

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Rigidbody.gravityScale = 0;
            Rigidbody.linearVelocity = Vector3.zero; //at some reason body still falling even with
            if(!string.IsNullOrEmpty(TargetTag))
            {
                Target = GameObject.FindGameObjectWithTag(TargetTag).GetComponent<Transform>();
            }
        }

        public override void Move(float xImpulse, float yImpulse)
        {
            Rigidbody.linearVelocity = GetForceToTarget(xImpulse, yImpulse);
            transform.up = -(Target.position - transform.position);
        }

        public void MoveFromTarget(float xImpulse, float yImpulse)
        {
            Rigidbody.linearVelocity = -GetForceToTarget(xImpulse, yImpulse);
            transform.up = Target.position - transform.position;
        }

        public override void SetMaximalSpeed(float speed)
        {
            MaximalSpeed = speed;
        }

        private Vector3 GetForceToTarget(float xImpulse, float yImpulse)
        {
            Rigidbody.linearVelocity = Vector2.ClampMagnitude(Rigidbody.linearVelocity, MaximalSpeed);
            Vector2 force = (Target.position - transform.position).normalized;
            force.x *= xImpulse;
            force.y *= yImpulse;
            return force;
        }
        
    }
}
