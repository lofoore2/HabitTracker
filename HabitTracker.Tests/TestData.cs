using HabitTracker.Core;

namespace HabitTracker.Tests;


public static class TestData
{
    public static readonly DateTime Today = new DateTime(2027, 3, 10);

    public static Habit Habit(
        string name = "Пить воду",
        int goal = 21,
        int current = 0,
        int best = 0,
        DateTime? last = null)
        => new()
        {
            Name = name,
            GoalDays = goal,
            CurrentStreak = current,
            BestStreak = best,
            LastCompletedDate = last,
            IconKey = HabitIcons.Default,
            ColorKey = HabitColors.Default
        };

    public static NewHabit Request(
        string name = "Пить воду",
        string description = "",
        string icon = HabitIcons.Default,
        string color = HabitColors.Default,
        int goal = HabitGoals.Default)
        => new(name, description, icon, color, goal);
}