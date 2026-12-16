using CSC;
using UnityEngine;
using UnityEngine.Events;

namespace SpS
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float MaxValue_;
        [SerializeField] private float Value_;
        [SerializeField] private UnityEvent OnDied_;

        public UnityEvent OnDied
        {
            get => OnDied_;
            private set => OnDied_ = value;
        }

        public float Value => Value_;
        public float MaxValue => MaxValue_;

        public void SetMaxHP(float hp)
        {
            MaxValue_ = hp;
            if(Value_ > MaxValue_)
            {
                Value_ = MaxValue_;
            }
        }

        public void DealDamage(float damage)
        {
            Value_ -= damage;
            ClampHealth();
        }

        public void Heal(float health)
        {
            Value_ += health;
            ClampHealth();
        }

        private void ClampHealth()
        {
            if(Value <= 0)
            {
                Value_ = 0;
                OnDied.Invoke();
            }
            else if(Value > MaxValue_)
            {
                Value_ = MaxValue_;
            }
        }
    }
}