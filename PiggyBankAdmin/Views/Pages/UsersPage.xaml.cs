using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using System.Collections.Generic;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            // Тестовые данные
            var users = new List<User>
            {
                new User { Id = 1, Email = "admin@test.ru", Name = "Администратор", IsActive = true },
                new User { Id = 2, Email = "user@test.ru", Name = "Тестовый пользователь", IsActive = true }
            };

            UsersGrid.ItemsSource = users;
        }

        private void RefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления пользователя будет реализована позже");
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования пользователя будет реализована позже");
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция удаления пользователя будет реализована позже");
        }
    }
}