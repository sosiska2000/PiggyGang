using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using PiggyBankAdmin.Views.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using Microsoft.Win32;
using System;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class UsersPage : Page
    {
        private List<User> _users;
        private int _nextUserId = 3; // Начинаем с 3, т.к. уже есть 2 тестовых пользователя

        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            // Тестовые данные
            _users = new List<User>
            {
                new User { Id = 1, Email = "admin@test.ru", Name = "Администратор", IsActive = true },
                new User { Id = 2, Email = "user@test.ru", Name = "Тестовый пользователь", IsActive = true }
            };

            UsersGrid.ItemsSource = _users;
        }

        private void RefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditUserDialog();
            if (dialog.ShowDialog() == true)
            {
                // Добавляем нового пользователя
                dialog.User.Id = _nextUserId++;
                dialog.User.CreatedAt = System.DateTime.Now;
                _users.Add(dialog.User);
                RefreshGrid();

                MessageBox.Show($"Пользователь {dialog.User.Name} успешно добавлен!", "Успех");
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var userId = (int)button.Tag;
            var user = _users.FirstOrDefault(u => u.Id == userId);

            if (user != null)
            {
                var dialog = new EditUserDialog(user);
                if (dialog.ShowDialog() == true)
                {
                    // Обновляем пользователя
                    var index = _users.FindIndex(u => u.Id == userId);
                    if (index != -1)
                    {
                        _users[index] = dialog.User;
                        RefreshGrid();
                        MessageBox.Show("Пользователь успешно обновлен", "Успех");
                    }
                }
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var userId = (int)button.Tag;
            var user = _users.FirstOrDefault(u => u.Id == userId);

            if (user != null)
            {
                // ЗАЩИТА ГЛАВНОГО АДМИНА - нельзя удалить пользователя с ID = 1
                if (user.Id == 1)
                {
                    MessageBox.Show("Нельзя удалить главного администратора системы!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Нельзя удалить самого себя
                if (App.CurrentUser != null && App.CurrentUser.Id == userId)
                {
                    MessageBox.Show("Вы не можете удалить свою собственную учетную запись!", "Ошибка");
                    return;
                }

                var result = MessageBox.Show($"Удалить пользователя {user.Name}?\nEmail: {user.Email}",
                                           "Подтверждение удаления",
                                           MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _users.RemoveAll(u => u.Id == userId);
                    RefreshGrid();
                    MessageBox.Show("Пользователь успешно удален", "Успех");
                }
            }
        }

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
                    // Заголовок
                    csv.AppendLine("ID;Email;Имя;Дата регистрации;Активен");

                    // Данные
                    foreach (var user in _users)
                    {
                        csv.AppendLine($"{user.Id};{user.Email};{user.Name};{user.CreatedAt:yyyy-MM-dd};{user.IsActive}");
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Данные экспортированы в файл: {saveDialog.FileName}", "Экспорт завершен");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
            }
        }

        private void RefreshGrid()
        {
            UsersGrid.ItemsSource = null;
            UsersGrid.ItemsSource = _users;
        }
    }
}