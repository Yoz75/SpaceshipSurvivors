using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SpS.UI
{
    public class ItemPanel : MonoBehaviour
    {
        [SerializeField] private Image ItemThumbnail;
        [SerializeField] private TMP_Text ItemName, ItemDescription;
        [SerializeField] private Button SelectButton;

        [SerializeField] private Item DefaultItem;

        private Item SelectedItem;

        public void SelectMe()
        {
            SelectedItem.OnSelected();
        }

        public void SetItem(Item item)
        {
            if(item == null)
            {
                item = DefaultItem;
            }

            ItemThumbnail.sprite = item.Thumbnail;
            ItemName.text = item.Name;
            ItemDescription.text = item.Description;

            SelectedItem = item;
        }
    }
}