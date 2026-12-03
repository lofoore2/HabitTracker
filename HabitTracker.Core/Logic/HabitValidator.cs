namespace HabitTracker.Core;

public static class HabitValidator
{
    public const int MinNameLength = 3;
    public const int MaxNameLength = 50;
    public const int MaxDescriptionLength = 200;

    
    public static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;
        var words = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words);
    }

    public static void Validate(NewHabit request)
    {
        var errors = new Dictionary<string, string>();
        string name = NormalizeName(request.Name);

        if (name.Length == 0)
            errors["Name"] = HabitTexts.NameRequired;
        else if (name.Length < MinNameLength)
            errors["Name"] = HabitTexts.NameTooShort;
        else if (name.Length > MaxNameLength)
            errors["Name"] = HabitTexts.NameTooLong;

        if ((request.Description ?? string.Empty).Length > MaxDescriptionLength)
            errors["Description"] = HabitTexts.DescriptionTooLong;

        if (!HabitIcons.All.Any(i => i.Key == request.IconKey))
            errors["IconKey"] = HabitTexts.BadIcon;
        if (!HabitColors.All.Any(c => c.Key == request.ColorKey))
            errors["ColorKey"] = HabitTexts.BadColor;
        if (!HabitGoals.All.Contains(request.GoalDays))
            errors["GoalDays"] = HabitTexts.BadGoal;

        if (errors.Count > 0)
            throw new HabitException(HabitErrorKind.ValidationFailed, "Ошибка ввода", errors);
    }
}