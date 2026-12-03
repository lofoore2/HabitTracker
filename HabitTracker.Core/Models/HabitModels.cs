namespace HabitTracker.Core;


public sealed record NewHabit(string Name, string Description, string IconKey, string ColorKey, int GoalDays);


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
    int DoneToday,
    int GoalsReached,
    double AverageProgressPercent,
    int LongestCurrentStreak,
    int LongestEverStreak,
    IReadOnlyList<HabitProgressRow> Rows);