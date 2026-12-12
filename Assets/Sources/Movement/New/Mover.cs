using CSC;
using UnityEngine;

namespace SpS.MovementSystem
{
    public class Mover : MonoBehaviour
    {
        public IMovement Movement;

        private bool IsPaused;

        protected virtual void Start()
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
        }

        protected virtual void FixedUpdate()
        {
            if(IsPaused)
            {
                Movement.StopMoving();
            }
            else
            {
                Movement.Move(Time.fixedDeltaTime);
            }
        }
    }
}