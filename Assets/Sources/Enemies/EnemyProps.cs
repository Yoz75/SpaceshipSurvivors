using CSC;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Enemy")]
    public class EnemyProps : Props
    {
        public float AttackCooldown;
        public float AttackDamage;
        public float MovementSpeed;
    }
}
