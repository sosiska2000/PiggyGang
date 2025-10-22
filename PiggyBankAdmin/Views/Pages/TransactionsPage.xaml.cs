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
    public partial class TransactionsPage : Page
    {
        private List<Transaction> _transactions;
        private List<Transaction> _allTransactions;

        public TransactionsPage()
        {
            InitializeComponent();
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            // Тестовые данные с пользователями
            _allTransactions = new List<Transaction>
            {
                new Transaction {
                    Id = 1,
                    UserId = 1,
                    UserName = "Администратор",
                    Amount = 50000,
                    Description = "Зарплата за октябрь",
                    Type = "income",
                    Date = System.DateTime.Now.AddDays(-2)
                },
                new Transaction {
                    Id = 2,
                    UserId = 1,
                    UserName = "Администратор",
                    Amount = 3500,
                    Description = "Продукты в супермаркете",
                    Type = "expense",
                    Date = System.DateTime.Now.AddDays(-1)
                },
                new Transaction {
                    Id = 3,
                    UserId = 2,
                    UserName = "Тестовый пользователь",
                    Amount = 1500,
                    Description = "Бензин",
                    Type = "expense",
                    Date = System.DateTime.Now
                },
                new Transaction {
                    Id = 4,
                    UserId = 1,
                    UserName = "Администратор",
                    Amount = 10000,
                    Description = "Фриланс проект",
                    Type = "income",
                    Date = System.DateTime.Now.AddDays(-5)
                },
                new Transaction {
                    Id = 5,
                    UserId = 2,
                    UserName = "Тестовый пользователь",
                    Amount = 2000,
                    Description = "Кафе с друзьями",
                    Type = "expense",
                    Date = System.DateTime.Now.AddDays(-3)
                },
                new Transaction {
                    Id = 6,
                    UserId = 1,
                    UserName = "Администратор",
                    Amount = 25000,
                    Description = "Аванс",
                    Type = "income",
                    Date = System.DateTime.Now.AddDays(-7)
                },
                new Transaction {
                    Id = 7,
                    UserId = 2,
                    UserName = "Тестовый пользователь",
                    Amount = 5000,
                    Description = "Одежда",
                    Type = "expense",
                    Date = System.DateTime.Now.AddDays(-4)
                }
            };

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var selectedFilter = (FilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            switch (selectedFilter)
            {
                case "Доходы":
                    _transactions = _allTransactions.Where(t => t.Type == "income").ToList();
                    break;
                case "Расходы":
                    _transactions = _allTransactions.Where(t => t.Type == "expense").ToList();
                    break;
                default:
                    _transactions = _allTransactions.ToList();
                    break;
            }

            TransactionsGrid.ItemsSource = _transactions;
        }

        private void RefreshTransactions_Click(object sender, RoutedEventArgs e)
        {
            LoadTransactions();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ExportTransactions_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"transactions_export_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("ID;ID пользователя;Пользователь;Сумма;Описание;Тип;Дата");

                    foreach (var transaction in _transactions)
                    {
                        csv.AppendLine($"{transaction.Id};{transaction.UserId};{transaction.UserName};" +
                                     $"{transaction.Amount};\"{transaction.Description}\";{transaction.Type};" +
                                     $"{transaction.Date:yyyy-MM-dd HH:mm:ss}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Данные экспортированы в файл: {saveDialog.FileName}", "Экспорт завершен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}