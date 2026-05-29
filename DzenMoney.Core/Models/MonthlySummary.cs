namespace DzenMoney.Core.Models;

public record MonthlySummary(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpenses,
    IReadOnlyList<CategorySummary> ByCategory
);

public record CategorySummary(
    TransactionCategory Category,
    string Emoji,
    string Label,
    decimal Amount,
    int Count
);

