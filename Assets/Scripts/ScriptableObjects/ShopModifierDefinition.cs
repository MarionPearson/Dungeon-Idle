using System.Collections.Generic;
using Models;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Shop/Shop Modifier")]
    public class ShopModifierDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        public string description;
        public int cost;

        public List<ShopModifierEffect> effects;

    }
}