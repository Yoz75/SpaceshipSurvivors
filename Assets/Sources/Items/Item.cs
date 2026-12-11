using UnityEngine;


namespace SpS
{
    /// <summary>
    /// Artifact rarity. Each value is weight
    /// </summary>
    public enum ItemRarity : int
    {
        // Btw 2 enum members can't have same vlaue, govnokod!
        /*
            Basic = 50%
            Rare = 25%
            Epic = 20%
            Legendary = 5%
        */
        Basic,
        Rare,
        Epic,
        Legendary
    }

    public abstract class Item : ScriptableObject
    {
        public Sprite Thumbnail;
        public string Name;
        public ItemRarity Rarity;
        [TextArea(3, 10)]
        public string Description;

        public abstract void OnSelected();
    }
}