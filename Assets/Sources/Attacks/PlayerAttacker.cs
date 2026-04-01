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

        private void Start()
        {
            StartCoroutine(ShootCoroutine());   
        }

        private IEnumerator ShootCoroutine()
        {
            while (true)
            {
                if(AttackAction.action.WasPerformedThisFrame())
                {
                    Attack.TryAttack(1488);
                    yield return new WaitForSeconds(Props.Cooldown);
                }

                yield return null;
            }
        }
    }
}