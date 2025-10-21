using System.Windows.Controls;
using PiggyBankAdmin.Services;
using System.Linq;
using System.Collections.Generic;

namespace PiggyBankAdmin.Views.Pages
{
    public partial class StatisticsPage : Page
    {
        private readonly ApiService _apiService;

        public StatisticsPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadStatistics(); // УБРАЛ await
        }

        private async void LoadStatistics() // ИЗМЕНИЛ на async void
        {
            var stats = await _apiService.GetStatisticsAsync();

            // Преобразуем для отображения
            var displayStats = new List<object>();
            foreach (var s in stats)
            {
                displayStats.Add(new
                {
                    Key = GetDisplayName(s.Key),
                    Value = FormatValue(s.Key, s.Value)
                });
            }

            StatisticsItems.ItemsSource = displayStats;
        }

        private string GetDisplayName(string key)
        {
            switch (key)
            {
                case "total_users": return "Пользователей";
                case "total_transactions": return "Транзакций";
                case "total_income": return "Общий доход";
                case "total_expenses": return "Общие расходы";
                case "active_goals": return "Активных целей";
                default: return key;
            }
        }

        private string FormatValue(string key, decimal value)
        {
            switch (key)
            {
                case "total_income":
                case "total_expenses":
                    return $"{value}₽";
                default:
                    return value.ToString();
            }
        }
    }
}