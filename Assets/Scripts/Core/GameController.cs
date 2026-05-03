using UnityEngine;
using TMPro;
using Models;
using ScriptableObjects;
using Systems;
using UI;

public class GameController : MonoBehaviour
{
    [Header("Game State")]
    
    [Header("UI")]
    public GameObject floatingChitPrefab;
    public RectTransform uiCanvas;

    public Player player = new Player();
    public ShopSystem shop = new ShopSystem();
    public HUDController hudController;

    void Start()
    {
        Debug.Log("GameController STARTED");
        shop.OnChitsGained += OnChitsGained;
        shop.OnStatsChanged += UpdateUI;
        UpdateUI();
    }

    void Update()
    {
        shop.Tick(Time.deltaTime);
    }
    
    public void OnSellButtonClicked()
    {
        // Debug.Log("Manual sale triggered!");
        shop.TriggerManualSale();
    }

    void UpdateUI()
    {
        UpdateChits(player.chits, shop.ChitsPerSecond);
    }
    
    void OnChitsGained(float chitAmount)
    {
        player.chits += chitAmount;
        SpawnChitPopup(chitAmount);
        UpdateUI();
    }

    public void BuyUpgrade(ShopModifierDefinition upgrade)
    {
        Debug.Log("Buying upgrade");
        shop.ApplyModifier(player, upgrade);
    }
    
    public void UpdateChits(float value, float rate)
    {
        hudController.UpdateChits(value, rate);
    }
    
    void SpawnChitPopup(float amount)
    {
        // Debug.Log("Spawning popup");

        GameObject obj = Instantiate(floatingChitPrefab, uiCanvas.transform, false);

        FloatingChitText popup = obj.GetComponent<FloatingChitText>();
        popup.SetValue(amount);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = Vector2.zero;
    }
}