using System.Collections.Generic;
using UnityEngine;

namespace SpS.UI
{
    public class ItemPanelsManager : MonoBehaviour
    {
        [SerializeField] List<ItemPanel> Panels;
        [SerializeField] List<Item> Items;

        private void Start()
        {
            foreach(var panel in Panels)
            {
                panel.AddOnSelected(HidePanels);
            }

            HidePanels();
        }

        public void ChooseRandomItemsForPanels()
        {
            foreach(var panel in Panels)
            {
                panel.SetItem(Items[Random.Range(0, Items.Count)]);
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