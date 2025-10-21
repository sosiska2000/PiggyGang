using System.Windows.Controls;
using PiggyBankAdmin.Services;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class GoalsPage : Page
    {
        private readonly ApiService _apiService;

        public GoalsPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadGoals(); // УБРАЛ await
        }

        private async void LoadGoals() // ИЗМЕНИЛ на async void
        {
            var goals = await _apiService.GetGoalsAsync();
            GoalsGrid.ItemsSource = goals;
        }
    }
}