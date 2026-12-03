using System.Windows.Input;
using HabitTracker.Core;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public class StatisticsViewModel : PageViewModel
{
    private readonly IHabitService _service;
    private readonly INavigationService _navigation;
    private readonly Command _loadCommand;
    private readonly Command _addCommand;

    private HabitStatistics _stats = new(0, 0, 0, 0, 0, 0, Array.Empty<HabitProgressRow>());

    public StatisticsViewModel(IHabitService service, INavigationService navigation,
        IDialogService dialog) : base(dialog)
    {
        _service = service;
        _navigation = navigation;
        _loadCommand = new Command(async () => await RefreshAsync());
        _addCommand = new Command(async () => await AddAsync());
    }

    public int TotalHabits => _stats.TotalHabits;
    public int GoalsReached => _stats.GoalsReached;
    public string DoneTodayText => $"{_stats.DoneToday} из {_stats.TotalHabits}";
    public string AverageText => $"Средний прогресс: {_stats.AverageProgressPercent:F1} %";
    public string CurrentRecordText => $"Лучшая текущая серия: {HabitTexts.DaysText(_stats.LongestCurrentStreak)}";
    public string EverRecordText => $"Рекорд за всё время: {HabitTexts.DaysText(_stats.LongestEverStreak)}";
    public IReadOnlyList<HabitProgressRow> Rows => _stats.Rows;
    public bool HasData => _stats.TotalHabits > 0;
    public bool IsEmpty => !IsLoading && !HasError && _stats.TotalHabits == 0;
    public string EmptyText => HabitTexts.EmptyStats;

    public ICommand LoadCommand => _loadCommand;
    public ICommand AddCommand => _addCommand;

    public async Task RefreshAsync()
    {
        IsLoading = true;
        OnPropertyChanged(nameof(IsEmpty));
        await RunSafeAsync(async () =>
        {
            _stats = await _service.GetStatisticsAsync();
            OnPropertyChanged(string.Empty);
        }, HabitTexts.LoadFailed);
        IsLoading = false;
        OnPropertyChanged(nameof(IsEmpty));
    }

    private async Task AddAsync()
    {
        await _navigation.GoToHabitsAsync();
        await _navigation.GoToAddHabitAsync();
    }
}