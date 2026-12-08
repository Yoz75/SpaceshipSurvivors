using UnityEngine;

namespace SpS.MovementSystem
{
    /// <summary>
    /// Something that can rotate
    /// </summary>
    public interface IRotation 
    {
        /// <summary>
        /// Rotate this something
        /// </summary>
        public void Rotate();

        /// <summary>
        /// Stop Rotation this something if it rotates
        /// </summary>
        public void StopRotating();
    }
}