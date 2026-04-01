using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Items/StatsItem")]
    public class PropsItem : Item
    {
        public float PlayerSpeed, PlayerRotationSpeed;
        public float PlayerDamage;
        public float PlayerHeal, PlayerMaxHPIncrease;

        private const string PlayerTag = "Player", PlayerBlastersTag = "PlayerBlasters";
        private PlayerMover PlayerMover;
        private List<BulletAttack> PlayerBlasters;
        private Health PlayerHealth;

        public override void OnSelected()
        {
            PlayerMover = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerMover>();
            PlayerHealth = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<Health>();
            
            var blasters = GameObject.FindGameObjectsWithTag(PlayerBlastersTag);
            foreach(var blaster in blasters)
            {
                PlayerBlasters.Add(blaster.GetComponent<BulletAttack>());
            }

            UpdateMovementProps();
            UpdatePlayerHealth();
            UpdatePlayerDamage();
        }

        private void UpdateMovementProps()
        {
            PlayerMovementSettings movementSettings = PlayerMover.GetProps();

            movementSettings.MovementSpeed += PlayerSpeed;
            movementSettings.RotationSpeed += PlayerRotationSpeed;
        }

        private void UpdatePlayerHealth()
        {
            PlayerHealth.Heal(PlayerHeal);

            var newMaxHealth = PlayerHealth.Value + PlayerMaxHPIncrease;
            PlayerHealth.SetMaxHP(newMaxHealth);
        }

        private void UpdatePlayerDamage()
        {

        }
    }
}