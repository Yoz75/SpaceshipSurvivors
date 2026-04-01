using CSC;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/PlayerAttackerProps")]
    public class PlayerAttackerProps : Props
    {
        public float Cooldown;
        public float Damage;
    }
}