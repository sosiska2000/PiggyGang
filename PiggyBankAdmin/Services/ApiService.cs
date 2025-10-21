using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using PiggyBankAdmin.Models;

namespace PiggyBankAdmin.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7000/api";

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        // Пользователи
        public async Task<List<User>> GetUsersAsync()
        {
            await Task.Delay(500);
            return new List<User>
            {
                new User { Id = 1, Email = "test@example.com", Name = "Тестовый пользователь", CreatedAt = DateTime.Now, IsActive = true },
                new User { Id = 2, Email = "alex@mail.ru", Name = "Алексей Петров", CreatedAt = DateTime.Now.AddDays(-5), IsActive = true },
                new User { Id = 3, Email = "maria@yandex.ru", Name = "Мария Сидорова", CreatedAt = DateTime.Now.AddDays(-10), IsActive = false }
            };
        }

        // Категории
        public async Task<List<Category>> GetCategoriesAsync()
        {
            await Task.Delay(300);
            return new List<Category>
            {
                new Category { Id = 1, Name = "Зарплата", Type = "income", Icon = "💰", Color = "#4CAF50", IsActive = true },
                new Category { Id = 2, Name = "Продукты", Type = "expense", Icon = "🍎", Color = "#FF5722", IsActive = true },
                new Category { Id = 3, Name = "Транспорт", Type = "expense", Icon = "🚗", Color = "#2196F3", IsActive = true },
                new Category { Id = 4, Name = "Развлечения", Type = "expense", Icon = "🎬", Color = "#9C27B0", IsActive = true }
            };
        }

        // Транзакции
        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            await Task.Delay(400);
            return new List<Transaction>
            {
                new Transaction { Id = 1, UserId = 1, UserName = "Тестовый пользователь", CategoryId = 1, CategoryName = "Зарплата", Amount = 50000, Description = "Зарплата за октябрь", Date = DateTime.Now.AddDays(-2), Type = "income" },
                new Transaction { Id = 2, UserId = 1, UserName = "Тестовый пользователь", CategoryId = 2, CategoryName = "Продукты", Amount = 3500, Description = "Супермаркет", Date = DateTime.Now.AddDays(-1), Type = "expense" },
                new Transaction { Id = 3, UserId = 2, UserName = "Алексей Петров", CategoryId = 3, CategoryName = "Транспорт", Amount = 1500, Description = "Такси", Date = DateTime.Now, Type = "expense" }
            };
        }

        // Цели
        public async Task<List<Goal>> GetGoalsAsync()
        {
            await Task.Delay(300);
            return new List<Goal>
            {
                new Goal { Id = 1, UserId = 1, UserName = "Тестовый пользователь1", Name = "Новый телефон", TargetAmount = 50000, CurrentAmount = 15000, Deadline = DateTime.Now.AddMonths(3), IsCompleted = false },
                new Goal { Id = 2, UserId = 1, UserName = "Тестовый пользователь", Name = "Отпуск", TargetAmount = 100000, CurrentAmount = 45000, Deadline = DateTime.Now.AddMonths(6), IsCompleted = false },
                new Goal { Id = 3, UserId = 2, UserName = "Алексей Петров", Name = "Ноутбук", TargetAmount = 80000, CurrentAmount = 80000, Deadline = DateTime.Now.AddDays(-5), IsCompleted = true }
            };
        }

        // Статистика
        public async Task<Dictionary<string, decimal>> GetStatisticsAsync()
        {
            await Task.Delay(200);
            return new Dictionary<string, decimal>
            {
                { "total_users", 3 },
                { "total_transactions", 15 },
                { "total_income", 150000 },
                { "total_expenses", 75000 },
                { "active_goals", 5 }
            };
        }
    }
}