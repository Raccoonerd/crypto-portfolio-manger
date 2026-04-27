using System.Text.Json.Serialization;
using CryptoPortfolioProject.Models;

namespace CryptoPortfolioProject.DTOs
{
    public class CoinGeckoDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("image")]
        public string Image { get; set; } = string.Empty;

        [JsonPropertyName("current_price")]
        public decimal? CurrentPrice { get; set; }

        [JsonPropertyName("price_change_percentage_24h")]
        public decimal? PriceChangePercentage24h { get; set; }

        [JsonPropertyName("market_cap")]
        public decimal? MarketCap { get; set; }

        public Coin ToDomain() => new()
        {
            Id = Id,
            Symbol = Symbol,
            Name = Name,
            ImageUrl = Image,
            CurrentPrice = CurrentPrice ?? 0m,
            PriceChangePercent24h = PriceChangePercentage24h ?? 0m,
            MarketCap = MarketCap ?? 0m
        };
    }
}