using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Quartermaster
{
    public class QuartermasterUI : MonoBehaviour
    {
        public Transform cardParent;
        public UpgradeCardUI cardPrefab;
        
        [SerializeField] private GameController gameController;

        public List<ShopModifierDefinition> allUpgrades;

        void Start()
        {
            foreach (var upgrade in allUpgrades)
            {
                var card = Instantiate(cardPrefab, cardParent, false);
                card.Bind(upgrade);
                card.OnBuyRequested += HandleBuyRequested;
                LayoutRebuilder.ForceRebuildLayoutImmediate(cardParent.GetComponent<RectTransform>());
            }
        }
        
        private void HandleBuyRequested(ShopModifierDefinition upgrade)
        {
            gameController.BuyUpgrade(upgrade);
        }
    }
}