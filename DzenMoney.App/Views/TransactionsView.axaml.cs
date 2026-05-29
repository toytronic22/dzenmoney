using Avalonia.Controls;
using Avalonia.Platform.Storage;
using DzenMoney.App.ViewModels;

namespace DzenMoney.App.Views;

public partial class TransactionsView : UserControl
{
    public TransactionsView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is TransactionsViewModel vm)
            vm.Import.PickFilePath = PickCsvFileAsync;
    }

    private async Task<string?> PickCsvFileAsync()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return null;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выбери CSV-экспорт из Дзен-мани",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("CSV файл") { Patterns = ["*.csv"] },
                new FilePickerFileType("Все файлы") { Patterns = ["*.*"] },
            ]
        });

        if (files.Count == 0) return null;

        // TryGetLocalPath() can return null on macOS — use Uri.LocalPath as fallback
        return files[0].TryGetLocalPath() ?? files[0].Path.LocalPath;
    }
}
