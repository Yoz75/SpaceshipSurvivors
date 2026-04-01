
using System.Collections.Generic;
using UnityEngine;
using SpS.Extensions;

namespace SpS
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class MeleeAttack : Attack
    {
        [SerializeField] private LayerMask AttackMask;

        private List<Health> CollidedHealthes = new();

        protected override bool TryAttackInternal(float health)
        {
            if(CollidedHealthes.Count <= 0) return false;

            for(int i = 0; i < CollidedHealthes.Count; i++)
            {
                CollidedHealthes[i].DealDamage(health);
            }

            return true;
        }

        public override bool CanAttack(Health health)
        {
            foreach(var obj in CollidedHealthes)
            {
                if(obj == health) return true;
            }

            return false;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(!AttackMask.ContainsLayer(collision.collider.gameObject.layer))
            {
                return;
            }

            Health health = collision.gameObject.GetComponent<Health>();
            if(health != null) CollidedHealthes.Add(health);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if(!AttackMask.ContainsLayer(collision.collider.gameObject.layer))
            {
                return;
            }

            Health health = collision.gameObject.GetComponent<Health>();
            if(health != null) CollidedHealthes.Remove(health);
        }
    }
}