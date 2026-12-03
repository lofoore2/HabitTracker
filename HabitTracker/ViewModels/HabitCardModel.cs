using HabitTracker.Core;

namespace HabitTracker.ViewModels;

// Карточка — вычисленное представление Habit на сегодняшнюю дату
public class HabitCardModel : BaseViewModel
{
    private int _effectiveStreak;
    private bool _isDoneToday;
    private bool _isStreakBroken;
    private bool _isBusy;

    public HabitCardModel(Habit habit, DateTime today)
    {
        Id = habit.Id;
        Name = habit.Name;
        GoalDays = habit.GoalDays;
        Glyph = HabitIcons.GetGlyph(habit.IconKey);
        ColorHex = HabitColors.GetHex(habit.ColorKey);
        Source = habit;
        Update(habit, today);
    }

    public int Id { get; }
    public string Name { get; }
    public string Glyph { get; }
    public string ColorHex { get; }
    public int GoalDays { get; }
    public Habit Source { get; private set; }

    public int EffectiveStreak
    {
        get => _effectiveStreak;
        private set
        {
            if (!SetProperty(ref _effectiveStreak, value))
                return;
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(StreakText));
            OnPropertyChanged(nameof(IsGoalReached));
        }
    }

    public bool IsDoneToday
    {
        get => _isDoneToday;
        private set
        {
            if (!SetProperty(ref _isDoneToday, value))
                return;
            OnPropertyChanged(nameof(ButtonText));
            OnPropertyChanged(nameof(CanMark));
        }
    }

    public bool IsStreakBroken
    {
        get => _isStreakBroken;
        private set
        {
            if (SetProperty(ref _isStreakBroken, value))
                OnPropertyChanged(nameof(StreakText));
        }
    }

    // Занятость своя у каждой карточки: иначе блокировались бы все кнопки сразу
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                OnPropertyChanged(nameof(CanMark));
        }
    }

    public double Progress => HabitRules.Progress(EffectiveStreak, GoalDays);
    public string ProgressText => $"{EffectiveStreak} из {GoalDays} дн.";
    public bool IsGoalReached => EffectiveStreak >= GoalDays;
    public bool CanMark => !IsDoneToday && !IsBusy;
    public string ButtonText => IsDoneToday ? "Выполнено сегодня ✓" : "Отметить сегодня";

    public string StreakText => IsStreakBroken
        ? HabitTexts.StreakBroken
        : HabitTexts.StreakText(EffectiveStreak);

    public void Update(Habit habit, DateTime today)
    {
        Source = habit;
        EffectiveStreak = HabitRules.EffectiveStreak(habit, today);
        IsDoneToday = HabitRules.IsDoneToday(habit, today);
        IsStreakBroken = HabitRules.IsStreakBroken(habit, today);
    }
}