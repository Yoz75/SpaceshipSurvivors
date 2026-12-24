using CSC;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpS.UI
{
    [Serializable]
    public struct ItemSelectorXPItemPool
    {
        public ItemPool Pool;
        public int MinXPLevel;
    }

    public class ItemDropper : MonoBehaviour
    {
        [SerializeField] List<ItemPanel> Panels;
        [SerializeField] PlayerExperience PlayerXP;

        [SerializeField] ItemSelectorXPItemPool[] Pools;

        private void Start()
        {
            HidePanels();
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

        public void ChooseRandomItemsForPanels()
        {
            ItemPool selectedPool = null;
            int minDifference = int.MaxValue;

            foreach(var pool in Pools)
            {
                var difference = PlayerXP.CurrentLevel - pool.MinXPLevel;
                if(difference < 0) continue;

                if(difference < minDifference)
                {
                    selectedPool = pool.Pool;
                }
            }

            foreach(var panel in Panels)
            {
                var item = selectedPool.SelectRandom();
                panel.SetItem(item);
            }
        }
    }
}