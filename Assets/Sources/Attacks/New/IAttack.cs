using System;

namespace SpS.AttackSystem
{
    /// <summary>
    /// Something that can attack
    /// </summary>
    public interface IAttack : IDisposable
    {
        /// <summary>
        /// Make this thing attack something other
        /// </summary>
        /// <param name="deltaTime">the time passed since previous Attack call</param>
        public void Attack(float deltaTime);
    }
}