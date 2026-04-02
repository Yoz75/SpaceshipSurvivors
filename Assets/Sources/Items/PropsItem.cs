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
        private List<PlayerAttacker> PlayerBlasters = new();
        private Health PlayerHealth;

        public override void OnSelected()
        {
            PlayerMover = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerMover>();
            PlayerHealth = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<Health>();
            
            var blasters = GameObject.FindGameObjectsWithTag(PlayerBlastersTag);
            foreach(var blaster in blasters)
            {
                PlayerBlasters.Add(blaster.GetComponent<PlayerAttacker>());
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
            var newMaxHealth = PlayerHealth.Value + PlayerMaxHPIncrease;
            PlayerHealth.SetMaxHP(newMaxHealth);

            PlayerHealth.Heal(PlayerHeal);
        }

        private void UpdatePlayerDamage()
        {
            foreach(var blaster in PlayerBlasters)
            {
                blaster.GetProps().Damage += PlayerDamage;
            }
        }
    }
}