using CSC;
using System.Collections;
using System.Globalization;
using UnityEngine;

namespace SpS
{
    public class Enemy : PropsHolder<EnemyProps>
    {
        [SerializeField] private Movement Movement;
        [SerializeField] private Attack Attack;

        private bool IsPaused;

        protected virtual void Start()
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

            StartCoroutine(AttackCoroutine());
        }

        private void OnDestroy()
        {
            const string deathSoundPlayerTag = "DeathSoundPlayer";

            var soundPlayer = GameObject.FindGameObjectWithTag(deathSoundPlayerTag);
            if(soundPlayer == null)
            {
                Debug.Log("An AudioSource with DeathSoundPlayer wasn't found. Skipping playing sound...");
                return;
            }

            soundPlayer.transform.position = transform.position;
            soundPlayer.GetComponent<AudioSource>().Play();
        }

        private IEnumerator AttackCoroutine()
        {
            while(true)
            {
                while(IsPaused) yield return null;

                Attack.TryAttack(Props.AttackDamage);
                yield return new WaitForSeconds(Props.AttackCooldown);
            }
        }

        private void Update()
        {
            if(IsPaused) return;
            Movement.Move(Props.MovementSpeed, Props.MovementSpeed);         
        }
    }
}