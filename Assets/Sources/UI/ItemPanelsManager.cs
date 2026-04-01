using CSC;
using System;
using System.Collections.Generic;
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
            var index = PlayerXP.CurrentLevel >= ItemsPerXPLevel.Count ? ItemsPerXPLevel.Count - 1 : PlayerXP.CurrentLevel;
            foreach(var panel in Panels)
            {
                var weightedItem = WeightedSelect<List<WeightedItem>, WeightedItem>.SelectRandom(ItemsPerXPLevel[index].Items);
                panel.SetItem(weightedItem.Item);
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