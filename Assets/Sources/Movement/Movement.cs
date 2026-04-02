
using UnityEngine;

namespace SpS
{
    public abstract class Movement : MonoBehaviour
    {
        public abstract void SetMaximalSpeed(float speed);
        public abstract void Move(float xImpulse, float yImpulse);
        public abstract void Rotate(float angle);
    }
}