using DzenMoney.Core.Services;
using OpenAI.Chat;

namespace DzenMoney.App.Services;

/// <summary>
/// Reads the API key from Preferences on each call so it works after the user saves it in Settings.
/// </summary>
public class AiChatService : IAiChatService
{
    private readonly List<ChatMessage> _history = [];

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENAI_KEY"))
        || !string.IsNullOrWhiteSpace(ViewModels.Preferences.OpenAiKey);

    private string? CurrentKey =>
        Environment.GetEnvironmentVariable("OPENAI_KEY")
        ?? ViewModels.Preferences.OpenAiKey;

    public async Task<string> SendMessageAsync(string userMessage, string financialContext, CancellationToken ct = default)
    {
        var key = CurrentKey;
        if (string.IsNullOrWhiteSpace(key))
            return "Укажи OpenAI API Key в настройках (⚙️).";

        var client = new ChatClient("gpt-4o-mini", key);

        if (_history.Count == 0)
        {
            _history.Add(ChatMessage.CreateSystemMessage(
                "Ты — финансовый помощник. Помогаешь пользователю анализировать личные финансы. " +
                "Отвечай кратко, дружелюбно, на русском языке. " +
                "Давай конкретные советы на основе данных пользователя. " +
                "Используй эмодзи для наглядности."));
        }

        _history.Add(ChatMessage.CreateUserMessage(
            $"Мои финансы за месяц:\n{financialContext}\n\nВопрос: {userMessage}"));

        var result = await client.CompleteChatAsync(_history, cancellationToken: ct);
        var reply = result.Value.Content[0].Text;

        _history.Add(ChatMessage.CreateAssistantMessage(reply));
        return reply;
    }
}
