using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.Tests;

public class CsvImportServiceTests
{
    private readonly ZenMoneyCsvImportService _service = new();

    [Theory]
    [InlineData("export.csv", true)]
    [InlineData("report.CSV", true)]
    [InlineData("file.xml", false)]
    [InlineData("file.xlsx", false)]
    public void CanImport_ReturnsCorrectResult(string filePath, bool expected)
    {
        Assert.Equal(expected, _service.CanImport(filePath));
    }

    [Fact]
    public async Task ImportAsync_ValidCsv_ReturnsTransactions()
    {
        var csv = "date,payee,comment,tag,outcome,outcomeCurrency,income,incomeCurrency,account\n" +
                  "2026-05-01,Пятёрочка,Продукты,еда,1250,RUB,0,RUB,Т-Банк\n" +
                  "2026-05-02,,,зарплата,0,RUB,85000,RUB,Т-Банк\n" +
                  "2026-05-03,Яндекс Такси,Поездка,транспорт,350,RUB,0,RUB,Т-Банк";

        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, csv);

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);

            Assert.Equal(3, transactions.Count);
            Assert.Equal(TransactionCategory.Food, transactions.First(t => !t.IsIncome && t.Amount == 1250).Category);
            Assert.Equal(TransactionCategory.Income, transactions.First(t => t.IsIncome).Category);
            Assert.Equal(TransactionCategory.Transport, transactions.First(t => t.Amount == 350).Category);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ImportAsync_EmptyCsv_ReturnsEmptyList()
    {
        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, "date,payee,comment,tag,outcome,outcomeCurrency,income,incomeCurrency,account\n");

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);
            Assert.Empty(transactions);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ImportAsync_ResultOrderedByDateDescending()
    {
        var csv = "date,payee,comment,tag,outcome,outcomeCurrency,income,incomeCurrency,account\n" +
                  "2026-05-03,A,B,еда,100,RUB,0,RUB,X\n" +
                  "2026-05-01,C,D,еда,200,RUB,0,RUB,X\n" +
                  "2026-05-02,E,F,еда,300,RUB,0,RUB,X";

        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, csv);

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);
            var dates = transactions.Select(t => t.Date).ToList();
            Assert.Equal(dates.OrderByDescending(d => d), dates);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ImportAsync_RealZenMoneyFormat_WithSemicolon_Works()
    {
        // Real ZenMoney Russian CSV — has duplicate "Валюта" columns
        var csv = "Дата;Расход;Валюта расхода;Приход;Валюта прихода;Комментарий;Категория;Счёт\n" +
                  "01.05.2026;1 250,00;RUB;0,00;RUB;Продукты;Еда;Т-Банк *4521\n" +
                  "02.05.2026;0,00;RUB;85 000,00;RUB;Зарплата;Зарплата;Т-Банк *4521\n" +
                  "03.05.2026;350,00;RUB;0,00;RUB;;Транспорт;Т-Банк *4521";

        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, csv);

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);

            Assert.Equal(3, transactions.Count);
            Assert.Contains(transactions, t => t.Amount == 1250m && t.Category == TransactionCategory.Food);
            Assert.Contains(transactions, t => t.Amount == 85000m && t.IsIncome);
            Assert.Contains(transactions, t => t.Amount == 350m && t.Category == TransactionCategory.Transport);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ImportAsync_DuplicateHeaders_DoesNotThrow()
    {
        // ZenMoney can export CSVs with duplicate column names
        var csv = "Дата;Расход;Валюта;Приход;Валюта;Комментарий;Категория;Счёт\n" +
                  "01.05.2026;500,00;RUB;0,00;RUB;Кофе;Еда;Т-Банк";

        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, csv);

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);
            Assert.Single(transactions);
            Assert.Equal(500m, transactions[0].Amount);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ImportAsync_TransactionWithZeroAmount_IsSkipped()
    {
        var csv = "date,payee,comment,tag,outcome,outcomeCurrency,income,incomeCurrency,account\n" +
                  "2026-05-01,A,B,еда,0,RUB,0,RUB,X\n" +
                  "2026-05-02,C,D,еда,500,RUB,0,RUB,X";

        var tmpFile = Path.GetTempFileName() + ".csv";
        await File.WriteAllTextAsync(tmpFile, csv);

        try
        {
            var transactions = await _service.ImportAsync(tmpFile);
            Assert.Single(transactions);
        }
        finally
        {
            File.Delete(tmpFile);
        }
    }
}

