using CSC;
using UnityEngine;
using UnityEngine.Events;

namespace SpS
{
    public class Health : PropsHolder<HealthProps>
    {
        [SerializeField] private UnityEvent OnDied_;
        public UnityEvent OnDied
        {
            get => OnDied_;
            private set => OnDied_ = value;
        }

        public float Value
        {
            get;
            private set;
        }

        public float MaxValue => Props.MaxHealth;

        public void SetMaxHP(float hp)
        {
            Props.MaxHealth = hp;
        }

        public void DealDamage(float damage)
        {
            Value -= damage;
            ClampHealth();
        }

        public void Heal(float health)
        {
            Value += health;
            ClampHealth();
        }

        private void ClampHealth()
        {
            if(Value <= 0)
            {
                Value = 0;
                OnDied.Invoke();
            }
            else if(Value > Props.MaxHealth)
            {
                Value = Props.MaxHealth;
            }
        }


        private void Start()
        {
            Value = Props.InitHealth;
        }
    }
}