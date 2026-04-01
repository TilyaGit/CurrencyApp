namespace CurrencyApp.Models
{
    internal class CurrencyApi
    {
        public string ID { get; set; }
        public string CharCode { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public decimal Previous { get; set; }
    }
}
