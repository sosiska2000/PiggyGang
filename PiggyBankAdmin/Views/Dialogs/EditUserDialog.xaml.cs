using System.Windows;
using PiggyBankAdmin.Models;

namespace PiggyBankAdmin.Views.Dialogs
{
    public partial class EditUserDialog : Window
    {
        public User User { get; private set; }

        public EditUserDialog(User user = null)
        {
            InitializeComponent();

            if (user != null)
            {
                // Режим редактирования
                User = user;
                NameTextBox.Text = user.Name;
                EmailTextBox.Text = user.Email;
                IsActiveCheckBox.IsChecked = user.IsActive;
                Title = "Редактирование пользователя";
            }
            else
            {
                // Режим создания
                User = new User();
                Title = "Добавление пользователя";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            User.Name = NameTextBox.Text;
            User.Email = EmailTextBox.Text;
            User.IsActive = IsActiveCheckBox.IsChecked ?? false;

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