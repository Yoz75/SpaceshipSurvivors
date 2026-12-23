using System.Collections.Generic;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Items/StatsItem")]
    public class PropsItem : Item
    {
        public float PlayerHorizontalSpeed, PlayerVerticalSpeed, PlayerRotationSpeed;
        public float PlayerDamage, PlayerAttackCooldownDecrease;
        public float PlayerHeal, PlayerMaxHPIncrease;

        private const string PlayerTag = "Player", PlayerBlastersTag = "PlayerBlasters";
        private const float MinPlayerAttackCooldown = 0.01f;
        private List<PlayerAttacker> PlayerBlasters = new();
        private Health PlayerHealth;

        public override void OnSelected()
        {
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
            ref float horizontalSpeed = ref PlayerCharacteristicsContainer.Instance.HorizontalSpeed;
            ref float verticalSpeed = ref PlayerCharacteristicsContainer.Instance.VerticalSpeed;
            ref float rotationSpeed = ref PlayerCharacteristicsContainer.Instance.RotationSpeed;

            horizontalSpeed += PlayerHorizontalSpeed;
            verticalSpeed += PlayerVerticalSpeed;
            rotationSpeed += PlayerRotationSpeed;
        }

        private void UpdatePlayerHealth()
        {
            var newMaxHealth = PlayerHealth.Value + PlayerMaxHPIncrease;
            PlayerHealth.SetMaxHP(newMaxHealth);

            PlayerHealth.Heal(PlayerHeal);
        }

        private void UpdatePlayerAttachCharacteristics()
        {
            ref float cooldown = ref PlayerCharacteristicsContainer.Instance.PlayerAtackCooldown;
            cooldown -= PlayerAttackCooldownDecrease;
            cooldown = Mathf.Clamp(cooldown, MinPlayerAttackCooldown, float.MaxValue);            
        }
    }
}