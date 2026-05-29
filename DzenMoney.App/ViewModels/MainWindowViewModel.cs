using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DzenMoney.Core.Services;

namespace DzenMoney.App.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IZenMoneyService _zenMoney;
    private readonly IAiChatService _aiChat;
    private readonly IReportImportService _importService;

    [ObservableProperty] private ViewModelBase _currentPage;
    [ObservableProperty] private bool _navDashboard = true;
    [ObservableProperty] private bool _navTransactions;
    [ObservableProperty] private bool _navChat;
    [ObservableProperty] private bool _navSettings;

    private DashboardViewModel? _dashboard;
    private TransactionsViewModel? _transactions;
    private ChatViewModel? _chat;
    private SettingsViewModel? _settings;

    public MainWindowViewModel(IZenMoneyService zenMoney, IAiChatService aiChat, IReportImportService importService)
    {
        _zenMoney = zenMoney;
        _aiChat = aiChat;
        _importService = importService;
        _dashboard = new DashboardViewModel(zenMoney);
        _currentPage = _dashboard;
        _ = _dashboard.LoadAsync();
    }

    [RelayCommand]
    private async Task NavigateDashboard()
    {
        SetNav(0);
        _dashboard ??= new DashboardViewModel(_zenMoney);
        CurrentPage = _dashboard;
        await _dashboard.LoadAsync();
    }

    [RelayCommand]
    private async Task NavigateTransactions()
    {
        SetNav(1);
        _transactions ??= new TransactionsViewModel(_zenMoney, _importService);
        CurrentPage = _transactions;
        await _transactions.LoadAsync();
    }

    [RelayCommand]
    private void NavigateChat()
    {
        SetNav(2);
        _chat ??= new ChatViewModel(_aiChat, _zenMoney);
        CurrentPage = _chat;
    }

    [RelayCommand]
    private void NavigateSettings()
    {
        SetNav(3);
        _settings = new SettingsViewModel();
        CurrentPage = _settings;
    }

    private void SetNav(int index)
    {
        NavDashboard = index == 0;
        NavTransactions = index == 1;
        NavChat = index == 2;
        NavSettings = index == 3;
    }
}
