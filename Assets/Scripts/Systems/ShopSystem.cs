using System;
using Models;
using ScriptableObjects;
using UnityEngine;

namespace Systems
{
    public class ShopSystem
    {
        private readonly Shop shop = new Shop();
        private float timer;

        public event Action<float> OnChitsGained;
        public event Action OnStatsChanged;
        
        public float ChitsPerSecond
        {
            get
            {
                float interval = shop.secondsPerSale / shop.customerCount;
                return shop.chitsPerSale / interval;

                // Commenting out for now, as I suspect I only want a base value and not predictive value.
                /*float expectedSaleValue =
                    shop.chitsPerSale *
                    (1f + shop.critChance * (shop.critMultiplier - 1f));

                return (expectedSaleValue * shop.saleChance) / interval;*/
            }
        }
        
        public ShopViewData GetViewData()
        {
            return new ShopViewData
            {
                chitsPerSale = shop.chitsPerSale,
                secondsPerSale = shop.secondsPerSale,
                customerCount = shop.customerCount,
                critChance = shop.critChance,
                critMultiplier = shop.critMultiplier
            };
        }

        public void Tick(float dt)
        {
            timer += dt;

            float interval = shop.secondsPerSale / shop.customerCount;

            while (timer >= interval)
            {
                timer -= interval;

                // Customer decides whether to buy
                if (UnityEngine.Random.value <= shop.saleChance)
                {
                    float payout = shop.chitsPerSale;

                    // Critical sale check
                    if (UnityEngine.Random.value <= shop.critChance)
                    {
                        payout *= shop.critMultiplier;
                        // Debug.Log("CRITICAL SALE!");
                    }

                    // Debug.Log($"Sale for {payout} chits!");
                    OnChitsGained.Invoke(payout);
                }
                else
                {
                    // Debug.Log("Customer left without buying");
                }
            }
        }

        public void ApplyModifier(Player player, ShopModifierDefinition modifier)
        {
            if (player.chits < modifier.cost)
                return;

            player.chits -= modifier.cost;
            player.modifiers.Add(modifier);

            RecalculateStats(modifier);

            OnStatsChanged?.Invoke(0);
        }
        
        public void TriggerManualSale()
        {
            float payout = shop.manualChitsPerSale;

            if (UnityEngine.Random.value <= shop.manualCritChance)
            {
                payout *= shop.manualCritMultiplier;
            }

            OnChitsGained.Invoke(payout);
        }

        public void RecalculateStats(ShopModifierDefinition modifier)
        {
            foreach (var effect in modifier.effects)
            {
                switch (effect.type)
                {
                    case ModifierType.GoldPerSale:
                        shop.chitsPerSale = ApplyModifier(shop.chitsPerSale, effect);
                        Debug.Log($"Applying upgrade {modifier.displayName} - effect: {effect} -  new chitsPerSale: {shop.chitsPerSale}");
                        break;
                    case ModifierType.SecondsPerSale:
                        shop.secondsPerSale = ApplyModifier(shop.secondsPerSale, effect);
                        Debug.Log($"Applying upgrade {modifier.displayName} - effect: {effect} -  new secondsPerSale: {shop.secondsPerSale}");
                        break;
                    case ModifierType.CustomerCount:
                        shop.customerCount = ApplyModifier(shop.customerCount, effect);
                        Debug.Log($"Applying upgrade {modifier.displayName} - effect: {effect} -  new customerCount: {shop.customerCount}");
                        break;
                    case ModifierType.CritChance:
                        shop.critChance = ApplyModifier(shop.critChance, effect);
                        Debug.Log($"Applying upgrade {modifier.displayName} - effect: {effect} -  new critChance: {shop.critChance}");
                        break;
                    case ModifierType.CritMultiplier:
                        shop.critMultiplier = ApplyModifier(shop.critMultiplier, effect);
                        Debug.Log($"Applying upgrade {modifier.displayName} - effect: {effect} -  new critMultiplier: {shop.critMultiplier}");
                        break;
                }
            }
        }
        
        private float ApplyModifier(float baseValue, ShopModifierEffect effect)
        {
            if (effect.isMultiplicative)
                return baseValue * effect.value;
            else
                return baseValue + effect.value;
        }
    }
}