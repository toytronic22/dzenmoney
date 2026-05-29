using CommunityToolkit.Mvvm.ComponentModel;
using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.App.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IZenMoneyService _service;

    [ObservableProperty] private bool _isLoading = true;
    [ObservableProperty] private decimal _totalIncome;
    [ObservableProperty] private decimal _totalExpenses;
    [ObservableProperty] private decimal _balance;
    [ObservableProperty] private string _monthLabel = string.Empty;
    [ObservableProperty] private IReadOnlyList<CategorySummary> _categories = [];
    [ObservableProperty] private IReadOnlyList<Transaction> _recentTransactions = [];
    [ObservableProperty] private IReadOnlyList<Account> _accounts = [];

    public DashboardViewModel(IZenMoneyService service)
    {
        _service = service;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        var now = DateTime.Now;
        MonthLabel = now.ToString("MMMM yyyy");

        var summary = await _service.GetMonthlySummaryAsync(now.Year, now.Month);
        TotalIncome = summary.TotalIncome;
        TotalExpenses = summary.TotalExpenses;
        Balance = summary.TotalIncome - summary.TotalExpenses;
        Categories = summary.ByCategory;

        var accounts = await _service.GetAccountsAsync();
        Accounts = accounts;

        var from = new DateOnly(now.Year, now.Month, 1);
        var to = DateOnly.FromDateTime(now);
        var all = await _service.GetTransactionsAsync(from, to);
        RecentTransactions = all.Take(10).ToList();

        IsLoading = false;
    }
}

