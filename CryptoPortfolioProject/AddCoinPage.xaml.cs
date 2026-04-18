namespace CryptoPortfolioProject;

public partial class AddCoinPage : ContentPage
{
    public AddCoinPage()
    {
        InitializeComponent();
    }

    private async void OnCancelTapped(object sender, TappedEventArgs e)
	{
		await Navigation.PopModalAsync();
	}

}