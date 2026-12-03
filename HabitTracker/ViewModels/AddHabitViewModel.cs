using System.Diagnostics;
using System.Windows.Input;
using HabitTracker.Core;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public class AddHabitViewModel : PageViewModel
{
    private readonly IHabitService _service;
    private readonly INavigationService _navigation;
    private readonly AppState _state;

    private readonly Command _saveCommand;
    private readonly Command _cancelCommand;
    private readonly Command<string> _stepGoalCommand;
    private readonly Command<GoalPreset> _selectPresetCommand;

    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _nameError = string.Empty;
    private string _descriptionError = string.Empty;
    private string _goalError = string.Empty;
    private string _goalText = HabitGoals.Default.ToString();
    private int _goalDays = HabitGoals.Default;
    private PickerOption _selectedIcon;
    private PickerOption _selectedColor;

    private bool _nameTouched;
    private bool _saveAttempted;
    private bool _isSaving;

    public AddHabitViewModel(IHabitService service, INavigationService navigation,
        IDialogService dialog, AppState state) : base(dialog)
    {
        _service = service;
        _navigation = navigation;
        _state = state;

        _selectedIcon = HabitIcons.Options.First(o => o.Key == HabitIcons.Default);
        _selectedColor = HabitColors.Options.First(o => o.Key == HabitColors.Default);

        Presets = HabitGoals.Presets.Select(d => new GoalPreset(d)).ToList();
        SyncPresets();

        _saveCommand = new Command(async () => await SaveAsync(), () => !_isSaving && !HasGoalError);
        _cancelCommand = new Command(async () => await CancelAsync());
        _stepGoalCommand = new Command<string>(StepGoal);
        _selectPresetCommand = new Command<GoalPreset>(SelectPreset);
    }

    public IReadOnlyList<PickerOption> Icons => HabitIcons.Options;
    public IReadOnlyList<PickerOption> Colors => HabitColors.Options;
    public IReadOnlyList<GoalPreset> Presets { get; }

    public ICommand SaveCommand => _saveCommand;
    public ICommand CancelCommand => _cancelCommand;
    public ICommand StepGoalCommand => _stepGoalCommand;
    public ICommand SelectPresetCommand => _selectPresetCommand;

    public string GoalRangeHint => $"Можно выбрать любое число от {HabitGoals.Min} до {HabitGoals.Max}";

    public string Name
    {
        get => _name;
        set
        {
            if (!SetProperty(ref _name, value ?? string.Empty))
                return;
            OnPropertyChanged(nameof(HasChanges));
            if (_nameTouched || _saveAttempted)
                ValidateName();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value ?? string.Empty))
                OnPropertyChanged(nameof(HasChanges));
        }
    }

    public PickerOption SelectedIcon
    {
        get => _selectedIcon;
        set
        {
            if (SetProperty(ref _selectedIcon, value))
                OnPropertyChanged(nameof(HasChanges));
        }
    }

    public PickerOption SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (SetProperty(ref _selectedColor, value))
                OnPropertyChanged(nameof(HasChanges));
        }
    }

    
    public string GoalText
    {
        get => _goalText;
        set
        {
            var text = value ?? string.Empty;
            if (!SetProperty(ref _goalText, text))
                return;

            if (int.TryParse(text.Trim(), out int days) && HabitGoals.IsValid(days))
            {
                _goalDays = days;
                OnPropertyChanged(nameof(GoalDays));
                OnPropertyChanged(nameof(GoalLabel));
                GoalError = string.Empty;
                SyncPresets();
            }
            else
            {
                GoalError = HabitTexts.BadGoal;
            }

            OnPropertyChanged(nameof(HasChanges));
            _saveCommand.ChangeCanExecute();
        }
    }

    public int GoalDays => _goalDays;

    public string GoalLabel => HabitTexts.DaysText(_goalDays);

    public string GoalError
    {
        get => _goalError;
        private set
        {
            if (SetProperty(ref _goalError, value))
                OnPropertyChanged(nameof(HasGoalError));
        }
    }

    public bool HasGoalError => GoalError.Length > 0;

    public string NameError
    {
        get => _nameError;
        private set
        {
            if (SetProperty(ref _nameError, value))
                OnPropertyChanged(nameof(HasNameError));
        }
    }

    public string DescriptionError
    {
        get => _descriptionError;
        private set
        {
            if (SetProperty(ref _descriptionError, value))
                OnPropertyChanged(nameof(HasDescriptionError));
        }
    }

    public bool HasNameError => NameError.Length > 0;
    public bool HasDescriptionError => DescriptionError.Length > 0;

    public bool HasChanges => Name.Length > 0 || Description.Length > 0
        || SelectedIcon.Key != HabitIcons.Default
        || SelectedColor.Key != HabitColors.Default
        || _goalDays != HabitGoals.Default;

    public bool AllowLeave { get; set; }

    private void StepGoal(string? direction)
    {
        int delta = direction == "-" ? -1 : 1;
        SetGoal(HabitGoals.Clamp(_goalDays + delta));
    }

    private void SelectPreset(GoalPreset? preset)
    {
        if (preset is null)
            return;
        SetGoal(preset.Days);
    }

    private void SetGoal(int days)
    {
        GoalText = days.ToString();
    }

    private void SyncPresets()
    {
        foreach (var preset in Presets)
            preset.IsActive = preset.Days == _goalDays;
    }

    public void OnNameUnfocused()
    {
        _nameTouched = true;
        ValidateName();
    }

    private void ValidateName()
    {
        string name = HabitValidator.NormalizeName(Name);

        if (name.Length == 0)
            NameError = _saveAttempted ? HabitTexts.NameRequired : string.Empty;
        else if (name.Length < HabitValidator.MinNameLength)
            NameError = HabitTexts.NameTooShort;
        else if (name.Length > HabitValidator.MaxNameLength)
            NameError = HabitTexts.NameTooLong;
        else
            NameError = string.Empty;
    }

    protected override void ShowFieldErrors(HabitException ex)
    {
        _nameTouched = true;
        _saveAttempted = true;
        NameError = ex.Kind == HabitErrorKind.DuplicateName
            ? HabitTexts.DuplicateName
            : ex.FieldErrors.GetValueOrDefault("Name", string.Empty);
        DescriptionError = ex.FieldErrors.GetValueOrDefault("Description", string.Empty);
        GoalError = ex.FieldErrors.GetValueOrDefault("GoalDays", string.Empty);
    }

    private async Task SaveAsync()
    {
        _nameTouched = true;
        _saveAttempted = true;
        ValidateName();
        if (HasNameError || HasGoalError)
            return;

        SetSaving(true);
        await RunSafeAsync(async () =>
        {
            var habit = await _service.AddAsync(new NewHabit(
                Name, Description, SelectedIcon.Key, SelectedColor.Key, _goalDays));

            _state.PendingStatus = HabitTexts.Added(habit.Name);
            AllowLeave = true;
            await _navigation.GoBackAsync();
        });
        SetSaving(false);
    }

    private void SetSaving(bool value)
    {
        _isSaving = value;
        IsLoading = value;
        _saveCommand.ChangeCanExecute();
    }

    private async Task CancelAsync()
    {
        if (await ConfirmLeaveAsync())
        {
            AllowLeave = true;
            await _navigation.GoBackAsync();
        }
    }

    public async Task<bool> ConfirmLeaveAsync()
    {
        if (AllowLeave || !HasChanges)
            return true;
        try
        {
            return await Dialog.ConfirmAsync("Отменить ввод?", HabitTexts.CancelInput,
                "Отменить ввод", "Продолжить");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return true;
        }
    }
}