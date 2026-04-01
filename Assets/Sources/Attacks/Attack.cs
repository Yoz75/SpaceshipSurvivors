using CSC;
using UnityEngine;
using UnityEngine.Events;

namespace SpS
{
    public abstract class Attack : PropsHolder<AttackProps>
    {
        [SerializeField] private UnityEvent OnAttacked;

        public void TryAttack(float damage)
        {
            if(TryAttackInternal(damage))
                OnAttacked.Invoke();
        }

        protected abstract bool TryAttackInternal(float damage);

        public abstract bool CanAttack(Health health);
    }
}