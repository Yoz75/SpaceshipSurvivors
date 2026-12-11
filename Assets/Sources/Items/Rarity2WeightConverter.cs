using UnityEngine;

namespace SpS
{
    public static class Rarity2WeightConverter
    {
        public static int Convert(ItemRarity rarity)
        {
            /*
                ВСего тут типа 100%
                покашто:
                    Базовый: 55%
                    Редкий: 25%
                    Эпический: 15%
                    Легендарный: 5%
             */


            return rarity switch
            {
                ItemRarity.Basic => 50,
                ItemRarity.Rare => 25,
                ItemRarity.Epic => 15,
                ItemRarity.Legendary => 5,
                _ => throw new System.ArgumentException($"Unknown rarity type: {rarity}!")
            };
        }
    }
}