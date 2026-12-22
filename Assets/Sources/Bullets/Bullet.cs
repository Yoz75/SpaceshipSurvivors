using CSC;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Events;
namespace SpS
{
#nullable enable
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float Speed_;
        [SerializeField] private float Damage_;
        [SerializeField] private float AliveTime_;

        [SerializeField] private UnityEvent OnHit;
        [SerializeField] private string CreatorTag = "Player";

        private Rigidbody2D Rigidbody;

        private bool IsPaused;

        public float Speed => Speed;
        public float Damage
        {
            get => Damage_;
            set => Damage_ = value;
        }
        public float AliveTime => AliveTime_;

        private void Start()
        {
            GameState.Instance.StateChanged += (state) =>
            {
                if(state == State.Pause)
                {
                    IsPaused = true;
                }
                else if(state == State.Defeat)
                {
                    Destroy(gameObject);
                }
                else
                {
                    IsPaused = false;
                }
            };

            Rigidbody = GetComponent<Rigidbody2D>();
            StartCoroutine(DieCoroutine());
        }

        private void Update()
        {
            if(IsPaused)
            {
                Rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            Rigidbody.linearVelocity = transform.up * Speed_;            
        }

        private IEnumerator DieCoroutine()
        {
            yield return new WaitForSeconds(AliveTime_);
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            OnHit.Invoke();
            collision.gameObject.TryGetComponent<Health>(out var health);
            DealDamage(health);
            Destroy(gameObject);
        }
        
        /// <summary>
        /// Deal damage when a bullet hit something.
        /// </summary>
        /// <param name="health">The <see cref="Health"/>, witch was hitten by the bullet. Null if bullet hit something else</param>
        protected virtual void DealDamage(Health? health)
        {
            if(health == null) return;

            health.DealDamage(Damage_);
        }
    }
#nullable restore
}