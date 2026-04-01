using System.Windows;
using CurrencyApp.ViewModels;
using CurrencyApp.Views;

namespace CurrencyApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //DataContext = new MainViewModel();

            MainFrame.Navigate(new MainPage());
        }

        private void GoHome(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void GoAdd(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AddCurrencyPage());
        }
    }
}