using CSC;
using UnityEngine;
namespace SpS
{

    [CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "SpS/Settings/PlayerMovementSettings")]
    public class PlayerMovementSettings : Props
    {
        public float RotationSpeed = 1;
        public float MovementSpeed = 1;
    }
}
