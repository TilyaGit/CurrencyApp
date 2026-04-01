using System.IO;
using CurrencyApp.Models;
using Newtonsoft.Json;

namespace CurrencyApp.Services
{
    internal class StorageService
    {
        private readonly string filePath = "currencies.json";

        public void Save(List<Currency> currencies)
        {
            var json = JsonConvert.SerializeObject(currencies, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public List<Currency> Load()
        {
            if (!File.Exists(filePath))
                return new List<Currency>();

            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Currency>>(json);
        }
    }
}
