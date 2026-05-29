using DzenMoney.Core.Models;

namespace DzenMoney.Core.Services;

public interface IReportImportService
{
    bool CanImport(string filePath);
    Task<IReadOnlyList<Transaction>> ImportAsync(string filePath, CancellationToken ct = default);
}

