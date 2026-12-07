using UnityEngine;

namespace SpS
{
    public class PlayerCharacteristicsContainer : MonoBehaviour
    {
        public static PlayerCharacteristicsContainer Instance
        {
            get;
            private set;
        }

        public float HorizontalSpeed, VerticalSpeed;

        private void Start()
        {
            Instance = this;
        }
    }
}