using CurrencyApp.Data;
using CurrencyApp.Models;

namespace CurrencyApp.Services
{
    internal class SqliteService
    {
        public List<Currency> Load()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.Currencies.ToList();
        }

        public void Save(List<Currency> currencies)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            db.Currencies.RemoveRange(db.Currencies);
            db.Currencies.AddRange(currencies);
            db.SaveChanges();
        }
    }
}
