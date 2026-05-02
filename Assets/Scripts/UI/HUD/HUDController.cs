using TMPro;
using UnityEngine;

namespace UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("Screens")]
        public GameObject shopScreen;
        public GameObject quartermasterScreen;
        
        [Header("UI")]
        public TMP_Text chitsText;

        void Start()
        {
            ShowShop();
        }

        public void ShowShop()
        {
            shopScreen.SetActive(true);
            quartermasterScreen.SetActive(false);
        }

        public void ShowQuartermaster()
        {
            shopScreen.SetActive(false);
            quartermasterScreen.SetActive(true);
        }

        public void UpdateChits(float chits, float rate)
        {
            chitsText.text = $"Chits: {chits} ({rate:0.0} / s)";
        }
    }
}