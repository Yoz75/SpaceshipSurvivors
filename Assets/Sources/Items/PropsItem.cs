using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Items/StatsItem")]
    public class PropsItem : Item
    {
        public float PlayerSpeed, PlayerRotationSpeed;
        public float PlayerDamage, PlayerAttackCooldownDecrease;
        public float PlayerHeal, PlayerMaxHPIncrease;

        private const string PlayerTag = "Player", PlayerBlastersTag = "PlayerBlasters";
        private const float MinPlayerAttackCooldown = 0.01f;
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
            UpdatePlayerAttachCharacteristics();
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

        private void UpdatePlayerAttachCharacteristics()
        {
            foreach(var blaster in PlayerBlasters)
            {
                var props = blaster.GetProps();
                props.Damage += PlayerDamage;
                props.Cooldown -= PlayerAttackCooldownDecrease;
                props.Cooldown = Mathf.Clamp(props.Cooldown, MinPlayerAttackCooldown, float.MaxValue);
            }
        }
    }
}