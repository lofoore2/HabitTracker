using System.Globalization;

namespace HabitTracker.Converters;

// В Core цвета хранятся строками; превращение в Color — забота приложения
public class HexToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string hex && hex.Length > 0 ? Color.FromArgb(hex) : Colors.Gray;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}