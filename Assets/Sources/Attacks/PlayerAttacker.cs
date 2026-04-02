using CSC;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SpS
{
    public class PlayerAttacker : PropsHolder<PlayerAttackerProps>
    {
        [SerializeField] private InputActionReference AttackAction;
        [SerializeField] private Attack Attack;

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

            StartCoroutine(ShootCoroutine());   
        }

        private IEnumerator ShootCoroutine()
        {
            while (true)
            {
                while(IsPaused) yield return null;

                if(AttackAction.action.WasPerformedThisFrame())
                {
                    Attack.TryAttack(Props.Damage);
                    yield return new WaitForSeconds(Props.Cooldown);
                }

                yield return null;
            }
        }
    }
}