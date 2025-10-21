using System.Windows;
using System.Windows.Controls;
using PiggyBankAdmin.Models;
using System.Collections.Generic;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class GoalsPage : Page
    {
        public GoalsPage()
        {
            InitializeComponent();
            LoadGoals();
        }

        private void LoadGoals()
        {
            // Тестовые данные
            var goals = new List<Goal>
            {
                new Goal { Id = 1, UserName = "Администратор", Name = "Новый телефон", TargetAmount = 50000, CurrentAmount = 15000, IsCompleted = false },
                new Goal { Id = 2, UserName = "Тестовый пользователь", Name = "Ноутбук", TargetAmount = 80000, CurrentAmount = 80000, IsCompleted = true }
            };

            GoalsGrid.ItemsSource = goals;
        }

        private void CreateGoal_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция создания цели будет реализована позже");
        }

        private void RefreshGoals_Click(object sender, RoutedEventArgs e)
        {
            LoadGoals();
        }
    }
}