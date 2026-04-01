using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpS
{
    public class ItemPanel : MonoBehaviour
    {
        [SerializeField] private Image ItemThumbnail;
        [SerializeField] private TMP_Text ItemName, ItemDescription;

        public void SetItem(Item item)
        {
            ItemThumbnail.sprite = item.Thumbnail;
            ItemName.text = item.Name;
            ItemDescription.text = item.Description;
        }
    }
}