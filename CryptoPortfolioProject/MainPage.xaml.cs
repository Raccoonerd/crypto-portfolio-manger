using CryptoPortfolioProject;

namespace CryptoPortfolioProject
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAddCoinTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushModalAsync(new AddCoinPage());
        }
    }
}
