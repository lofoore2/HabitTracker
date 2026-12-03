namespace HabitTracker.Core;

public class HabitService : IHabitService
{
    public const int MaxHabits = 30;

    private readonly IHabitRepository _repository;
    private readonly IClock _clock;

    public HabitService(IHabitRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public Task<IReadOnlyList<Habit>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<Habit> AddAsync(NewHabit request)
    {
        var all = await _repository.GetAllAsync();

        if (all.Count >= MaxHabits)
            throw new HabitException(HabitErrorKind.LimitReached, HabitTexts.LimitReached);

        HabitValidator.Validate(request);
        string name = HabitValidator.NormalizeName(request.Name);

        foreach (var habit in all)
        {
            if (string.Equals(habit.Name, name, StringComparison.OrdinalIgnoreCase))
                throw new HabitException(HabitErrorKind.DuplicateName, HabitTexts.DuplicateName);
        }

        var newHabit = new Habit
        {
            Name = name,
            Description = (request.Description ?? string.Empty).Trim(),
            IconKey = request.IconKey,
            ColorKey = request.ColorKey,
            GoalDays = request.GoalDays,
            CreatedAt = _clock.Today          
        };

        newHabit.Id = await _repository.InsertAsync(newHabit);
        return newHabit;
    }

    public async Task<MarkResult> MarkCompletedTodayAsync(int habitId)
    {
        var habit = await _repository.GetByIdAsync(habitId);
        if (habit is null)
            throw new HabitException(HabitErrorKind.NotFound, HabitTexts.NotFound);

        var outcome = HabitRules.ApplyMark(habit, _clock.Today);

        
        if (outcome != MarkOutcome.AlreadyDoneToday)
            await _repository.UpdateAsync(habit);

        return new MarkResult(outcome, habit);
    }

    public async Task DeleteAsync(int habitId)
    {
        var habit = await _repository.GetByIdAsync(habitId);
        if (habit is null)
            throw new HabitException(HabitErrorKind.NotFound, HabitTexts.NotFound);
        await _repository.DeleteAsync(habitId);
    }

    public async Task<HabitStatistics> GetStatisticsAsync()
    {
        var all = await _repository.GetAllAsync();
        return HabitStatisticsCalculator.Calculate(all, _clock.Today);
    }
}