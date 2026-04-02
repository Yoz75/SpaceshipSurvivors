using CSC;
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
            Rigidbody.linearVelocity = Vector3.zero; //at some reason body still falling even with
            if(!string.IsNullOrEmpty(TargetTag))
            {
                Target = GameObject.FindGameObjectWithTag(TargetTag).GetComponent<Transform>();
            }
        }

        private void Update()
        {
            if(IsPaused) Rigidbody.linearVelocity = Vector2.zero;
            Rigidbody.linearVelocity = Vector2.ClampMagnitude(Rigidbody.linearVelocity, MaximalSpeed);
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

        public override void Rotate(float angle)
        {
            throw new System.NotImplementedException();
        }

        private Vector3 GetForceToTarget(float xImpulse, float yImpulse)
        {
            Vector2 force = (Target.position - transform.position).normalized;
            force.x *= xImpulse;
            force.y *= yImpulse;
            return force;
        }
        
    }
}
