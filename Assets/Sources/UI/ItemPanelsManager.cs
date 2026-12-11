using CSC;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpS.UI
{
    [Serializable]
    public struct WeightedItem : IWeighted
    {
        public int Weight_;
        public Item Item;
        public int Weight => Weight_;
    }

    [Serializable]
    public struct ItemsCollection
    {
        public List<WeightedItem> Items;
    }

    // Depricated!!
    public class ItemPanelsManager : MonoBehaviour
    {
        [SerializeField] List<ItemPanel> Panels;
        [SerializeField] List<ItemsCollection> ItemsPerXPLevel;
        [SerializeField] PlayerExperience PlayerXP;

        private void Start()
        {
            HidePanels();
        }

        public void ChooseRandomItemsForPanels()
        {
            var poolIndex = PlayerXP.CurrentLevel >= ItemsPerXPLevel.Count ? ItemsPerXPLevel.Count - 1 : PlayerXP.CurrentLevel;

            WeightedItem[] items = new WeightedItem[Panels.Count];
            int panelIndex = 0;

            foreach(var panel in Panels)
            {
                WeightedItem weightedItem = default;

                do
                {
                    weightedItem = WeightedSelect<List<WeightedItem>, WeightedItem>.SelectRandom(ItemsPerXPLevel[poolIndex].Items);
                } while(items.Contains(weightedItem));

                items[panelIndex] = weightedItem;
                panel.SetItem(weightedItem.Item);
                panelIndex++;
            }
        }

        public void ShowPanels()
        {
            foreach(var panel in Panels)
            {
                panel.gameObject.SetActive(true);
            }
        }

        public void HidePanels()
        {
            foreach(var panel in Panels)
            {
                panel.gameObject.SetActive(false);
            }
        }
    }
}