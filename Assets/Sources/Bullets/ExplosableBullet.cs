using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    public class ExplosableBullet : Bullet
    {
        [SerializeField] private float ExplosionRadius;


        protected override void DealDamage(Health health)
        {
            Explode();
        }

        private void Explode()
        {
            HashSet<Health> healthesToDamage = new();
            const int raysCount = 24;
            const float angleStep = 360 / raysCount;

            for(int i = 0; i < raysCount; i++)
            {
                float angle = i * angleStep * Mathf.Rad2Deg;
                Vector2 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));

                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, ExplosionRadius);

                foreach(var hit in hits)
                {
                    if(!hit) continue;

                    Health health = hit.collider.GetComponent<Health>();
                    if(health == null) continue;

                    healthesToDamage.Add(health);
                }
            }

            foreach(var health in healthesToDamage)
            {
                health.DealDamage(Damage);
            }

        }
    }
}