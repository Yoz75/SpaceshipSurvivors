using UnityEngine;
using CSC;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/ItemProps")]
    public class ItemProps : Props
    {
        public float PlayerSpeed = 1;
        public float PlayerRotationSpeed = 1;
        public float PlayerDamage = 1;
    }
}