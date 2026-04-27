using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoPortfolioProject.Models;
using CryptoPortfolioProject.Services;

namespace CryptoPortfolioProject.ViewModels
{
    public partial class PortfolioViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly CoinGeckoService _coinService;

        [ObservableProperty]
        private ObservableCollection<PortfolioEntry> entries = [];

        [ObservableProperty]
        private decimal totalValue;

        [ObservableProperty]
        private bool isLoading;

        public PortfolioViewModel(DatabaseService db, CoinGeckoService coinService)
        {
            _db = db;
            _coinService = coinService;
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            IsLoading = true;

            if (_coinService.CoinList.Count == 0)
                await _coinService.LoadCoinsAsync();

            var list = await _db.GetAllAsync();

            foreach (var entry in list)
                entry.Coin = _coinService.CoinList.FirstOrDefault(c => c.Id == entry.CoinId);

            Entries = new ObservableCollection<PortfolioEntry>(list);
            TotalValue = Entries.Sum(e => e.CurrentValue);

            IsLoading = false;
        }

        [RelayCommand]
        public async Task RemoveEntryAsync(PortfolioEntry entry)
        {
            await _db.DeleteAsync(entry.Id);
            Entries.Remove(entry);
            TotalValue = Entries.Sum(e => e.CurrentValue);
        }

        public async Task UpdateAmountAsync(PortfolioEntry entry, decimal newAmount)
        {
            entry.Amount = newAmount;
            await _db.UpdateAsync(entry);

            var idx = Entries.IndexOf(entry);
            if (idx >= 0)
            {
                Entries.RemoveAt(idx);
                Entries.Insert(idx, entry);
            }

            TotalValue = Entries.Sum(e => e.CurrentValue);
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await _coinService.LoadCoinsAsync();
            await LoadAsync();
        }
    }
}