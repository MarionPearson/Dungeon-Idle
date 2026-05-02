namespace Models
{
    [System.Serializable]
    public class Shop
    {
        // How much gold is made per sale
        public float chitsPerSale = 10f;

        // How many seconds a sale takes for a customer
        public float secondsPerSale = 2f;

        // How many customers the player can have at once
        public float customerCount = 1f;

        // The chance that a customer will buy
        public float saleChance = 0.8f; // 80%

        // The chance for a CRITICAL SALE
        public float critChance = .1f; // 10%
        public float critMultiplier = 3f;
        
        // Manual sale fields
        public float manualChitsPerSale = 1f;
        public float manualCritChance = 0.15f;
        public float manualCritMultiplier = 3f;
    }
}