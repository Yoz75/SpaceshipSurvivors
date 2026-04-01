using UnityEngine;

namespace SpS
{
    public class ComponentEnabler : MonoBehaviour
    {
        [SerializeField] private Behaviour Component;

        public void EnableComponent()
        {
            Component.enabled = true;
        }

        public void DisableComponent()
        {
            Component.enabled = false;
        }
    }
}