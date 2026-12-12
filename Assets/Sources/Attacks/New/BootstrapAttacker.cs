using System;
using UnityEngine;

namespace SpS.AttackSystem
{
    public enum AttackType
    {
        Melee = 0
    }

    public class BootstrapAttacker : Attacker
    {
        [SerializeField] private AttackType AttackType;

        [Tooltip(tooltip: "Dealed damage. Ignored if attack type doesn't support this field.")]
        [SerializeField] private float Damage;


        [Tooltip(tooltip: "Only objects on these layers can be damaged. Ignored if attack type doesn't support this field.")]
        [SerializeField] private LayerMask DamageLayerMask;

        private void Awake()
        {
            Attack = AttackType switch
            {
                AttackType.Melee => new MeleeAttack(gameObject, Damage, DamageLayerMask),
                _ => throw new ArgumentException($"Unknown attack type: {AttackType}"),
            };
        }
    }
}