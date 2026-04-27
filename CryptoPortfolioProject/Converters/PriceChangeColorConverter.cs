using System.Globalization;

namespace CryptoPortfolioProject.Converters
{
    public class PriceChangeColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is decimal change)
                return change < 0
                    ? Color.FromArgb("#F05C6A")  // NegativeColor
                    : Color.FromArgb("#4CAF8A"); // PositiveColor

            return Color.FromArgb("#9090A8"); // OnSurfaceVariantColor
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}