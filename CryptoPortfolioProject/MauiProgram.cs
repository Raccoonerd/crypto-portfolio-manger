using CommunityToolkit.Maui;
using CryptoPortfolioProject.Services;
using CryptoPortfolioProject.ViewModels;
using CryptoPortfolioProject.Views;
using Microsoft.Extensions.Logging;

namespace CryptoPortfolioProject
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<CoinGeckoService>();

            builder.Services.AddTransient<PortfolioViewModel>();
            builder.Services.AddTransient<AddCoinViewModel>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddCoinPage>();
            builder.Services.AddTransient<EditAmountPopup>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}