using CSC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace SpS
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : PropsHolder<BulletProps>
    {
        [SerializeField] private UnityEvent OnHit;
        [SerializeField] private string CreatorTag = "Player";
        private Rigidbody2D Rigidbody;
        private const int DeathRaysCount = 24;

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            StartCoroutine(DieCoroutine());
        }

        private void Update()
        {
            Rigidbody.linearVelocity = transform.up * Props.Speed;            
        }

        private IEnumerator DieCoroutine()
        {
            yield return new WaitForSeconds(Props.AliveTime);
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            OnHit.Invoke();
            Explode();
        }

        private void Explode()
        {
            HashSet<Health> healthesToDamage = new();
            const float angleStep = 360 / DeathRaysCount;

            for(int i = 0; i < DeathRaysCount; i++)
            {
                float angle = i * angleStep * Mathf.Rad2Deg;
                Vector2 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));

                RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, Props.ExplosionRadius);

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
                if(health.CompareTag(CreatorTag)) continue;
                health.DealDamage(Props.Damage);
            }

            Destroy(gameObject);
        }
    }
}