using CSC;
using UnityEngine;

namespace SpS.MovementSystem
{
    public class Rotator : MonoBehaviour
    {
        public IRotation Rotation;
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
                Rotation.StopRotating();
            }
            else
            {
                Rotation.Rotate(Time.fixedDeltaTime);
            }
        }
    }
}