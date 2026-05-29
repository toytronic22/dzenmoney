using DzenMoney.Core.Models;

namespace DzenMoney.Tests;

public class TransactionTests
{
    [Fact]
    public void DisplayAmount_ForExpense_StartsWithMinus()
    {
        var t = MakeTransaction(1500, isIncome: false);
        Assert.StartsWith("-", t.DisplayAmount);
        Assert.Contains("1", t.DisplayAmount);
    }

    [Fact]
    public void DisplayAmount_ForIncome_StartsWithPlus()
    {
        var t = MakeTransaction(85000, isIncome: true);
        Assert.StartsWith("+", t.DisplayAmount);
    }

    [Fact]
    public void AmountColorHex_ForIncome_IsGreen()
    {
        var t = MakeTransaction(1000, isIncome: true);
        Assert.Equal("#34C759", t.AmountColorHex);
    }

    [Fact]
    public void AmountColorHex_ForExpense_IsRed()
    {
        var t = MakeTransaction(1000, isIncome: false);
        Assert.Equal("#FF3B30", t.AmountColorHex);
    }

    private static Transaction MakeTransaction(decimal amount, bool isIncome) => new(
        Id: Guid.NewGuid().ToString(),
        Date: DateTime.Now,
        Amount: amount,
        IsIncome: isIncome,
        Currency: "RUB",
        Category: TransactionCategory.Other,
        CategoryEmoji: "📦",
        CategoryLabel: "Прочее",
        Comment: "Test",
        Payee: null,
        AccountName: "Test"
    );
}

