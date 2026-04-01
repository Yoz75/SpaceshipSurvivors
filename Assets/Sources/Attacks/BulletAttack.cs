using UnityEngine;

namespace SpS
{
    public class BulletAttack : Attack
    {
        [SerializeField] private GameObject BulletPrefab;

        protected override bool TryAttackInternal(float damage)
        {
            var bullet = Instantiate(BulletPrefab);
            bullet.transform.position = transform.position;
            bullet.transform.rotation = transform.rotation;

            var bulletProps = bullet.GetComponent<Bullet>().GetProps();
            bulletProps.Damage = damage;

            return true;
        }

        public override bool CanAttack(Health health)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.forward, Props.AttackRange);
            if(hit)
            {
                if(hit.collider.gameObject == health.gameObject)
                {
                    return true; 
                }
            }

            return false;
        }
    }
}
