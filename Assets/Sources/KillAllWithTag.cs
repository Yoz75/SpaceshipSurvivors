using UnityEngine;

namespace SpS
{
    public class KillAllWithTag : MonoBehaviour
    {
        [SerializeField] private string Tag;

        public void KillWithTag()
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag(Tag);

            foreach(GameObject obj in objects)
            {
                var health = obj.GetComponent<Health>();
                if(health != null)
                {
                    health.DealDamage(int.MaxValue);
                }
            }
        }
    }
}