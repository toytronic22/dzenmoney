namespace DzenMoney.Core.Models;

public record Transaction(
    string Id,
    DateTime Date,
    decimal Amount,
    bool IsIncome,
    string Currency,
    TransactionCategory Category,
    string CategoryEmoji,
    string CategoryLabel,
    string Comment,
    string? Payee,
    string AccountName
)
{
    public string DisplayAmount => IsIncome ? $"+{Amount:N0} ₽" : $"-{Amount:N0} ₽";
    public string AmountColorHex => IsIncome ? "#34C759" : "#FF3B30";
};

