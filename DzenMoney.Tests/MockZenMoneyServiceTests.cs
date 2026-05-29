using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.Tests;

public class MockZenMoneyServiceTests
{
    private readonly MockZenMoneyService _service = new();

    [Fact]
    public void IsAuthenticated_ReturnsTrue()
    {
        Assert.True(_service.IsAuthenticated);
    }

    [Fact]
    public async Task GetTransactionsAsync_ReturnsNonEmptyList()
    {
        var from = new DateOnly(2026, 5, 1);
        var to = new DateOnly(2026, 5, 31);

        var transactions = await _service.GetTransactionsAsync(from, to);

        Assert.NotEmpty(transactions);
    }

    [Fact]
    public async Task GetTransactionsAsync_AllAmountsPositive()
    {
        var from = new DateOnly(2026, 5, 1);
        var to = new DateOnly(2026, 5, 31);

        var transactions = await _service.GetTransactionsAsync(from, to);

        Assert.All(transactions, t => Assert.True(t.Amount > 0));
    }

    [Fact]
    public async Task GetTransactionsAsync_OrderedByDateDescending()
    {
        var from = new DateOnly(2026, 5, 1);
        var to = new DateOnly(2026, 5, 31);

        var transactions = await _service.GetTransactionsAsync(from, to);
        var dates = transactions.Select(t => t.Date).ToList();

        Assert.Equal(dates.OrderByDescending(d => d), dates);
    }

    [Fact]
    public async Task GetAccountsAsync_ReturnsThreeAccounts()
    {
        var accounts = await _service.GetAccountsAsync();
        Assert.Equal(3, accounts.Count);
    }

    [Fact]
    public async Task GetMonthlySummaryAsync_IncomeGreaterThanZero()
    {
        var summary = await _service.GetMonthlySummaryAsync(2026, 5);
        Assert.True(summary.TotalIncome > 0);
    }

    [Fact]
    public async Task GetMonthlySummaryAsync_ExpensesGreaterThanZero()
    {
        var summary = await _service.GetMonthlySummaryAsync(2026, 5);
        Assert.True(summary.TotalExpenses > 0);
    }

    [Fact]
    public async Task GetMonthlySummaryAsync_CategoriesNotEmpty()
    {
        var summary = await _service.GetMonthlySummaryAsync(2026, 5);
        Assert.NotEmpty(summary.ByCategory);
    }

    [Fact]
    public async Task GetMonthlySummaryAsync_CategoryAmountsSumToTotalExpenses()
    {
        var summary = await _service.GetMonthlySummaryAsync(2026, 5);
        var categoryTotal = summary.ByCategory.Sum(c => c.Amount);
        Assert.Equal(summary.TotalExpenses, categoryTotal, precision: 2);
    }
}

