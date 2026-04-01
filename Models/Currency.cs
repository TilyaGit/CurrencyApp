namespace CurrencyApp.Models
{
    internal class Currency
    {
        public string Id { get; set; }
        public string CharCode { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public decimal Previous { get; set; }
        public bool IsCustom { get; set; }
    }
}
