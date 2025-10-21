using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Views.Pages;

namespace PiggyBankAdmin.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowUsers_Click(null, null); // Показываем пользователей по умолчанию
        }

        private void ShowUsers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new UsersPage());
        }

        private void ShowTransactions_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TransactionsPage());
        }

        private void ShowCategories_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CategoriesPage());
        }

        private void ShowGoals_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new GoalsPage());
        }

        private void ShowStatistics_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatisticsPage());
        }
    }
}