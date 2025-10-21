using System;
using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace PiggyBankAdmin.Views
{
    public partial class LoginWindow : Window
    {
        private List<User> _users;

        public LoginWindow()
        {
            InitializeComponent();
            InitializeTestUsers();
        }

        private void InitializeTestUsers()
        {
            // Тестовые пользователи (в реальном приложении - из базы данных)
            _users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Email = "admin@piggybank.ru",
                    Name = "Главный администратор",
                    PasswordHash = HashPassword("admin123"), // пароль: admin123
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                    IsAdmin = true
                }
            };
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailTextBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите email и пароль");
                return;
            }

            try
            {
                var user = AuthenticateUser(email, password);

                if (user != null)
                {
                    if (!user.IsActive)
                    {
                        ShowError("Учетная запись заблокирована");
                        return;
                    }

                    if (!user.IsAdmin)
                    {
                        ShowError("Доступ разрешен только администраторам");
                        return;
                    }

                    // Сохраняем текущего пользователя в App
                    App.CurrentUser = user;

                    // Открываем главное окно
                    var mainWindow = new MainWindow();
                    mainWindow.Show();

                    this.Close();
                }
                else
                {
                    ShowError("Неверный email или пароль");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка авторизации: {ex.Message}");
            }
        }

        private void RegisterLink_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            if (registerWindow.ShowDialog() == true)
            {
                // Добавляем нового пользователя в список
                registerWindow.NewUser.Id = _users.Count + 1;
                _users.Add(registerWindow.NewUser);

                MessageBox.Show($"Администратор {registerWindow.NewUser.Name} успешно зарегистрирован!",
                              "Успешная регистрация",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                // Автоматически заполняем форму логина
                EmailTextBox.Text = registerWindow.NewUser.Email;
            }
        }

        private User AuthenticateUser(string email, string password)
        {
            var passwordHash = HashPassword(password);
            return _users.FirstOrDefault(u =>
                u.Email == email &&
                u.PasswordHash == passwordHash);
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}