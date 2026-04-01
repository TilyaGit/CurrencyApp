using System.Net.Http;
using CurrencyApp.Models;
using Newtonsoft.Json;

namespace CurrencyApp.Services
{
    internal class ApiService
    {
        private static readonly HttpClient _client = new HttpClient();

        public async Task<List<Currency>> GetCurrenciesAsync()
        {
            try
            {
                var url = "https://www.cbr-xml-daily.ru/daily_json.js";
                var json = await _client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<ApiResponse>(json);

                return data.Valute.Values.Select(v => new Currency
                {
                    Id = v.ID,
                    CharCode = v.CharCode,
                    Name = v.Name,
                    Value = v.Value,
                    Previous = v.Previous,
                    IsCustom = false
                }).ToList();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Ошибка подключения к серверу валют", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception("Ошибка обработки данных от сервера", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Неизвестная ошибка при загрузке валют", ex);
            }
        }
    }
}
