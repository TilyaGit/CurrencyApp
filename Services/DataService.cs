using CurrencyApp.Models;

namespace CurrencyApp.Services
{
    internal class DataService
    {
        public StorageType CurrentType { get; set; } = StorageType.Json;

        private readonly StorageService _json = new StorageService();
        private readonly SqliteService _sqlite = new SqliteService();

        public List<Currency> Load()
        {
            return CurrentType == StorageType.Json
                ? _json.Load()
                : _sqlite.Load();
        }

        public void Save(List<Currency> data)
        {
            if (CurrentType == StorageType.Json)
                _json.Save(data);
            else
                _sqlite.Save(data);

            if (CurrentType == StorageType.Json)
                _json.Save(data);
            else
                _sqlite.Save(data);
        }
    }
}
