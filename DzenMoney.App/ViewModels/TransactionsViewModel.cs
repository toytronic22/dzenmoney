using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.App.ViewModels;

public partial class TransactionsViewModel : ViewModelBase
{
    private readonly IZenMoneyService _service;
    private readonly IReportImportService _importService;
    private IReadOnlyList<Transaction> _allTransactions = [];

    [ObservableProperty] private bool _isLoading = true;
    [ObservableProperty] private IReadOnlyList<Transaction> _filteredTransactions = [];
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _selectedCategory = "Все";
    [ObservableProperty] private string _dataSourceLabel = "Демо-данные";
    [ObservableProperty] private ImportViewModel _import;

    public IReadOnlyList<string> Categories { get; } =
    [
        "Все", "Еда", "Транспорт", "ЖКХ и дом", "Развлечения", "Здоровье", "Покупки", "Доходы", "Прочее"
    ];

    public TransactionsViewModel(IZenMoneyService service, IReportImportService importService)
    {
        _service = service;
        _importService = importService;
        _import = new ImportViewModel(importService, OnImported);
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        var now = DateTime.Now;
        var from = new DateOnly(now.Year, now.Month, 1);
        var to = DateOnly.FromDateTime(now);
        _allTransactions = await _service.GetTransactionsAsync(from, to);
        DataSourceLabel = "Демо-данные";
        ApplyFilter();
        IsLoading = false;
    }

    private void OnImported(IReadOnlyList<Transaction> imported)
    {
        _allTransactions = imported;
        DataSourceLabel = $"Импорт: {imported.Count} транзакций";
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnSelectedCategoryChanged(string value) => ApplyFilter();

    [RelayCommand]
    private void ClearSearch()
    {
        SearchText = string.Empty;
        SelectedCategory = "Все";
    }

    private void ApplyFilter()
    {
        var result = _allTransactions.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
            result = result.Where(t =>
                t.Comment.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (t.Payee?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

        if (SelectedCategory != "Все")
            result = result.Where(t => t.CategoryLabel == SelectedCategory);

        FilteredTransactions = result.ToList();
    }
}
