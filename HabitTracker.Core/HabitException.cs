namespace HabitTracker.Core;

public enum HabitErrorKind
{
    ValidationFailed,
    DuplicateName,
    LimitReached,
    NotFound,
    ClockMovedBack,
    Storage
}

// Ожидаемая ошибка предметной области (по образцу ApiException из работы №11)
public class HabitException : Exception
{
    public HabitErrorKind Kind { get; }
    public IReadOnlyDictionary<string, string> FieldErrors { get; }

    public HabitException(HabitErrorKind kind, string message,
        IReadOnlyDictionary<string, string>? fieldErrors = null, Exception? inner = null)
        : base(message, inner)
    {
        Kind = kind;
        FieldErrors = fieldErrors ?? new Dictionary<string, string>();
    }
}