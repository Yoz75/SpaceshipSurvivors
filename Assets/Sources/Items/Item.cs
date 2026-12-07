using System;
using UnityEngine;


namespace SpS
{
    public abstract class Item : ScriptableObject
    {
        public Sprite Thumbnail;
        public string Name;
        [TextArea(3, 10)]
        public string Description;

        public abstract void OnSelected();
    }
}