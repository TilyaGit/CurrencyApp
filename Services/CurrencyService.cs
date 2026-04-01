using System.Collections.ObjectModel;
using CurrencyApp.Models;

namespace CurrencyApp.Services
{
    internal class CurrencyService
    {
        private static CurrencyService _instance;
        public static CurrencyService Instance => _instance ??= new CurrencyService();

        public ObservableCollection<Currency> Currencies { get; set; }

        private readonly StorageService _storage = new StorageService();

        private CurrencyService()
        {
            var data = _storage.Load();
            Currencies = new ObservableCollection<Currency>(data);
        }

        public void Save()
        {
            _storage.Save(Currencies.ToList());
        }
    }
}
