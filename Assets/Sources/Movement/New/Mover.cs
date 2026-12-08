using CSC;
using UnityEngine;

namespace SpS.MovementSystem
{
    public sealed class Mover : MonoBehaviour
    {
        public IMovement Movement;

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
        }

        private void FixedUpdate()
        {
            if(IsPaused)
            {
                Movement.StopMoving();
            }
            else
            {
                Movement.Move();
            }
        }
    }
}