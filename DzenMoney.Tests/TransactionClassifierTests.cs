using DzenMoney.Core.Models;
using DzenMoney.Core.Services;

namespace DzenMoney.Tests;

public class TransactionClassifierTests
{
    [Theory]
    [InlineData("пятёрочка", null, null, TransactionCategory.Food)]
    [InlineData("Магнит", null, null, TransactionCategory.Food)]
    [InlineData("яндекс еда", null, null, TransactionCategory.Food)]
    [InlineData("такси", null, null, TransactionCategory.Transport)]
    [InlineData("метро", null, null, TransactionCategory.Transport)]
    [InlineData("коммунал", null, null, TransactionCategory.Home)]
    [InlineData("аптека", null, null, TransactionCategory.Health)]
    [InlineData("netflix", null, null, TransactionCategory.Entertainment)]
    [InlineData("wildberries", null, null, TransactionCategory.Shopping)]
    [InlineData("зарплата", null, null, TransactionCategory.Income)]
    [InlineData("что-то непонятное", null, null, TransactionCategory.Other)]
    public void Classify_ByTagName_ReturnsExpectedCategory(
        string tag, string? comment, string? payee, TransactionCategory expected)
    {
        var (category, _, _) = TransactionClassifier.Classify(false, tag, comment, payee);
        Assert.Equal(expected, category);
    }

    [Fact]
    public void Classify_IncomeWithNoTag_ReturnsIncomeCategory()
    {
        var (category, _, _) = TransactionClassifier.Classify(true, null, null, null);
        Assert.Equal(TransactionCategory.Income, category);
    }

    [Fact]
    public void Classify_ByPayee_ReturnsCorrectCategory()
    {
        var (category, _, _) = TransactionClassifier.Classify(false, null, "Кофе", "Яндекс Такси");
        Assert.Equal(TransactionCategory.Transport, category);
    }

    [Fact]
    public void Classify_ByComment_ReturnsCorrectCategory()
    {
        var (category, _, _) = TransactionClassifier.Classify(false, null, "Купил продукты в пятёрочке", null);
        Assert.Equal(TransactionCategory.Food, category);
    }

    [Theory]
    [InlineData(TransactionCategory.Food, "🍔", "Еда")]
    [InlineData(TransactionCategory.Transport, "🚗", "Транспорт")]
    [InlineData(TransactionCategory.Home, "🏠", "ЖКХ и дом")]
    [InlineData(TransactionCategory.Entertainment, "🎉", "Развлечения")]
    [InlineData(TransactionCategory.Health, "💊", "Здоровье")]
    [InlineData(TransactionCategory.Shopping, "🛍", "Покупки")]
    [InlineData(TransactionCategory.Income, "💰", "Доходы")]
    [InlineData(TransactionCategory.Other, "📦", "Прочее")]
    public void GetInfo_ReturnsCorrectEmojiAndLabel(
        TransactionCategory category, string expectedEmoji, string expectedLabel)
    {
        var (_, emoji, label) = TransactionClassifier.GetInfo(category);
        Assert.Equal(expectedEmoji, emoji);
        Assert.Equal(expectedLabel, label);
    }
}

