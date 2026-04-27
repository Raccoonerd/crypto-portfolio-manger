using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using CryptoPortfolioProject.Models;
using CryptoPortfolioProject.ViewModels;
using CryptoPortfolioProject.Views;

namespace CryptoPortfolioProject
{
    public partial class MainPage : ContentPage
    {
        private readonly PortfolioViewModel _vm;

        public MainPage(PortfolioViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadAsync();
        }

        private async void OnAddCoinTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddCoinPage));
        }

        private async void OnEditSwipeInvoked(object? sender, EventArgs e)
        {
            if (sender is SwipeItem swipeItem &&
                swipeItem.BindingContext is PortfolioEntry entry)
            {
                var popup = new EditAmountPopup(entry);
                this.ShowPopup(popup);

                var newAmount = await popup.ResultTask.Task;

                if (newAmount.HasValue && newAmount.Value > 0)
                    await _vm.UpdateAmountAsync(entry, newAmount.Value);
            }
        }
    }
}