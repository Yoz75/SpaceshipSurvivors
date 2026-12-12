using CSC;
using UnityEngine;

namespace SpS.AttackSystem
{
    public class Attacker : MonoBehaviour
    {
        private IAttack Attack_;
        public IAttack Attack
        {
            get => Attack_;
            set
            {
                if(Attack_ is not null)
                {
                    Attack.Dispose();
                }

                Attack_ = value;
            }
        }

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

        protected virtual void FixedUpdate()
        {
            if(IsPaused) return;

            Attack.Attack(Time.fixedDeltaTime);
        }
    }
}