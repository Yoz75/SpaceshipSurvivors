using CSC;
using UnityEngine;

namespace SpS
{
    [CreateAssetMenu(menuName = "SpS/Props/Bullet")]
    public class BulletProps : Props
    {
        public float Speed;
        public float Damage;
        public float ExplosionRadius;
        public float AliveTime;
    }
}