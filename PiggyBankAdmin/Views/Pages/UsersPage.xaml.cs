using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Services;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class UsersPage : Page
    {
        private readonly ApiService _apiService;

        public UsersPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadUsers(); // УБРАЛ await
        }

        private async void LoadUsers() // ИЗМЕНИЛ на async void
        {
            var users = await _apiService.GetUsersAsync();
            UsersGrid.ItemsSource = users;
        }

        private async void RefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            await LoadUsers();
        }

        private void ExportUsers_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Экспорт данных будет реализован позже",
                          "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var userId = (int)button.Tag;
            MessageBox.Show($"Просмотр пользователя ID: {userId}",
                          "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BlockUser_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var userId = (int)button.Tag;

            var result = MessageBox.Show($"Вы уверены, что хотите заблокировать пользователя ID: {userId}?",
                                       "Подтверждение блокировки",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show($"Пользователь ID: {userId} заблокирован",
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}