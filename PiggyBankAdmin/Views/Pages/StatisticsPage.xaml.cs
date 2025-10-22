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
        private List<User> _users;
        private List<Transaction> _transactions;
        private List<Goal> _goals;

        public StatisticsPage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            // Загружаем актуальные данные
            _users = GetUsers();
            _transactions = GetTransactions();
            _goals = GetGoals();

            // Обновляем карточки статистики
            TotalUsersText.Text = _users.Count.ToString();
            TotalTransactionsText.Text = _transactions.Count.ToString();

            var totalIncome = _transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
            var totalExpenses = _transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);

            TotalIncomeText.Text = $"{totalIncome}₽";
            TotalExpensesText.Text = $"{totalExpenses}₽";
        }

        // Методы для получения данных (в реальном приложении - из API)
        private List<User> GetUsers()
        {
            return new List<User>
            {
                new User { Id = 1, Email = "admin@test.ru", Name = "Администратор", IsActive = true },
                new User { Id = 2, Email = "user@test.ru", Name = "Тестовый пользователь", IsActive = true }
            };
        }

        private List<Transaction> GetTransactions()
        {
            return new List<Transaction>
            {
                new Transaction { Id = 1, Amount = 50000, Type = "income" },
                new Transaction { Id = 2, Amount = 15000, Type = "expense" },
                new Transaction { Id = 3, Amount = 30000, Type = "income" },
                new Transaction { Id = 4, Amount = 5000, Type = "expense" }
            };
        }

        private List<Goal> GetGoals()
        {
            return new List<Goal>
            {
                new Goal { Id = 1, Name = "Новый телефон", TargetAmount = 50000, CurrentAmount = 15000 },
                new Goal { Id = 2, Name = "Ноутбук", TargetAmount = 80000, CurrentAmount = 80000, IsCompleted = true }
            };
        }

        // ЭКСПОРТ ПОЛЬЗОВАТЕЛЕЙ
        private void ExportUsers_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"users_export_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("ID;Email;Имя;Активен");

                    foreach (var user in _users)
                    {
                        csv.AppendLine($"{user.Id};{user.Email};{user.Name};{user.IsActive}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Данные пользователей экспортированы!\nФайл: {saveDialog.FileName}", "Экспорт завершен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }

        // ЭКСПОРТ ТРАНЗАКЦИЙ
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
                    csv.AppendLine("ID;Сумма;Тип");

                    foreach (var transaction in _transactions)
                    {
                        csv.AppendLine($"{transaction.Id};{transaction.Amount};{transaction.Type}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Данные транзакций экспортированы!\nФайл: {saveDialog.FileName}", "Экспорт завершен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }

        // ЭКСПОРТ ЦЕЛЕЙ
        private void ExportGoals_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"goals_export_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var csv = new StringBuilder();
                    csv.AppendLine("ID;Название;Целевая сумма;Текущая сумма;Прогресс %;Выполнена");

                    foreach (var goal in _goals)
                    {
                        var progress = goal.TargetAmount > 0 ? (goal.CurrentAmount / goal.TargetAmount) * 100 : 0;
                        csv.AppendLine($"{goal.Id};{goal.Name};{goal.TargetAmount};{goal.CurrentAmount};{progress:F1}%;{goal.IsCompleted}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Данные целей экспортированы!\nФайл: {saveDialog.FileName}", "Экспорт завершен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}