using CSC;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SpS
{
    /// <summary>
    /// Moves gameobject, when get input from axis or ui button
    /// </summary>
    public class PlayerMover : PropsHolder<PlayerMovementSettings>
    {
        public Movement Movement;

        [SerializeField] private InputActionReference MoveInputAction;
        [SerializeField] private InputActionReference RotateInputAction;
        [SerializeField] private InputActionReference ListInputAction;

        private float Impulse = 2;
        private float RotationSpeed = 1;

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
            if(IsPaused) return;
            Movement.SetMaximalSpeed(Props.MovementSpeed);

            float moveAction = RotateInputAction.action.ReadValue<float>();
            float rotateAction = MoveInputAction.action.ReadValue<float>();
            float listAction = ListInputAction.action.ReadValue<float>();

            if(moveAction > 0)
            {
                RotateLeft();
            }
            else if(moveAction < 0)
            {
                RotateRight();
            }

            if(rotateAction > 0)
            {
                MoveForward();
            }
            else if(rotateAction < 0)
            {
                MoveBack();
            }

            if(listAction > 0)
            {
                MoveRight();
            }
            else if(listAction < 0)
            {
                MoveLeft();
            }
        }

        private void MoveBack()
        {
            Movement.Move(0, -Impulse * Props.MovementSpeed);
        }

        private void MoveForward()
        {
            Movement.Move(0, Impulse * Props.MovementSpeed);
        }

        private void MoveRight()
        {
            Movement.Move(Impulse * Props.MovementSpeed, 0);
        }

        private void MoveLeft()
        {
            Movement.Move(-Impulse * Props.MovementSpeed, 0);
        }

        private void RotateRight()
        {
            Movement.Rotate(-RotationSpeed * Props.RotationSpeed);
        }

        private void RotateLeft()
        {
            Movement.Rotate(RotationSpeed * Props.RotationSpeed);
        }
    }
}