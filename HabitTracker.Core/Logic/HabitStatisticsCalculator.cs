namespace HabitTracker.Core;

public static class HabitStatisticsCalculator
{
    public static HabitStatistics Calculate(IReadOnlyList<Habit> habits, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habits);

        var rows = new List<HabitProgressRow>();
        int doneToday = 0, goalsReached = 0, longestCurrent = 0, longestEver = 0;
        double progressSum = 0;

        foreach (var habit in habits)
        {
            int streak = HabitRules.EffectiveStreak(habit, today);
            double progress = HabitRules.Progress(streak, habit.GoalDays);
            bool done = HabitRules.IsDoneToday(habit, today);
            bool reached = streak >= habit.GoalDays;

            rows.Add(new HabitProgressRow(habit.Id, habit.Name,
                HabitIcons.GetGlyph(habit.IconKey), HabitColors.GetHex(habit.ColorKey),
                streak, habit.GoalDays, progress, done, reached));

            if (done) doneToday++;
            if (reached) goalsReached++;
            if (streak > longestCurrent) longestCurrent = streak;
            if (habit.BestStreak > longestEver) longestEver = habit.BestStreak;
            progressSum += progress;
        }

        double average = habits.Count == 0
            ? 0
            : Math.Round(progressSum * 100 / habits.Count, 1);

        var ordered = rows
            .OrderByDescending(r => r.Progress)
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new HabitStatistics(habits.Count, doneToday, goalsReached,
            average, longestCurrent, longestEver, ordered);
    }
}