using System.Collections.Generic;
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
        public float RotationSpeed;
        public float PlayerAtackCooldown;
        public float PlayerDamage;

        public IReadOnlyCollection<string> PlayerArtifacts => PlayerArtifacts_;

        private HashSet<string> PlayerArtifacts_ = new();

        /// <summary>
        /// Add artifact or silently do nothing if already added
        /// </summary>
        /// <param name="id"></param>
        public void AddArtifact(string id)
        {
            PlayerArtifacts_.Add(id);
        }

        private void Start()
        {
            Instance = this;
        }
    }
}