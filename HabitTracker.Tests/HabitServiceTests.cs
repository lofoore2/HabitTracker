using HabitTracker.Core;
using HabitTracker.Tests.Doubles;

namespace HabitTracker.Tests;

public class HabitServiceTests
{
    private readonly FakeClock _clock = new();
    private readonly InMemoryHabitRepository _repository = new();
    private readonly HabitService _service;

    public HabitServiceTests() => _service = new HabitService(_repository, _clock);

    [Fact]
    public async Task AddAsync_SetsCreatedAtFromClock()
    {
        var habit = await _service.AddAsync(TestData.Request());
        Assert.Equal(_clock.Today, habit.CreatedAt);
        Assert.True(habit.Id > 0);
    }

    [Fact]
    public async Task AddAsync_SameNameDifferentCase_ThrowsDuplicate()
    {
        await _service.AddAsync(TestData.Request(name: "Пить воду"));
        var ex = await Assert.ThrowsAsync<HabitException>(
            () => _service.AddAsync(TestData.Request(name: "пить воду")));
        Assert.Equal(HabitErrorKind.DuplicateName, ex.Kind);
    }

    [Fact]
    public async Task AddAsync_ThirtyFirst_ThrowsLimit()
    {
        for (int i = 0; i < 30; i++)
            await _service.AddAsync(TestData.Request(name: $"Привычка {i}"));

        var ex = await Assert.ThrowsAsync<HabitException>(
            () => _service.AddAsync(TestData.Request(name: "Лишняя")));
        Assert.Equal(HabitErrorKind.LimitReached, ex.Kind);
    }

    [Fact]
    public async Task Mark_FirstTime_SeriesIsOne()
    {
        var habit = await _service.AddAsync(TestData.Request());
        var result = await _service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(1, result.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_TwiceSameDay_AlreadyDone()
    {
        var habit = await _service.AddAsync(TestData.Request());
        await _service.MarkCompletedTodayAsync(habit.Id);
        var result = await _service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(MarkOutcome.AlreadyDoneToday, result.Outcome);
        Assert.Equal(1, result.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_NextDay_SeriesGrows()
    {
        var habit = await _service.AddAsync(TestData.Request());
        await _service.MarkCompletedTodayAsync(habit.Id);
        _clock.Today = _clock.Today.AddDays(1);
        var result = await _service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(2, result.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_SkipDay_SeriesRestarts()
    {
        var habit = await _service.AddAsync(TestData.Request());
        await _service.MarkCompletedTodayAsync(habit.Id);
        _clock.Today = _clock.Today.AddDays(2);
        var result = await _service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(1, result.Habit.CurrentStreak);
        Assert.Equal(1, result.Habit.BestStreak);
    }

    [Fact]
    public async Task Mark_GoalReached_OnlyOnce()
    {
        var habit = await _service.AddAsync(TestData.Request(goal: 7));
        var outcome = MarkOutcome.Completed;

        for (int day = 0; day < 7; day++)
        {
            _clock.Today = TestData.Today.AddDays(day);
            outcome = (await _service.MarkCompletedTodayAsync(habit.Id)).Outcome;
        }
        Assert.Equal(MarkOutcome.GoalReached, outcome);

        _clock.Today = _clock.Today.AddDays(1);
        outcome = (await _service.MarkCompletedTodayAsync(habit.Id)).Outcome;
        Assert.Equal(MarkOutcome.Completed, outcome);
    }

    [Fact]
    public async Task Mark_MissingHabit_ThrowsNotFound()
    {
        var ex = await Assert.ThrowsAsync<HabitException>(() => _service.MarkCompletedTodayAsync(999));
        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task Mark_ClockMovedBack_ThrowsAndKeepsData()
    {
        var habit = await _service.AddAsync(TestData.Request());
        await _service.MarkCompletedTodayAsync(habit.Id);
        _clock.Today = _clock.Today.AddDays(-1);

        var ex = await Assert.ThrowsAsync<HabitException>(() => _service.MarkCompletedTodayAsync(habit.Id));
        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);

        var stored = await _repository.GetByIdAsync(habit.Id);
        Assert.Equal(1, stored!.CurrentStreak);
    }

    [Fact]
    public async Task DeleteAsync_RemovesHabit()
    {
        var habit = await _service.AddAsync(TestData.Request());
        await _service.DeleteAsync(habit.Id);
        Assert.Empty(await _service.GetAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingHabit_ThrowsNotFound()
    {
        var ex = await Assert.ThrowsAsync<HabitException>(() => _service.DeleteAsync(999));
        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task GetAllAsync_StorageFailure_ThrowsStorageKind()
    {
        var service = new HabitService(new FailingHabitRepository(), _clock);
        var ex = await Assert.ThrowsAsync<HabitException>(() => service.GetAllAsync());
        Assert.Equal(HabitErrorKind.Storage, ex.Kind);
    }
}