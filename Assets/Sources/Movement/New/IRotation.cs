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
        /// <param name="deltaTime">the time went since previous call</param>
        public void Rotate(float deltaTime);

        /// <summary>
        /// Stop Rotation this something if it rotates
        /// </summary>
        public void StopRotating();
    }
}