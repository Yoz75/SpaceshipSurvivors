using UnityEngine;
using SpS;
using System;
using SpS.Extensions;

namespace SpS.AttackSystem
{
    public class MeleeAttack : IAttack
    {
        private readonly float Damage;
        private readonly LayerMask DamageLayerMask;
        private readonly GameObject Object;
        private readonly Collision2DNotifier Notifier;

        /// <summary>
        /// Create a new melee attack.
        /// </summary>
        /// <param name="@object">the object that attacks something. Must have <see cref="Collision2DNotifier"/> component</param>
        /// <param name="damage">the damage dealed by this attack</param>
        public MeleeAttack(GameObject @object, float damage, LayerMask damageLayerMask)
        {
            Damage = damage;
            Object = @object;
            DamageLayerMask = damageLayerMask;

            Object.TryGetComponent(out Notifier);
            if(Notifier == null)
            {
                throw new ArgumentException($"Melee attack expected {@object.name} to have component Collision2DNotifier, but it doesn't exist!");
            }

            Notifier.CollisionEnter += Attack;
        }

        public void Attack(Collision2D collision)
        {
            collision.collider.TryGetComponent<Health>(out var health);
            if(!DamageLayerMask.ContainsLayer(collision.gameObject.layer))
            {
                return;
            }

            if(health != null)
            {
                health.DealDamage(Damage);
            }            
        }

        public void Attack(float deltaTime)
        {
            return;
        }

        public void Dispose()
        {
            Notifier.CollisionEnter -= Attack;
        }
    }
}