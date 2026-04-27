using CryptoPortfolioProject.ViewModels;

namespace CryptoPortfolioProject
{
    public partial class AddCoinPage : ContentPage
    {
        private readonly AddCoinViewModel _vm;

        public AddCoinPage(AddCoinViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = vm;
        }

        private async void OnCancelTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private async void OnAddTapped(object sender, EventArgs e)
        {

            var success = await _vm.AddToPortfolioAsync();
            if (success)
                await Shell.Current.GoToAsync("..");
            else
                await DisplayAlertAsync("Błąd", "Wybierz coin i podaj prawidłową ilość.", "OK");
        }
    }
}