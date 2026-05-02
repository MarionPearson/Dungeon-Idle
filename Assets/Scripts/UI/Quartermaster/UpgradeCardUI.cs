using ScriptableObjects;
using Systems;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Quartermaster
{
    public class UpgradeCardUI : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text descText;
        public TMP_Text costText;
        
        [SerializeField] private Button buyButton;

        private ShopModifierDefinition upgradeData;
        public System.Action<ShopModifierDefinition> OnBuyRequested;

        public void Bind(ShopModifierDefinition def)
        {
            upgradeData = def;
            titleText.text = def.displayName;
            descText.text = def.description;
            costText.text = $"{def.cost} chits";
            
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyClicked);
        }

        private void OnBuyClicked()
        {
            OnBuyRequested?.Invoke(upgradeData);
        }
    }
}