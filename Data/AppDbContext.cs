using CurrencyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyApp.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Currency> Currencies { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=currencies.db");
    }
}
