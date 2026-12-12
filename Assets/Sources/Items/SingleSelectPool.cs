using Unity.VisualScripting;
using UnityEngine;

namespace SpS
{
    /// <summary>
    /// Like <see cref="ItemPool"/>, but each item can be only selected once
    /// </summary>
    [CreateAssetMenu(menuName = "SpS/Single Select Item Pool")]
    public class SingleSelectPool : ItemPool
    {
        public override Item SelectRandom()
        {
            if(Items.Count <= 0) return null;

            var item = base.SelectRandom();
            Items.Remove(item);

            return item;
        }
    }
}