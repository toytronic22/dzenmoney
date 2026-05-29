using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.App.ViewModels;

public partial class ImportViewModel : ViewModelBase
{
    private readonly IReportImportService _csvImport;
    private readonly Action<IReadOnlyList<Transaction>> _onImported;

    // View sets this delegate to provide a file picker dialog
    public Func<Task<string?>> PickFilePath { get; set; } = () => Task.FromResult<string?>(null);

    [ObservableProperty] private bool _isImporting;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _hasStatus;
    [ObservableProperty] private int _importedCount;

    public ImportViewModel(IReportImportService csvImport, Action<IReadOnlyList<Transaction>> onImported)
    {
        _csvImport = csvImport;
        _onImported = onImported;
    }

    [RelayCommand]
    private async Task PickFileAsync()
    {
        var path = await PickFilePath();
        if (string.IsNullOrEmpty(path)) return;
        await ImportFileAsync(path);
    }

    private async Task ImportFileAsync(string path)
    {
        IsImporting = true;
        HasStatus = false;

        try
        {
            var transactions = await _csvImport.ImportAsync(path);
            ImportedCount = transactions.Count;
            _onImported(transactions);

            StatusMessage = ImportedCount > 0
                ? $"✅ {ImportedCount} транзакций из {Path.GetFileName(path)}"
                : "⚠️ В файле не найдено транзакций";
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Ошибка: {ex.Message}";
        }
        finally
        {
            IsImporting = false;
            HasStatus = true;
        }
    }
}

