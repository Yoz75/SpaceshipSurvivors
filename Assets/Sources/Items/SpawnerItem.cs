using UnityEngine;


namespace SpS
{
    public class SpawnerItem : Item
    {
        public GameObject Prefab;


        public override void OnSelected()
        {
            Instantiate(Prefab);
        }
    }
}