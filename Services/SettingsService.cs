using System.IO;
using System.Text.Json;
using CurrencyApp.Models;

namespace CurrencyApp.Services
{
    internal class SettingsService
    {
        private readonly string file = "settings.json";

        public void SaveLastRun()
        {
            var data = new SettingsModel
            {
                LastRun = DateTime.Now.ToString("g")
            };

            var json = JsonSerializer.Serialize(data);
            File.WriteAllText(file, json);
        }

        public string LoadLastRun()
        {
            try
            {
                if (!File.Exists(file))
                    return "Первый запуск";

                var json = File.ReadAllText(file);
                var data = JsonSerializer.Deserialize<SettingsModel>(json);

                return data?.LastRun ?? "Нет данных";
            }
            catch
            {
                //SaveLastRun();
                return "Файл был повреждён или пуст";
            }
        }
    }
}
