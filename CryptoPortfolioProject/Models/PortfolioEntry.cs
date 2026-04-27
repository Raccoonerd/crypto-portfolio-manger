using SQLite;

namespace CryptoPortfolioProject.Models
{
    public class PortfolioEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string CoinId { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        [Ignore]
        public Coin? Coin { get; set; }

        [Ignore]
        public decimal CurrentValue => (Coin?.CurrentPrice ?? 0) * Amount;
    }
}