using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using PiggyBankAdmin.Views.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class GoalsPage : Page
    {
        private List<Goal> _goals;
        private List<User> _users;
        private int _nextGoalId = 3;

        public GoalsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Тестовые пользователи
            _users = new List<User>
            {
                new User { Id = 1, Email = "admin@test.ru", Name = "Администратор", IsActive = true },
                new User { Id = 2, Email = "user@test.ru", Name = "Тестовый пользователь", IsActive = true }
            };

            // Тестовые цели
            _goals = new List<Goal>
            {
                new Goal { Id = 1, UserId = 1, UserName = "Администратор", Name = "Новый телефон",
                          TargetAmount = 50000, CurrentAmount = 15000, IsCompleted = false,
                          Deadline = System.DateTime.Now.AddMonths(3) },
                new Goal { Id = 2, UserId = 2, UserName = "Тестовый пользователь", Name = "Ноутбук",
                          TargetAmount = 80000, CurrentAmount = 80000, IsCompleted = true,
                          Deadline = System.DateTime.Now.AddDays(-5) }
            };

            GoalsGrid.ItemsSource = _goals;
        }

        private void CreateGoal_Click(object sender, RoutedEventArgs e)
        {
            if (_users == null || _users.Count == 0)
            {
                MessageBox.Show("Нет пользователей для создания цели");
                return;
            }

            var dialog = new CreateGoalDialog(_users);
            if (dialog.ShowDialog() == true)
            {
                // Добавляем новую цель
                dialog.Goal.Id = _nextGoalId++;
                _goals.Add(dialog.Goal);
                RefreshGrid();

                MessageBox.Show($"Цель '{dialog.Goal.Name}' успешно создана!", "Успех");
            }
        }

        private void RefreshGoals_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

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
                    // Заголовок
                    csv.AppendLine("ID;ID пользователя;Пользователь;Название цели;Целевая сумма;Текущая сумма;Прогресс %;Дедлайн;Выполнена");

                    // Данные
                    foreach (var goal in _goals)
                    {
                        var progress = goal.TargetAmount > 0 ? (goal.CurrentAmount / goal.TargetAmount) * 100 : 0;
                        csv.AppendLine($"{goal.Id};{goal.UserId};{goal.UserName};{goal.Name};" +
                                     $"{goal.TargetAmount};{goal.CurrentAmount};{progress:F1};" +
                                     $"{goal.Deadline:yyyy-MM-dd};{goal.IsCompleted}");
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

        private void RefreshGrid()
        {
            GoalsGrid.ItemsSource = null;
            GoalsGrid.ItemsSource = _goals;
        }
    }
}