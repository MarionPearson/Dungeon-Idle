using System.Collections.Generic;
using ScriptableObjects;

namespace Models
{
    [System.Serializable]
    public class Player
    {
        public float chits = 0f;
        
        public List<ShopModifierDefinition> modifiers = new List<ShopModifierDefinition>();
    }
}