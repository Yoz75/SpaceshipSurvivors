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

        private Item SelectedItem;

        public void AddOnSelected(UnityAction onSelected)
        {
            SelectButton.onClick.AddListener(onSelected);
        }

        public void SelectMe()
        {
            SelectedItem.OnSelected();
        }

        public void SetItem(Item item)
        {
            ItemThumbnail.sprite = item.Thumbnail;
            ItemName.text = item.Name;
            ItemDescription.text = item.Description;

            SelectedItem = item;
        }
    }
}