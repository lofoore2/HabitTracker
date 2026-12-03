namespace HabitTracker.Core;


public sealed record NewHabit(string Name,
    string Description,
    string IconKey,
    string ColorKey,
    int GoalDays);


public sealed record PickerOption(string Key, string Title);

public enum MarkOutcome
{
    Completed,          // серия увеличена
    GoalReached,        // серия впервые стала равна цели
    AlreadyDoneToday    // сегодня уже отмечено
}

public sealed record MarkResult(MarkOutcome Outcome, Habit Habit);


public sealed record HabitProgressRow(
    int Id, string Name, string Glyph, string ColorHex,
    int EffectiveStreak, int GoalDays, double Progress,
    bool IsDoneToday, bool IsGoalReached)
{
    public string ProgressText => $"{EffectiveStreak} из {GoalDays}";
    public string PercentText => $"{Math.Round(Progress * 100)} %";
}


public sealed record HabitStatistics(
    int TotalHabits,
    int DoneToday,                  // отмечено сегодня
    int GoalsReached,               // привычек, у которых цель достигнута
    double AverageProgressPercent,  // среднее по привычкам, 0..100, округление до 1 знака
    int LongestCurrentStreak,       // максимальная эффективная серия
    int LongestEverStreak,          // максимальное значение BestStreak
    IReadOnlyList<HabitProgressRow> Rows);