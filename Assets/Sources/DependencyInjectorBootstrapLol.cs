using SpS.MovementSystem;
using UnityEngine;

namespace SpS
{
    /// <summary>
    /// I don't actually use dependency injection much but y not lol. It's injects all needed depdendencies
    /// </summary>
    public sealed class DependencyInjectorBootstrapLol : MonoBehaviour
    {
        [SerializeField] private Mover PlayerMover;
        [SerializeField] private Rotator PlayerRotator;
        [SerializeField] private Rigidbody2D PlayerRigidbody;

        private void Start()
        {
            // In past I used components instead of IMovable but it's a real asshole pain to add and delete a component every time
            // i love basic c# classes
            PlayerMover.Movement = new PlayerStraightMovement(PlayerRigidbody);
            PlayerRotator.Rotation = new PlayerStraightRotation(PlayerRigidbody);
        }
    }
}