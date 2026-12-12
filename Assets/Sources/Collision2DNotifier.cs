using System;
using UnityEngine;

namespace SpS
{
    public class Collision2DNotifier : MonoBehaviour
    {
        public Action<Collision2D> CollisionEnter;
        public Action<Collision2D> CollisionStay;
        public Action<Collision2D> CollisionExit;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            CollisionEnter?.Invoke(collision);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            CollisionStay?.Invoke(collision);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            CollisionExit?.Invoke(collision);
        }
    }
}