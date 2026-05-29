using DzenMoney.Core.Models;

namespace DzenMoney.Core.Services;

public static class TransactionClassifier
{
    private static readonly Dictionary<string, TransactionCategory> KeywordMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Food
        ["пятёрочка"] = TransactionCategory.Food, ["пятерочка"] = TransactionCategory.Food,
        ["вкусвилл"] = TransactionCategory.Food, ["магнит"] = TransactionCategory.Food,
        ["перекрёсток"] = TransactionCategory.Food, ["ашан"] = TransactionCategory.Food,
        ["лента"] = TransactionCategory.Food, ["spar"] = TransactionCategory.Food,
        ["макдоналдс"] = TransactionCategory.Food, ["kfc"] = TransactionCategory.Food,
        ["бургер кинг"] = TransactionCategory.Food, ["burger"] = TransactionCategory.Food,
        ["кафе"] = TransactionCategory.Food, ["ресторан"] = TransactionCategory.Food,
        ["pizza"] = TransactionCategory.Food, ["пицца"] = TransactionCategory.Food,
        ["суши"] = TransactionCategory.Food, ["доставка еды"] = TransactionCategory.Food,
        ["яндекс еда"] = TransactionCategory.Food, ["самокат"] = TransactionCategory.Food,
        ["delivery"] = TransactionCategory.Food, ["stolovaya"] = TransactionCategory.Food,
        ["столовая"] = TransactionCategory.Food, ["продукты"] = TransactionCategory.Food,

        // Transport
        ["яндекс такси"] = TransactionCategory.Transport, ["taxi"] = TransactionCategory.Transport,
        ["такси"] = TransactionCategory.Transport, ["uber"] = TransactionCategory.Transport,
        ["транспорт"] = TransactionCategory.Transport,
        ["метро"] = TransactionCategory.Transport, ["автобус"] = TransactionCategory.Transport,
        ["аэрофлот"] = TransactionCategory.Transport, ["s7"] = TransactionCategory.Transport,
        ["билет"] = TransactionCategory.Transport, ["электричка"] = TransactionCategory.Transport,
        ["бензин"] = TransactionCategory.Transport, ["азс"] = TransactionCategory.Transport,
        ["заправка"] = TransactionCategory.Transport, ["парковка"] = TransactionCategory.Transport,

        // Home
        ["жкх"] = TransactionCategory.Home, ["квартира"] = TransactionCategory.Home,
        ["коммунал"] = TransactionCategory.Home, ["аренда"] = TransactionCategory.Home,
        ["электричество"] = TransactionCategory.Home, ["газ"] = TransactionCategory.Home,
        ["интернет"] = TransactionCategory.Home, ["ростелеком"] = TransactionCategory.Home,
        ["мгts"] = TransactionCategory.Home, ["ремонт"] = TransactionCategory.Home,
        ["мебель"] = TransactionCategory.Home, ["икеа"] = TransactionCategory.Home,

        // Entertainment
        ["кинотеатр"] = TransactionCategory.Entertainment, ["кино"] = TransactionCategory.Entertainment,
        ["netflix"] = TransactionCategory.Entertainment, ["spotify"] = TransactionCategory.Entertainment,
        ["steam"] = TransactionCategory.Entertainment, ["игры"] = TransactionCategory.Entertainment,
        ["театр"] = TransactionCategory.Entertainment, ["концерт"] = TransactionCategory.Entertainment,
        ["подписка"] = TransactionCategory.Entertainment, ["youtube"] = TransactionCategory.Entertainment,
        ["apple"] = TransactionCategory.Entertainment, ["okko"] = TransactionCategory.Entertainment,

        // Health
        ["аптека"] = TransactionCategory.Health, ["pharmacy"] = TransactionCategory.Health,
        ["врач"] = TransactionCategory.Health, ["клиника"] = TransactionCategory.Health,
        ["медицин"] = TransactionCategory.Health, ["спорт"] = TransactionCategory.Health,
        ["фитнес"] = TransactionCategory.Health, ["gym"] = TransactionCategory.Health,
        ["бассейн"] = TransactionCategory.Health, ["стоматолог"] = TransactionCategory.Health,

        // Shopping
        ["wildberries"] = TransactionCategory.Shopping, ["wb"] = TransactionCategory.Shopping,
        ["ozon"] = TransactionCategory.Shopping, ["озон"] = TransactionCategory.Shopping,
        ["h&m"] = TransactionCategory.Shopping, ["zara"] = TransactionCategory.Shopping,
        ["одежда"] = TransactionCategory.Shopping, ["обувь"] = TransactionCategory.Shopping,
        ["электроника"] = TransactionCategory.Shopping, ["dns"] = TransactionCategory.Shopping,
        ["мвидео"] = TransactionCategory.Shopping, ["ситилинк"] = TransactionCategory.Shopping,
        ["эльдорадо"] = TransactionCategory.Shopping,

        // Income
        ["зарплата"] = TransactionCategory.Income, ["salary"] = TransactionCategory.Income,
        ["аванс"] = TransactionCategory.Income, ["фриланс"] = TransactionCategory.Income,
        ["гонорар"] = TransactionCategory.Income, ["дивиденды"] = TransactionCategory.Income,
        ["кэшбэк"] = TransactionCategory.Income, ["cashback"] = TransactionCategory.Income,
    };

    public static (TransactionCategory category, string emoji, string label) Classify(
        bool isIncome, string? tagName, string? comment, string? payee)
    {
        if (isIncome)
        {
            var incomeResult = FindInKeywords(tagName, comment, payee);
            if (incomeResult != TransactionCategory.Other)
                return GetInfo(incomeResult);
            return GetInfo(TransactionCategory.Income);
        }

        var category = FindInKeywords(tagName, comment, payee);
        return GetInfo(category);
    }

    private static readonly IEnumerable<KeyValuePair<string, TransactionCategory>> SortedKeywords =
        KeywordMap.OrderByDescending(kv => kv.Key.Length);

    private static TransactionCategory FindInKeywords(params string?[] sources)
    {
        // Longer keywords are checked first to prevent partial matches (e.g. "спорт" inside "транспорт")
        foreach (var source in sources)
        {
            if (string.IsNullOrWhiteSpace(source)) continue;
            foreach (var (keyword, category) in SortedKeywords)
            {
                if (source.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    return category;
            }
        }
        return TransactionCategory.Other;
    }

    public static (TransactionCategory category, string emoji, string label) GetInfo(TransactionCategory category) =>
        category switch
        {
            TransactionCategory.Food          => (category, "🍔", "Еда"),
            TransactionCategory.Transport     => (category, "🚗", "Транспорт"),
            TransactionCategory.Home          => (category, "🏠", "ЖКХ и дом"),
            TransactionCategory.Entertainment => (category, "🎉", "Развлечения"),
            TransactionCategory.Health        => (category, "💊", "Здоровье"),
            TransactionCategory.Shopping      => (category, "🛍", "Покупки"),
            TransactionCategory.Income        => (category, "💰", "Доходы"),
            TransactionCategory.Transfer      => (category, "🔄", "Переводы"),
            _                                 => (category, "📦", "Прочее"),
        };
}

