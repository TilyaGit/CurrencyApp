using System.Windows.Controls;
using CurrencyApp.ViewModels;

namespace CurrencyApp.Views
{
    public partial class AddCurrencyPage : Page
    {
        public AddCurrencyPage()
        {
            InitializeComponent();
            DataContext = new AddCurrencyViewModel();
        }
    }
}
