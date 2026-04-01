using CSC;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SpS
{
    /// <summary>
    /// Moves gameobject, when get input from axis or ui button
    /// </summary>
    [RequireComponent(typeof(Rigidbody2DMovement), typeof(Rigidbody2DRotation))]
    public class PlayerMover : PropsHolder<PlayerMovementSettings>
    {
        [SerializeField] private InputActionReference MoveInputAction;
        [SerializeField] private InputActionReference RotateInputAction;
        private Movement Movement;
        private IRotation Rotation;

        private float Impulse = 2;
        private float MaximalSpeed = 3;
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

            Rotation = GetComponent<Rigidbody2DRotation>();
            Movement = GetComponent<Rigidbody2DMovement>();
            Rotation ??= gameObject.AddComponent<Rigidbody2DRotation>();
            Movement ??= gameObject.AddComponent<Rigidbody2DMovement>();
        }

        private void FixedUpdate()
        {
            if(IsPaused) return;
            Movement.SetMaximalSpeed(MaximalSpeed);

            float  moveAction = RotateInputAction.action.ReadValue<float>();
            float rotateAction = MoveInputAction.action.ReadValue<float>();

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
        }

        private void MoveBack()
        {
            Movement.Move(0, -Impulse * Props.MovementSpeed);
        }

        private void MoveForward()
        {
            Movement.Move(0, Impulse * Props.MovementSpeed);
        }

        private void RotateRight()
        {
            Rotation.Rotate(-RotationSpeed * Props.RotationSpeed);
        }

        private void RotateLeft()
        {
            Rotation.Rotate(RotationSpeed * Props.RotationSpeed);
        }
    }
}