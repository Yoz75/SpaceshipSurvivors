using UnityEngine;

namespace SpS
{
    public class Destroyable : MonoBehaviour
    {
        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}