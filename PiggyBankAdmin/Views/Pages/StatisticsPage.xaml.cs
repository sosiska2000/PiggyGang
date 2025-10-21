using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Win32;
using System.Linq;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            // Тестовые данные
            var users = new List<User>
            {
                new User { Id = 1, Email = "test@test.ru", Name = "Тест", IsActive = true }
            };

            var transactions = new List<Transaction>
            {
                new Transaction { Id = 1, Amount = 50000, Type = "income" },
                new Transaction { Id = 2, Amount = 15000, Type = "expense" }
            };

            // Обновляем карточки статистики
            TotalUsersText.Text = users.Count.ToString();
            TotalTransactionsText.Text = transactions.Count.ToString();

            var totalIncome = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
            var totalExpenses = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);

            TotalIncomeText.Text = $"{totalIncome}₽";
            TotalExpensesText.Text = $"{totalExpenses}₽";
        }

        private void ExportUsers_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных будет реализован после подключения API");
        }

        private void ExportTransactions_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных будет реализован после подключения API");
        }

        private void ExportGoals_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных будет реализован после подключения API");
        }
    }
}