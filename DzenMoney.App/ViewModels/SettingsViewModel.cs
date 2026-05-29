using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DzenMoney.App.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty] private string _openAiKey = string.Empty;
    [ObservableProperty] private bool _isSaved;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public SettingsViewModel()
    {
        _openAiKey = Preferences.OpenAiKey ?? string.Empty;
    }

    [RelayCommand]
    private void Save()
    {
        Preferences.OpenAiKey = OpenAiKey.Trim();
        StatusMessage = string.IsNullOrWhiteSpace(OpenAiKey)
            ? "API Key удалён"
            : "API Key сохранён!";
        IsSaved = true;
    }
}

// Simple in-memory preferences storage (replace with Keychain in production)
public static class Preferences
{
    public static string? OpenAiKey { get; set; }
}

