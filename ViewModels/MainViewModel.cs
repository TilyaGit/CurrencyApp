using System.Collections.ObjectModel;
using CurrencyApp.Commands;
using CurrencyApp.Models;
using CurrencyApp.Services;

namespace CurrencyApp.ViewModels
{
    internal class MainViewModel : BaseViewModel
    {
        private readonly ApiService _api = new ApiService();
        private readonly SettingsService _settings = new SettingsService();
        private readonly CurrencyService _currencyService = CurrencyService.Instance; 
        private readonly DataService _dataService = new DataService();
        //public List<StorageType> StorageTypes { get; } = Enum.GetValues(typeof(StorageType)).Cast<StorageType>().ToList();
        public ObservableCollection<Currency> Currencies => _currencyService.Currencies;

        private string _lastRun;
        public string LastRun
        {
            get => _lastRun;
            set
            {
                _lastRun = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand LoadCommand { get; }
        public RelayCommand RefreshCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public MainViewModel()
        {
            LoadCommand = new RelayCommand(async _ => await Load());
            RefreshCommand = new RelayCommand(async _ => await Refresh());
            DeleteCommand = new RelayCommand(Delete);

            LastRun = _settings.LoadLastRun();
            _lastRun = _lastRun == "Первый запуск"
                ? "Добро пожаловать! Это ваш первый запуск"
                : $"Вы заходили: {_lastRun}";
            _settings.SaveLastRun();

            //SelectedStorage = _dataService.CurrentType;
        }

        private async Task Load()
        {
            var data = await _api.GetCurrenciesAsync();

            _currencyService.Currencies.Clear();
            foreach (var item in data)
                _currencyService.Currencies.Add(item);

            _currencyService.Save();
        }

        private async Task Refresh()
        {
            var apiData = await _api.GetCurrenciesAsync();
            var custom = Currencies.Where(x => x.IsCustom).ToList();

            _currencyService.Currencies.Clear();

            foreach (var item in apiData.Concat(custom))
                _currencyService.Currencies.Add(item);

            _currencyService.Save();
        }

        private void Delete(object obj)
        {
            if (obj is Currency currency)
            {
                _currencyService.Currencies.Remove(currency);
                _currencyService.Save();
            }
        }

        //public StorageType SelectedStorage
        //{
        //    get => _dataService.CurrentType;
        //    set
        //    {
        //        _dataService.CurrentType = value;
        //        OnPropertyChanged();

        //        LoadCommand.Execute(null);
        //    }
        //}
    }
}
