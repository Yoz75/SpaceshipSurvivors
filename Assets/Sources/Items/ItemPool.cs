using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

namespace SpS
{
#nullable enable
    [CreateAssetMenu(fileName = "ItemPool", menuName = "SpS/ItemPool")]
    public class ItemPool : ScriptableObject
    {
        [SerializeField] private List<Item> RealItems;

        protected List<Item> Items = new();

        private void OnEnable()
        {
            Items.Clear();
            foreach(var item in RealItems)
            {
                Items.Add(item);
            }
        }

        /// <summary>
        /// Select a random item from the pool
        /// </summary>
        /// <returns></returns>
        public virtual Item? SelectRandom()
        {
            if(Items.Count == 0) return null;

            // I'd cache it but nuh, it's not too perfomance-consuming now
            int maxWeight = 0;
            foreach(var item in Items)
            {
                maxWeight += Rarity2WeightConverter.Convert(item.Rarity);
            }

            var selectedWeight = Random.Range(0, maxWeight);

            int totalWeight = 0;

            foreach(var item in Items)
            {
                totalWeight += Rarity2WeightConverter.Convert(item.Rarity);

                if(selectedWeight <= totalWeight)
                {
                    return item;
                }
            }

            return null;
        }
    }
#nullable restore
}