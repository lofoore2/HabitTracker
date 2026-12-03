using SQLite;

namespace HabitTracker.Core;

[Table("Habits")]
public class Habit
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public string IconKey { get; set; } = HabitIcons.Default;
    public string ColorKey { get; set; } = HabitColors.Default;
    public int GoalDays { get; set; } = HabitGoals.Default;
    public int CurrentStreak { get; set; }
    public int BestStreak { get; set; }
    public DateTime? LastCompletedDate { get; set; }
    public DateTime CreatedAt { get; set; }
}