using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DzenMoney.Core.Services;

namespace DzenMoney.App.ViewModels;

public class ChatMessage
{
    public ChatMessage(string text, bool isUser)
    {
        Text = text;
        IsUser = isUser;
    }

    public string Text { get; }
    public bool IsUser { get; }
    public bool IsBot => !IsUser;
    public string Time { get; } = DateTime.Now.ToString("HH:mm");
}

public partial class ChatViewModel : ViewModelBase
{
    private readonly IAiChatService _aiChat;
    private readonly IZenMoneyService _zenMoney;

    [ObservableProperty] private string _inputText = string.Empty;
    [ObservableProperty] private bool _isSending;
    [ObservableProperty] private bool _isConfigured;
    [ObservableProperty] private System.Collections.ObjectModel.ObservableCollection<ChatMessage> _messages = [];

    public IReadOnlyList<string> SuggestedQuestions { get; } =
    [
        "На что я трачу больше всего?",
        "Как сэкономить в следующем месяце?",
        "Мои расходы выше нормы?",
        "Где я трачу лишнего?",
    ];

    public ChatViewModel(IAiChatService aiChat, IZenMoneyService zenMoney)
    {
        _aiChat = aiChat;
        _zenMoney = zenMoney;
        IsConfigured = aiChat.IsConfigured;

        Messages.Add(IsConfigured
            ? new ChatMessage("Привет! Я проанализирую твои финансы. Спроси меня что-нибудь или выбери вопрос ниже 👇", false)
            : new ChatMessage("Привет! Для работы AI-чата укажи OpenAI API Key в настройках (⚙️).", false));
    }

    [RelayCommand]
    private void AskSuggestion(string question)
    {
        InputText = question;
        _ = SendAsync();
    }

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        if (string.IsNullOrWhiteSpace(InputText)) return;

        // Re-check key (user might have saved it in Settings)
        IsConfigured = _aiChat.IsConfigured;
        if (!IsConfigured)
        {
            Messages.Add(new ChatMessage("Укажи OpenAI API Key в настройках (⚙️).", false));
            return;
        }

        var userText = InputText.Trim();
        InputText = string.Empty;
        Messages.Add(new ChatMessage(userText, true));
        IsSending = true;

        try
        {
            var context = await BuildContextAsync();
            var response = await _aiChat.SendMessageAsync(userText, context);
            Messages.Add(new ChatMessage(response, false));
        }
        catch (Exception ex)
        {
            var msg = ex.Message.Contains("429") || ex.Message.Contains("quota")
                ? "❌ Квота OpenAI исчерпана. Пополни баланс на platform.openai.com/account/billing"
                : $"❌ Ошибка: {ex.Message}";
            Messages.Add(new ChatMessage(msg, false));
        }
        finally
        {
            IsSending = false;
        }
    }

    private bool CanSend() => !IsSending;

    private async Task<string> BuildContextAsync()
    {
        var now = DateTime.Now;
        var summary = await _zenMoney.GetMonthlySummaryAsync(now.Year, now.Month);

        var lines = new List<string>
        {
            $"Месяц: {now:MMMM yyyy}",
            $"Доходы: {summary.TotalIncome:N0} руб.",
            $"Расходы: {summary.TotalExpenses:N0} руб.",
            $"Остаток: {summary.TotalIncome - summary.TotalExpenses:N0} руб.",
            "",
            "Расходы по категориям:"
        };
        lines.AddRange(summary.ByCategory.Select(c =>
            $"  {c.Emoji} {c.Label}: {c.Amount:N0} руб. ({c.Count} оп.)"));

        return string.Join("\n", lines);
    }
}
