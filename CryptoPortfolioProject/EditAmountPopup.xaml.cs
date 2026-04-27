using CommunityToolkit.Maui.Views;
using CryptoPortfolioProject.Models;

namespace CryptoPortfolioProject.Views
{
    public partial class EditAmountPopup : Popup
    {
        private readonly PortfolioEntry _entry;
        private bool _isUpdatingAmount;
        private bool _isUpdatingUsd;
        private decimal _currentAmount;

        public TaskCompletionSource<decimal?> ResultTask { get; } = new();

        public EditAmountPopup(PortfolioEntry entry)
        {
            InitializeComponent();
            _entry = entry;

            var screenWidth = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
            WidthRequest = screenWidth;

            var coin = entry.Coin!;
            var symbol = coin.Symbol.ToUpperInvariant();

            _currentAmount = entry.Amount;

            CoinNameLabel.Text = coin.Name;
            SymbolLabel.Text = symbol;
            CurrentHoldingsLabel.Text = $"{entry.Amount:G} {symbol}";
            CurrentValueLabel.Text = $"${entry.CurrentValue:N2}";

            AmountEntry.Text = entry.Amount.ToString("G");
            UsdEntry.Text = entry.CurrentValue.ToString("N2");
        }

        private void OnAmountEntryChanged(object? sender, TextChangedEventArgs e)
        {
            if (_isUpdatingUsd) return;
            _isUpdatingAmount = true;

            if (decimal.TryParse(e.NewTextValue?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var amount))
            {
                _currentAmount = amount;
                UsdEntry.Text = (amount * (_entry.Coin?.CurrentPrice ?? 0)).ToString("N2");
            }
            else
            {
                _currentAmount = 0;
                UsdEntry.Text = string.Empty;
            }

            _isUpdatingAmount = false;
        }

        private void OnUsdEntryChanged(object? sender, TextChangedEventArgs e)
        {
            if (_isUpdatingAmount) return;
            _isUpdatingUsd = true;

            var price = _entry.Coin?.CurrentPrice ?? 0;
            if (price > 0 && decimal.TryParse(e.NewTextValue?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var usd))
            {
                _currentAmount = usd / price;
                AmountEntry.Text = _currentAmount.ToString("G");
            }
            else
            {
                _currentAmount = 0;
                AmountEntry.Text = string.Empty;
            }

            _isUpdatingUsd = false;
        }

        private async void OnCancelTapped(object? sender, EventArgs e)
        {
            ResultTask.TrySetResult(null);
            await CloseAsync();
        }

        private async void OnSaveTapped(object? sender, EventArgs e)
        {
            ResultTask.TrySetResult(_currentAmount > 0 ? _currentAmount : null);
            await CloseAsync();
        }
    }
}