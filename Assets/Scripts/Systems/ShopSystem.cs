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

        public event System.Action<float> OnEconomyChanged;
        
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
                        Debug.Log("CRITICAL SALE!");
                    }

                    Debug.Log($"Sale for {payout} chits!");
                    OnEconomyChanged.Invoke(payout);
                }
                else
                {
                    Debug.Log("Customer left without buying");
                }
            }
        }

        public void ApplyModifier(Player player, ShopModifierDefinition modifier)
        {
            
        }
        
        public void TriggerManualSale()
        {
            float payout = shop.manualChitsPerSale;

            if (UnityEngine.Random.value <= shop.manualCritChance)
            {
                payout *= shop.manualCritMultiplier;
            }

            OnEconomyChanged.Invoke(payout);
        }
    }
}