using System;
using UnityEngine;


namespace SpS
{
    [Serializable]
    public abstract class Item : ScriptableObject
    {
        public Sprite Thumbnail;
        public string Name;
        public string Description;

        public abstract void OnSelected();
    }
}