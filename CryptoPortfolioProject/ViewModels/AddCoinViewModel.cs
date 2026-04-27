using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoPortfolioProject.Models;
using CryptoPortfolioProject.Services;

namespace CryptoPortfolioProject.ViewModels
{
    public partial class AddCoinViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly CoinGeckoService _coinService;

        [ObservableProperty]
        private ObservableCollection<Coin> searchResults = [];

        [ObservableProperty]
        private string searchQuery = string.Empty;

        [ObservableProperty]
        private Coin? selectedCoin;

        [ObservableProperty]
        private string amountText = string.Empty;

        [ObservableProperty]
        private bool isSearchResultsVisible;

        [ObservableProperty]
        private bool isCoinSelected;

        public AddCoinViewModel(DatabaseService db, CoinGeckoService coinService)
        {
            _db = db;
            _coinService = coinService;
        }

        private bool _selectingCoin;

        partial void OnSearchQueryChanged(string value)
        {
            if (_selectingCoin) return;

            var results = _coinService.Search(value);
            SearchResults = new ObservableCollection<Coin>(results);
            IsSearchResultsVisible = results.Count > 0;
            SelectedCoin = null;
            IsCoinSelected = false;
        }

        [RelayCommand]
        public void SelectCoin(Coin coin)
        {
            _selectingCoin = true;
            SelectedCoin = coin;
            IsCoinSelected = true;
            IsSearchResultsVisible = false;
            SearchQuery = $"{coin.Name} ({coin.Symbol.ToUpperInvariant()})";
            _selectingCoin = false;
        }

        [RelayCommand]
        public async Task<bool> AddToPortfolioAsync()
        {
            if (SelectedCoin is null) return false;
            if (!decimal.TryParse(AmountText.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var amount) || amount <= 0)
                return false;

            var entries = await _db.GetAllAsync();
            var existing = entries.FirstOrDefault(e => e.CoinId == SelectedCoin.Id);

            if (existing is not null)
            {
                existing.Amount += amount;
                await _db.UpdateAsync(existing);
            }
            else
            {
                await _db.AddAsync(new PortfolioEntry
                {
                    CoinId = SelectedCoin.Id,
                    Amount = amount
                });
            }

            return true;
        }
    }
}