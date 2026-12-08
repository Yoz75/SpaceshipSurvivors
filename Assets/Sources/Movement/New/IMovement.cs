
namespace SpS.MovementSystem
{
    /// <summary>
    /// Something that can move
    /// </summary>
    public interface IMovement
    {
        /// <summary>
        /// Move this something
        /// </summary>
        public void Move();

        /// <summary>
        /// Stop moving this something if it moves
        /// </summary>
        public void StopMoving();
    }
}