using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Services;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class CategoriesPage : Page
    {
        private readonly ApiService _apiService;

        public CategoriesPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadCategories(); // УБРАЛ await
        }

        private async void LoadCategories() // ИЗМЕНИЛ на async void
        {
            var categories = await _apiService.GetCategoriesAsync();
            CategoriesGrid.ItemsSource = categories;
        }

        private async void RefreshCategories_Click(object sender, RoutedEventArgs e)
        {
            await LoadCategories();
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления категории будет реализована позже",
                          "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var categoryId = (int)button.Tag;
            MessageBox.Show($"Редактирование категории ID: {categoryId}",
                          "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var categoryId = (int)button.Tag;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить категорию ID: {categoryId}?",
                                       "Подтверждение удаления",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show($"Категория ID: {categoryId} удалена",
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}