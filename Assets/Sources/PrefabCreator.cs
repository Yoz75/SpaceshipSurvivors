using UnityEngine;

namespace SpS
{
    public class PrefabCreator : MonoBehaviour
    {
        [SerializeField] private GameObject Prefab;

        public void Create()
        {
            var obj = Instantiate(Prefab);
            obj.transform.position = transform.position;
        }
    }
}
