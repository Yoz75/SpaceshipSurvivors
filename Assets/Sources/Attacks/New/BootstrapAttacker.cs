using System;
using UnityEngine;

namespace SpS.AttackSystem
{
    public enum AttackType
    {
        Melee = 0,
        Laser = 1,
        PlayerSingle
    }

    public class BootstrapAttacker : Attacker
    {
        [SerializeField] private AttackType AttackType;

        [Tooltip(tooltip: "Dealed damage. Ignored if attack type doesn't support this field.")]
        [SerializeField] private float Damage;

        [Tooltip(tooltip: "Attack range. Ignored if attack type doesn't support this field.")]
        [SerializeField] private float Range;

        [Tooltip(tooltip: "Fire rate of the attack. Ignored if attack type doesn't support this field.")]
        [SerializeField] private float FireRate;

        [Tooltip(tooltip: "Laser renderer. Ignored if attack type doesn't support this field.")]
        [SerializeField] private LaserRenderer LaserRenderer;

        [Tooltip(tooltip: "Bullet prefab. Ignored if attack type doesn't support this field.")]
        [SerializeField] private GameObject Prefab;

        [Tooltip(tooltip: "Only objects on these layers can be damaged. Ignored if attack type doesn't support this field.")]
        [SerializeField] private LayerMask DamageLayerMask;

        private void Awake()
        {
            Attack = AttackType switch
            {
                AttackType.Melee => new MeleeAttack(gameObject, Damage, DamageLayerMask),
                AttackType.Laser => new LaserAttack(gameObject.transform, LaserRenderer, Damage, Range, FireRate, DamageLayerMask),
                AttackType.PlayerSingle => new PlayerSingleAttack(gameObject.transform, Prefab),
                _ => throw new ArgumentException($"Unknown attack type: {AttackType}"),
            };
        }
    }
}