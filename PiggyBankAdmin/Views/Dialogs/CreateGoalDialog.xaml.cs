using System;
using System.Windows;
using PiggyBankAdmin.Models;
using System.Collections.Generic;

namespace PiggyBankAdmin.Views.Dialogs
{
    public partial class CreateGoalDialog : Window
    {
        public Goal Goal { get; private set; }

        public CreateGoalDialog(List<User> users)
        {
            InitializeComponent();
            Goal = new Goal();
            UserComboBox.ItemsSource = users;

            // Устанавливаем дедлайн на 1 месяц вперед по умолчанию
            DeadlineDatePicker.SelectedDate = DateTime.Now.AddMonths(1);
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserComboBox.SelectedItem == null || string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(TargetAmountTextBox.Text) || DeadlineDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!decimal.TryParse(TargetAmountTextBox.Text, out decimal targetAmount) || targetAmount <= 0)
            {
                MessageBox.Show("Введите корректную сумму");
                return;
            }

            var selectedUser = (User)UserComboBox.SelectedItem;

            Goal.UserId = selectedUser.Id;
            Goal.UserName = selectedUser.Name;
            Goal.Name = NameTextBox.Text;
            Goal.TargetAmount = targetAmount;
            Goal.CurrentAmount = 0;
            Goal.Deadline = DeadlineDatePicker.SelectedDate.Value;
            Goal.IsCompleted = false;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}