namespace HabitTracker.Core;

public enum HabitErrorKind
{
    ValidationFailed,     // нарушены правила ввода
    DuplicateName,        // привычка с таким названием уже есть
    LimitReached,         // достигнут предел количества привычек
    NotFound,             // привычка не найдена (например, удалена)
    ClockMovedBack,       // дата устройства раньше даты последней отметки
    Storage               // сбой хранилища (обёртка над исключениями БД)
}

// Ожидаемая ошибка предметной области (по образцу ApiException из работы №11)
public class HabitException : Exception
{
    public HabitErrorKind Kind { get; }
    public IReadOnlyDictionary<string, string> FieldErrors { get; } // для ValidationFailed: поле → сообщение

    public HabitException(HabitErrorKind kind, string message,
        IReadOnlyDictionary<string, string>? fieldErrors = null, Exception? inner = null)
        : base(message, inner)
    {
        Kind = kind;
        FieldErrors = fieldErrors ?? new Dictionary<string, string>();
    }
}