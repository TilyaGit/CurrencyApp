using System.Windows;
using CurrencyApp.Commands;
using CurrencyApp.Models;
using CurrencyApp.Services;

namespace CurrencyApp.ViewModels
{
    internal class AddCurrencyViewModel : BaseViewModel
    {
        private readonly CurrencyService _currencyService = CurrencyService.Instance;

        public string CharCode { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }

        public RelayCommand AddCommand { get; }

        public AddCurrencyViewModel()
        {
            AddCommand = new RelayCommand(Add);
        }

        private void Add(object obj)
        {
            _currencyService.Currencies.Add(new Currency
            {
                Id = Guid.NewGuid().ToString(),
                CharCode = CharCode,
                Name = Name,
                Value = Value,
                Previous = Value,
                IsCustom = true
            });

            _currencyService.Save();

            MessageBox.Show("Добавлено!");
        }
    }
}
