using DzenMoney.Core.Models;

namespace DzenMoney.Core.Services;

public class MockZenMoneyService : IZenMoneyService
{
    public bool IsAuthenticated => true;

    private static readonly Random Rng = new(42);

    private static readonly (bool isIncome, decimal amount, string? tag, string comment, string? payee, string account)[] Templates =
    [
        (false, 0, "еда", "Пятёрочка", "Пятёрочка", "Т-Банк *4521"),
        (false, 0, "еда", "Вкусвилл", "Вкусвилл", "Т-Банк *4521"),
        (false, 0, "еда", "Яндекс Еда", "Яндекс Еда", "Т-Банк *4521"),
        (false, 0, "еда", "Самокат", "Самокат", "Т-Банк *4521"),
        (false, 0, "еда", "KFC", "KFC", "Т-Банк *4521"),
        (false, 0, "еда", "Магнит", "Магнит", "Т-Банк *4521"),
        (false, 0, "транспорт", "Яндекс Такси", "Яндекс Такси", "Т-Банк *4521"),
        (false, 0, "транспорт", "Метро", "Метро", "Наличные"),
        (false, 0, "транспорт", "Бензин АЗС", "АЗС Лукойл", "Т-Банк *4521"),
        (false, 0, "жкх", "Коммунальные платежи", null, "Т-Банк *4521"),
        (false, 0, "жкх", "Интернет Ростелеком", "Ростелеком", "Т-Банк *4521"),
        (false, 0, "развлечения", "Netflix", "Netflix", "Т-Банк *4521"),
        (false, 0, "развлечения", "Spotify", "Spotify", "Т-Банк *4521"),
        (false, 0, "развлечения", "Кинотеатр Синема", "Формула Кино", "Т-Банк *4521"),
        (false, 0, "здоровье", "Аптека 36.6", "Аптека 36.6", "Т-Банк *4521"),
        (false, 0, "здоровье", "Фитнес клуб", "World Class", "Т-Банк *4521"),
        (false, 0, "покупки", "Wildberries", "Wildberries", "Т-Банк *4521"),
        (false, 0, "покупки", "Ozon", "Ozon", "Т-Банк *4521"),
        (true, 0, "зарплата", "Зарплата", null, "Т-Банк *4521"),
        (true, 0, "фриланс", "Проект по дизайну", null, "Т-Банк *4521"),
    ];

    private static readonly decimal[] ExpenseAmounts = [
        890, 1230, 450, 670, 380, 1100, 750, 320, 1800, 4500,
        590, 890, 299, 649, 450, 2900, 3400, 1200, 180, 560
    ];

    public async Task<IReadOnlyList<Transaction>> GetTransactionsAsync(
        DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        await Task.Delay(400, ct);
        var transactions = new List<Transaction>();
        var current = from;

        while (current <= to)
        {
            var count = Rng.Next(1, 5);
            for (var i = 0; i < count; i++)
            {
                var template = Templates[Rng.Next(Templates.Length)];
                var amount = template.isIncome
                    ? (current.Day == 1 || current.Day == 15 ? 85000m : Rng.Next(3000, 15000))
                    : ExpenseAmounts[Rng.Next(ExpenseAmounts.Length)] + Rng.Next(-50, 150);

                var (category, emoji, label) = TransactionClassifier.Classify(
                    template.isIncome, template.tag, template.comment, template.payee);

                transactions.Add(new Transaction(
                    Id: Guid.NewGuid().ToString(),
                    Date: current.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.FromHours(Rng.Next(8, 22)))),
                    Amount: amount,
                    IsIncome: template.isIncome,
                    Currency: "RUB",
                    Category: category,
                    CategoryEmoji: emoji,
                    CategoryLabel: label,
                    Comment: template.comment,
                    Payee: template.payee,
                    AccountName: template.account
                ));
            }
            current = current.AddDays(1);
        }

        return transactions.OrderByDescending(t => t.Date).ToList();
    }

    public async Task<IReadOnlyList<Account>> GetAccountsAsync(CancellationToken ct = default)
    {
        await Task.Delay(200, ct);
        return
        [
            new Account("1", "Т-Банк *4521", 47_320.50m, "RUB", "Дебетовая"),
            new Account("2", "Сбер *8834", 12_100.00m, "RUB", "Дебетовая"),
            new Account("3", "Наличные", 5_000.00m, "RUB", "Наличные"),
        ];
    }

    public async Task<MonthlySummary> GetMonthlySummaryAsync(int year, int month, CancellationToken ct = default)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var transactions = await GetTransactionsAsync(from, to, ct);

        var income = transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
        var expenses = transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);

        var byCategory = transactions
            .Where(t => !t.IsIncome)
            .GroupBy(t => t.Category)
            .Select(g => new CategorySummary(
                g.Key, g.First().CategoryEmoji, g.First().CategoryLabel,
                g.Sum(t => t.Amount), g.Count()))
            .OrderByDescending(c => c.Amount)
            .ToList();

        return new MonthlySummary(year, month, income, expenses, byCategory);
    }
}

