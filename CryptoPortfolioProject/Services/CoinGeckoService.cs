using CryptoPortfolioProject.DTOs;
using CryptoPortfolioProject.Models;
using System.Net.Http.Json;
using static Android.Graphics.Paint;

namespace CryptoPortfolioProject.Services
{
    public class CoinGeckoService
    {
        private readonly HttpClient _httpClient = new();
        public List<Coin> CoinList { get; private set; } = [];

        public async Task LoadCoinsAsync()
        {
            try
            {
                if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
                    _httpClient.DefaultRequestHeaders.Add("User-Agent", "CryptoPortfolioProject");

                var url = "https://api.coingecko.com/api/v3/coins/markets" +
                          "?vs_currency=usd&order=market_cap_desc&per_page=250&page=1";

                var dtos = await _httpClient.GetFromJsonAsync<List<CoinGeckoDto>>(url);
                CoinList = dtos?.Select(d => d.ToDomain()).ToList() ?? [];
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading coins: {ex.Message}");
            }
        }

        public List<Coin> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return [];
            var q = query.Trim().ToLowerInvariant();
            return CoinList
                .Where(c => c.Name.ToLowerInvariant().Contains(q) ||
                            c.Symbol.ToLowerInvariant().Contains(q))
                .Take(20)
                .ToList();
        }
    }
}