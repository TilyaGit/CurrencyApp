using Newtonsoft.Json;

namespace CurrencyApp.Models
{
    internal class ApiResponse
    {
        [JsonProperty("Valute")]
        public Dictionary<string, CurrencyApi> Valute { get; set; }
    }
}
