namespace HabitTracker.Core;

public static class HabitIcons
{
    public const string Default = "book";

    public static readonly IReadOnlyList<(string Key, string Glyph, string Title)> All = new[]
    {
        ("water", "💧", "Вода"),
        ("run",   "🏃", "Бег"),
        ("book",  "📚", "Чтение"),
        ("yoga",  "🧘", "Медитация"),
        ("sleep", "💤", "Сон"),
        ("food",  "🥗", "Питание"),
        ("write", "✍️", "Письмо"),
        ("music", "🎸", "Музыка"),
    };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(i => new PickerOption(i.Key, $"{i.Glyph} {i.Title}")).ToList();

    // Неизвестный ключ -> значение по умолчанию (устойчивость к испорченным данным)
    public static string GetGlyph(string? key)
    {
        foreach (var item in All)
            if (item.Key == key)
                return item.Glyph;
        return "📚";
    }
}

public static class HabitColors
{
    public const string Default = "blue";

    public static readonly IReadOnlyList<(string Key, string Hex, string Title)> All = new[]
    {
        ("blue",   "#2563EB", "Синий"),
        ("green",  "#16A34A", "Зелёный"),
        ("orange", "#EA580C", "Оранжевый"),
        ("red",    "#DC2626", "Красный"),
        ("purple", "#7C3AED", "Фиолетовый"),
        ("teal",   "#0D9488", "Бирюзовый"),
        ("pink",   "#DB2777", "Розовый"),
        ("gray",   "#475569", "Серый"),
    };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(c => new PickerOption(c.Key, c.Title)).ToList();

    public static string GetHex(string? key)
    {
        foreach (var item in All)
            if (item.Key == key)
                return item.Hex;
        return "#2563EB";
    }
}

public static class HabitGoals
{
    public const int Default = 21;
    public static readonly int[] All = { 7, 14, 21, 30, 66, 100 };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(g => new PickerOption(g.ToString(), HabitTexts.DaysText(g))).ToList();
}