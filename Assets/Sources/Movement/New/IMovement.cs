
using System;

namespace SpS.MovementSystem
{
    /// <summary>
    /// Something that can move
    /// </summary>
    public interface IMovement : IDisposable
    {
        /// <summary>
        /// Move this something
        /// </summary>\
        /// <param name="deltaTime">the time went since previous call</param>
        public void Move(float deltaTime);

        /// <summary>
        /// Stop moving this something if it moves
        /// </summary>
        public void StopMoving();
    }
}