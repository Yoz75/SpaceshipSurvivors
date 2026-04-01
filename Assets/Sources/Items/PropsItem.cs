using CSC;
using System;
using UnityEngine;

namespace SpS
{
    public class PropsItem : Item, IPropsHolder<ItemProps>
    {
        [SerializeField] protected ItemProps Props;

        private PlayerMover PlayerMover;

        public ItemProps GetProps()
        {
            return Props;
        }

        public Props GetRawProps()
        {
            return Props;
        }

        public override void OnSelected()
        {
            
        }
    }
}