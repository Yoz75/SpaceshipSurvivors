using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Some action, that activates when artifact was selected
    /// </summary>
    public abstract class ArtifactAction : ScriptableObject
    {
        public abstract void Activate();
    }
}