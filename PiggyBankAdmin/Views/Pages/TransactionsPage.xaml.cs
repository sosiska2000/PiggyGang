using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Services;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class TransactionsPage : Page
    {
        private readonly ApiService _apiService;

        public TransactionsPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadTransactions(); // УБРАЛ await
        }

        private async void LoadTransactions() // ИЗМЕНИЛ на async void
        {
            var transactions = await _apiService.GetTransactionsAsync();
            TransactionsGrid.ItemsSource = transactions;
        }

        private async void RefreshTransactions_Click(object sender, RoutedEventArgs e)
        {
            await LoadTransactions();
        }
    }
}