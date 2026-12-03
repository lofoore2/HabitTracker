using System.Collections.ObjectModel;
using System.Windows.Input;
using HabitTracker.Core;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public class HabitsViewModel : PageViewModel
{
    private readonly IHabitService _service;
    private readonly INavigationService _navigation;
    private readonly IClock _clock;
    private readonly AppState _state;

    private readonly Command _loadCommand;
    private readonly Command _addCommand;
    private readonly Command<HabitCardModel> _markCommand;
    private readonly Command<HabitCardModel> _deleteCommand;

    private bool _isNavigating;
    private string _summaryText = string.Empty;

    public HabitsViewModel(IHabitService service, INavigationService navigation,
        IDialogService dialog, IClock clock, AppState state) : base(dialog)
    {
        _service = service;
        _navigation = navigation;
        _clock = clock;
        _state = state;

        _loadCommand = new Command(async () => await LoadAsync());
        _addCommand = new Command(async () => await AddAsync(), () => !_isNavigating);
        _markCommand = new Command<HabitCardModel>(async card => await MarkAsync(card));
        _deleteCommand = new Command<HabitCardModel>(async card => await DeleteAsync(card));

        Habits.CollectionChanged += (_, _) => NotifyListState();
    }

    public ObservableCollection<HabitCardModel> Habits { get; } = new();

    public ICommand LoadCommand => _loadCommand;
    public ICommand AddCommand => _addCommand;
    public ICommand MarkCommand => _markCommand;
    public ICommand DeleteCommand => _deleteCommand;

    public string SummaryText
    {
        get => _summaryText;
        private set
        {
            if (SetProperty(ref _summaryText, value))
                OnPropertyChanged(nameof(HasSummary));
        }
    }

    public bool HasSummary => SummaryText.Length > 0;
    public bool HasHabits => Habits.Count > 0;

   
    public bool IsEmpty => !IsLoading && !HasError && Habits.Count == 0;

    public string EmptyText => HabitTexts.EmptyList;

    private void NotifyListState()
    {
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(HasHabits));
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        NotifyListState();
        await RunSafeAsync(async () =>
        {
            var habits = await _service.GetAllAsync();
            var sorted = HabitSorter.Sort(habits, _clock.Today);

            Habits.Clear();
            foreach (var habit in sorted)
                Habits.Add(new HabitCardModel(habit, _clock.Today));

            UpdateSummary();

            if (_state.PendingStatus is { } message)
            {
                ShowStatus(message);
                _state.PendingStatus = null;
            }
        }, HabitTexts.LoadFailed);
        IsLoading = false;
        NotifyListState();
    }

    private async Task AddAsync()
    {
        if (_isNavigating)
            return;
        _isNavigating = true;
        _addCommand.ChangeCanExecute();
        try
        {
            await _navigation.GoToAddHabitAsync();
        }
        finally
        {
            _isNavigating = false;
            _addCommand.ChangeCanExecute();
        }
    }

    private async Task MarkAsync(HabitCardModel? card)
    {
        if (card is null || !card.CanMark)
            return;

        card.IsBusy = true;
        var error = await RunSafeAsync(async () =>
        {
            var result = await _service.MarkCompletedTodayAsync(card.Id);
            card.Update(result.Habit, _clock.Today);
            Resort();
            UpdateSummary();

            if (result.Outcome == MarkOutcome.AlreadyDoneToday)
                ShowStatus(HabitTexts.AlreadyDone);
            else if (result.Outcome == MarkOutcome.GoalReached)
                await Dialog.AlertAsync("Поздравляем!", HabitTexts.GoalReached(card.Name, card.GoalDays));
            else
                ShowStatus(HabitTexts.Marked(result.Habit.CurrentStreak));
        });
        card.IsBusy = false;

        if (error == HabitErrorKind.NotFound)
            await LoadAsync();
        NotifyListState();
    }

    private async Task DeleteAsync(HabitCardModel? card)
    {
        if (card is null)
            return;

        bool confirmed = await Dialog.ConfirmAsync("Удалить привычку?",
            HabitTexts.ConfirmDelete(card.Name), "Удалить", "Отмена");
        if (!confirmed)
            return;

        var error = await RunSafeAsync(async () =>
        {
            await _service.DeleteAsync(card.Id);
            Habits.Remove(card);
            UpdateSummary();
            ShowStatus(HabitTexts.Deleted(card.Name));
        });

        if (error == HabitErrorKind.NotFound)
            await LoadAsync();
        NotifyListState();
    }

    private void UpdateSummary()
    {
        if (Habits.Count == 0)
        {
            SummaryText = string.Empty;
            return;
        }
        int done = Habits.Count(c => c.IsDoneToday);
        SummaryText = HabitTexts.Summary(done, Habits.Count);
    }

    
    private void Resort()
    {
        var ordered = HabitSorter.Sort(Habits.Select(c => c.Source).ToList(), _clock.Today);
        for (int target = 0; target < ordered.Count; target++)
        {
            int current = Habits.IndexOf(Habits.First(c => c.Id == ordered[target].Id));
            if (current != target)
                Habits.Move(current, target);
        }
    }
}