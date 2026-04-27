using SQLite;
using CryptoPortfolioProject.Models;

namespace CryptoPortfolioProject.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "portfolio.db3");
            _db = new SQLiteAsyncConnection(dbPath);

            _db.CreateTableAsync<PortfolioEntry>().GetAwaiter().GetResult();
        }

        public Task<List<PortfolioEntry>> GetAllAsync() =>
            _db.Table<PortfolioEntry>().ToListAsync();

        public Task AddAsync(PortfolioEntry entry) =>
            _db.InsertAsync(entry);

        public Task UpdateAsync(PortfolioEntry entry) =>
            _db.UpdateAsync(entry);

        public Task DeleteAsync(int id) =>
            _db.DeleteAsync<PortfolioEntry>(id);
    }
}