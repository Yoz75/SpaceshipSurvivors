using CSC;
using System;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Items/StatsItem")]
    public class PropsItem : Item
    {
        public float PlayerSpeed, PlayerRotationSpeed;
        public float PlayerDamage;
        public float PlayerHeal, PlayerMaxHPIncrease;

        private const string PlayerTag = "Player";
        private PlayerMover PlayerMover;
        private PrefabCreator PlayerBulletCreators;
        private Health PlayerHealth;

        public override void OnSelected()
        {
            PlayerMover = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerMover>();
            PlayerHealth = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<Health>();
            UpdateMovementProps();
            UpdatePlayerHealth();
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