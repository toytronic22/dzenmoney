using DzenMoney.Core.Models;

namespace DzenMoney.Core.Services;

public interface IZenMoneyService
{
    bool IsAuthenticated { get; }
    Task<IReadOnlyList<Transaction>> GetTransactionsAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<IReadOnlyList<Account>> GetAccountsAsync(CancellationToken ct = default);
    Task<MonthlySummary> GetMonthlySummaryAsync(int year, int month, CancellationToken ct = default);
}

