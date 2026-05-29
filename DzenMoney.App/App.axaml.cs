using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DzenMoney.App.Services;
using DzenMoney.App.ViewModels;
using DzenMoney.App.Views;
using DzenMoney.Core.Services;

namespace DzenMoney.App;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        // Key is loaded from OPENAI_KEY env var or set via Settings screen
        // Never hardcode secrets — use env var or Settings UI
        if (string.IsNullOrWhiteSpace(Preferences.OpenAiKey))
        {
            Preferences.OpenAiKey = Environment.GetEnvironmentVariable("OPENAI_KEY");
        }

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            IZenMoneyService zenMoney = new MockZenMoneyService();
            IAiChatService aiChat = new AiChatService();
            IReportImportService importService = new ZenMoneyCsvImportService();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(zenMoney, aiChat, importService),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}