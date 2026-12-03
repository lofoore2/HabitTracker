namespace HabitTracker.Core;

public static class HabitSorter
{
    
    public static IReadOnlyList<Habit> Sort(IEnumerable<Habit> habits, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habits);
        return habits
            .OrderBy(h => HabitRules.IsDoneToday(h, today))
            .ThenByDescending(h => HabitRules.EffectiveStreak(h, today))
            .ThenBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}