using HabitTracker.Core;

namespace HabitTracker.Tests.Doubles;

// Fake: рабочая подмена хранилища, список в памяти
public class InMemoryHabitRepository : IHabitRepository
{
    private readonly List<Habit> _habits = new();
    private int _nextId = 1;

    public Task<IReadOnlyList<Habit>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<Habit>>(_habits.ToList());

    public Task<Habit?> GetByIdAsync(int id)
        => Task.FromResult(_habits.FirstOrDefault(h => h.Id == id));

    public Task<int> InsertAsync(Habit habit)
    {
        habit.Id = _nextId++;
        _habits.Add(habit);
        return Task.FromResult(habit.Id);
    }

    public Task UpdateAsync(Habit habit)
    {
        int index = _habits.FindIndex(h => h.Id == habit.Id);
        if (index >= 0)
            _habits[index] = habit;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _habits.RemoveAll(h => h.Id == id);
        return Task.CompletedTask;
    }
}