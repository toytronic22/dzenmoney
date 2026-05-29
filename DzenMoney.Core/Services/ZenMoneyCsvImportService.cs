using System.Globalization;
using DzenMoney.Core.Models;

namespace DzenMoney.Core.Services;

/// <summary>
/// Parses ZenMoney CSV export.
/// Supports both comma and semicolon delimiters, English and Russian column headers.
/// ZenMoney export columns (ru): Дата;Расход;Валюта расхода;Приход;Валюта прихода;Комментарий;Категория;Счёт
/// ZenMoney export columns (en): date,payee,comment,tag,outcome,outcomeCurrency,income,incomeCurrency,account
/// </summary>
public class ZenMoneyCsvImportService : IReportImportService
{
    public bool CanImport(string filePath) =>
        Path.GetExtension(filePath).Equals(".csv", StringComparison.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<Transaction>> ImportAsync(string filePath, CancellationToken ct = default)
    {
        var lines = await File.ReadAllLinesAsync(filePath, ct);
        if (lines.Length < 2) return [];

        // Auto-detect delimiter from header line
        var delimiter = DetectDelimiter(lines[0]);
        var headers = ParseCsvLine(lines[0], delimiter);

        var transactions = new List<Transaction>();

        for (var i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            var cols = ParseCsvLine(lines[i], delimiter);
            if (cols.Length == 0) continue;

            if (cols.Length < headers.Length)
                cols = [.. cols, .. Enumerable.Repeat(string.Empty, headers.Length - cols.Length)];

            // Skip duplicate keys — take first occurrence (safe for ZenMoney export format)
            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var j = 0; j < headers.Length; j++)
            {
                var key = headers[j].Trim();
                if (!string.IsNullOrWhiteSpace(key) && !row.ContainsKey(key))
                    row[key] = j < cols.Length ? cols[j].Trim() : string.Empty;
            }

            var transaction = ParseRow(row);
            if (transaction != null)
                transactions.Add(transaction);
        }

        return transactions.OrderByDescending(t => t.Date).ToList();
    }

    private static char DetectDelimiter(string header)
    {
        var semicolons = header.Count(c => c == ';');
        var commas = header.Count(c => c == ',');
        return semicolons >= commas ? ';' : ',';
    }

    private static Transaction? ParseRow(Dictionary<string, string> row)
    {
        try
        {
            // Support both English and Russian column names
            var dateStr = GetCol(row, "date", "дата");
            if (!TryParseDate(dateStr, out var date)) return null;

            var outcomeStr = GetCol(row, "outcome", "расход");
            var incomeStr = GetCol(row, "income", "приход");

            var outcome = ParseAmount(outcomeStr);
            var income = ParseAmount(incomeStr);
            var isIncome = income > 0 && outcome == 0;
            var amount = isIncome ? income : outcome;

            if (amount == 0) return null;

            var tag      = GetCol(row, "tag", "категория");
            var comment  = GetCol(row, "comment", "комментарий");
            var payee    = GetCol(row, "payee", "получатель", "контрагент");
            var account  = GetCol(row, "account", "счёт", "счет");
            var currency = GetCol(row, isIncome ? "incomecurrency" : "outcomecurrency",
                                        "валюта прихода", "валюта расхода", "валюта");

            var displayComment = !string.IsNullOrEmpty(comment) ? comment
                : !string.IsNullOrEmpty(payee) ? payee
                : !string.IsNullOrEmpty(tag) ? tag
                : "Операция";

            var (category, emoji, label) = TransactionClassifier.Classify(isIncome, tag, comment, payee);

            return new Transaction(
                Id: Guid.NewGuid().ToString(),
                Date: date,
                Amount: amount,
                IsIncome: isIncome,
                Currency: string.IsNullOrEmpty(currency) ? "RUB" : currency,
                Category: category,
                CategoryEmoji: emoji,
                CategoryLabel: label,
                Comment: displayComment,
                Payee: string.IsNullOrEmpty(payee) ? null : payee,
                AccountName: string.IsNullOrEmpty(account) ? "Импорт" : account
            );
        }
        catch
        {
            return null;
        }
    }

    private static bool TryParseDate(string s, out DateTime date)
    {
        // Try multiple date formats used by ZenMoney
        string[] formats = ["dd.MM.yyyy", "yyyy-MM-dd", "MM/dd/yyyy", "d.M.yyyy"];
        return DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture,
                   DateTimeStyles.None, out date)
               || DateTime.TryParse(s, out date);
    }

    private static string GetCol(Dictionary<string, string> row, params string[] keys)
    {
        foreach (var key in keys)
            if (row.TryGetValue(key, out var val)) return val;
        return string.Empty;
    }

    private static decimal ParseAmount(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        // Handle both "1 250,50" (ru) and "1250.50" (en)
        s = s.Replace(" ", "").Replace("\u00a0", "");
        if (s.Contains(',') && !s.Contains('.'))
            s = s.Replace(',', '.');
        return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0;
    }

    private static string[] ParseCsvLine(string line, char delimiter)
    {
        var result = new List<string>();
        var inQuotes = false;
        var current = new System.Text.StringBuilder();

        foreach (var c in line)
        {
            if (c == '"') { inQuotes = !inQuotes; continue; }
            if (c == delimiter && !inQuotes) { result.Add(current.ToString()); current.Clear(); continue; }
            current.Append(c);
        }
        result.Add(current.ToString());
        return result.ToArray();
    }
}
