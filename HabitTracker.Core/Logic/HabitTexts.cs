namespace HabitTracker.Core;

public static class HabitTexts
{
    
    public static string DaysText(int n)
    {
        int last = n % 10;
        int lastTwo = n % 100;

        if (last == 1 && lastTwo != 11)
            return $"{n} день";
        if (last >= 2 && last <= 4 && (lastTwo < 12 || lastTwo > 14))
            return $"{n} дня";
        return $"{n} дней";
    }

    public static string StreakText(int n) => $"Серия: {DaysText(n)}";

    
    public const string NameRequired = "Введите название привычки";
    public const string NameTooShort = "Название должно содержать не менее 3 символов";
    public const string NameTooLong = "Название не должно превышать 50 символов";
    public const string DescriptionTooLong = "Описание не должно превышать 200 символов";
    public const string DuplicateName = "Привычка с таким названием уже есть";
    public const string BadIcon = "Выберите иконку из списка";
    public const string BadColor = "Выберите цвет из списка";
    public const string BadGoal = "Выберите цель из списка";

   
    public const string LoadFailed = "Не удалось загрузить привычки. Повторите попытку.";
    public const string SaveFailed = "Не удалось сохранить изменения. Повторите попытку.";
    public const string ClockBack = "Дата на устройстве раньше последней отметки. Проверьте настройки даты и времени.";
    public const string LimitReached = "Достигнут предел: 30 привычек. Удалите ненужные, чтобы добавить новые.";
    public const string NotFound = "Привычка не найдена. Список обновлён.";

    
    public const string AlreadyDone = "Сегодня эта привычка уже отмечена";
    public const string StreakBroken = "Серия прервана — начните снова сегодня";
    public const string EmptyList = "Привычек пока нет. Добавьте первую!";
    public const string EmptyStats = "Нет данных для статистики. Добавьте первую привычку";
    public const string CancelInput = "Введённые данные будут потеряны.";

    public static string Added(string name) => $"Привычка «{name}» добавлена";
    public static string Deleted(string name) => $"Привычка «{name}» удалена";
    public static string Marked(int n) => $"Отлично! Серия: {DaysText(n)}";
    public static string Summary(int done, int total) => $"Сегодня выполнено: {done} из {total}";

    public static string GoalReached(string name, int goal) =>
        $"Поздравляем! Цель «{name}» — {DaysText(goal)} подряд — достигнута!";

    public static string ConfirmDelete(string name) =>
        $"Удалить привычку «{name}»? Серия и прогресс будут потеряны.";
}