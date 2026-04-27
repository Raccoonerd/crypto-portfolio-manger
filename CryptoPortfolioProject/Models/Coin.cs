namespace CryptoPortfolioProject.Models
{
    public class Coin
    {
        public string Id { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal PriceChangePercent24h { get; set; }
        public decimal MarketCap { get; set; }
    }
}