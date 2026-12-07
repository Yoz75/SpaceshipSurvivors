using UnityEngine;

namespace SpS.MovementSystem
{
    public sealed class Mover : MonoBehaviour
    {
        public IMovement Movement;

        private void FixedUpdate()
        {
            Movement.Move();
        }
    }
}