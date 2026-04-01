using System.Windows.Controls;
using CurrencyApp.ViewModels;

namespace CurrencyApp.Views
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }
    }
}
