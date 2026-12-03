namespace HabitTracker.Core;


public interface IClock
{
    DateTime Today { get; }
}

public class SystemClock : IClock
{
    public DateTime Today => DateTime.Today;
}

public interface IHabitRepository
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task<int> InsertAsync(Habit habit);
    Task UpdateAsync(Habit habit);
    Task DeleteAsync(int id);
}

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit> AddAsync(NewHabit request);
    Task<MarkResult> MarkCompletedTodayAsync(int habitId);
    Task DeleteAsync(int habitId);
    Task<HabitStatistics> GetStatisticsAsync();
}