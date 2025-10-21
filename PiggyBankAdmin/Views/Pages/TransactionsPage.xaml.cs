using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using System.Collections.Generic;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class TransactionsPage : Page
    {
        public TransactionsPage()
        {
            InitializeComponent();
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            // Тестовые данные
            var transactions = new List<Transaction>
            {
                new Transaction { Id = 1, UserName = "Администратор", Amount = 50000, Description = "Зарплата", Type = "income" },
                new Transaction { Id = 2, UserName = "Администратор", Amount = 3500, Description = "Продукты", Type = "expense" }
            };

            TransactionsGrid.ItemsSource = transactions;
        }

        private void RefreshTransactions_Click(object sender, RoutedEventArgs e)
        {
            LoadTransactions(); // УБРАЛ async
        }
    }
}