using UnityEngine;

namespace SpS.AttackSystem
{
    public class LaserAttack : IAttack
    {
        private readonly Transform LaserOrigin;
        private readonly LaserRenderer Renderer;
        private readonly float Damage, Range;
        private readonly ContactFilter2D ContactFilter;

        private float AttackTimer;
        private readonly float WaitTime;

        /// <summary>
        /// Create a new laser attack
        /// </summary>
        /// <param name="laserOrigin">the origin of the lazer</param>
        /// <<param name="laserRenderer">the renderer, witch will render laser</param>
        /// <param name="damage">the damage dealed to attacked health</param>
        /// <param name="range">the range of the attack</param>
        /// <param name="fireRate">the fire rate. Measured in attacks per second</param>
        /// <param name="attackMask">the layer mask. Attack will damage only entities on these layers</param>
        public LaserAttack(Transform laserOrigin, LaserRenderer laserRenderer, float damage, float range, float fireRate, LayerMask attackMask)
        {
            LaserOrigin = laserOrigin;
            Renderer = laserRenderer;
            Damage = damage;
            Range = range;
            WaitTime = 1 / fireRate;

            ContactFilter = new()
            {
                useLayerMask = true,
                layerMask = attackMask
            };
        }

        public void Attack(float deltaTime)
        {
            AttackTimer += deltaTime;
            if(AttackTimer >= WaitTime)
            {
                AttackTimer = 0;
                Attack();                
            }
        }

        private void DrawLaser(Vector3 endPoint)
        {
            Renderer.Render(LaserOrigin.position, endPoint);
        }

        private void Attack()
        {
            var colliders = Physics2D.OverlapCircle(LaserOrigin.position, Range, ContactFilter);

            foreach(var collider in colliders)
            {
                if(collider.gameObject.TryGetComponent<Health>(out var health))
                {
                    health.DealDamage(Damage);
                    DrawLaser(collider.gameObject.transform.position);
                }
            }
        }

        public void Dispose()
        {
            
        }
    }
}