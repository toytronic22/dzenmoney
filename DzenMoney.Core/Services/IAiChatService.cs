namespace DzenMoney.Core.Services;

public interface IAiChatService
{
    bool IsConfigured { get; }
    Task<string> SendMessageAsync(string userMessage, string financialContext, CancellationToken ct = default);
}

