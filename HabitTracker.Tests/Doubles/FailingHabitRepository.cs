using HabitTracker.Core;

namespace HabitTracker.Tests.Doubles;


public class FailingHabitRepository : IHabitRepository
{
    private static HabitException Fail() =>
        new(HabitErrorKind.Storage, HabitTexts.LoadFailed, inner: new IOException("нет доступа к файлу"));

    public Task<IReadOnlyList<Habit>> GetAllAsync() => throw Fail();
    public Task<Habit?> GetByIdAsync(int id) => throw Fail();
    public Task<int> InsertAsync(Habit habit) => throw Fail();
    public Task UpdateAsync(Habit habit) => throw Fail();
    public Task DeleteAsync(int id) => throw Fail();
}