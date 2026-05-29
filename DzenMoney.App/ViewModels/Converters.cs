using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

namespace DzenMoney.App.ViewModels;

public class SignConverter : IValueConverter
{
    public static readonly SignConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "+" : "-";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ColorConverter : IValueConverter
{
    public static readonly ColorConverter Instance = new();
    private static readonly SolidColorBrush IncomeColor = new(Color.Parse("#34C759"));
    private static readonly SolidColorBrush ExpenseColor = new(Color.Parse("#FF3B30"));

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? IncomeColor : ExpenseColor;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AmountToWidthConverter : IValueConverter
{
    public static readonly AmountToWidthConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is decimal amount ? Math.Min((double)amount / 20.0, 240.0) : 0.0;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
