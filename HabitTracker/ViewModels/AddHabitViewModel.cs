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

    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _nameError = string.Empty;
    private string _descriptionError = string.Empty;
    private PickerOption _selectedIcon;
    private PickerOption _selectedColor;
    private PickerOption _selectedGoal;
    private bool _nameTouched;
    private bool _isSaving;

    public AddHabitViewModel(IHabitService service, INavigationService navigation,
        IDialogService dialog, AppState state) : base(dialog)
    {
        _service = service;
        _navigation = navigation;
        _state = state;

        _selectedIcon = HabitIcons.Options.First(o => o.Key == HabitIcons.Default);
        _selectedColor = HabitColors.Options.First(o => o.Key == HabitColors.Default);
        _selectedGoal = HabitGoals.Options.First(o => o.Key == HabitGoals.Default.ToString());

        _saveCommand = new Command(async () => await SaveAsync(), () => !_isSaving);
        _cancelCommand = new Command(async () => await CancelAsync());
    }

    public IReadOnlyList<PickerOption> Icons => HabitIcons.Options;
    public IReadOnlyList<PickerOption> Colors => HabitColors.Options;
    public IReadOnlyList<PickerOption> Goals => HabitGoals.Options;

    public ICommand SaveCommand => _saveCommand;
    public ICommand CancelCommand => _cancelCommand;

    public string Name
    {
        get => _name;
        set
        {
            if (!SetProperty(ref _name, value ?? string.Empty))
                return;
            OnPropertyChanged(nameof(NameCounter));
            OnPropertyChanged(nameof(PreviewName));
            OnPropertyChanged(nameof(HasChanges));
            if (_nameTouched)
                ValidateName();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (!SetProperty(ref _description, value ?? string.Empty))
                return;
            OnPropertyChanged(nameof(DescriptionCounter));
            OnPropertyChanged(nameof(HasChanges));
        }
    }

    public PickerOption SelectedIcon
    {
        get => _selectedIcon;
        set
        {
            if (!SetProperty(ref _selectedIcon, value))
                return;
            OnPropertyChanged(nameof(PreviewGlyph));
            OnPropertyChanged(nameof(HasChanges));
        }
    }

    public PickerOption SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (!SetProperty(ref _selectedColor, value))
                return;
            OnPropertyChanged(nameof(PreviewColorHex));
            OnPropertyChanged(nameof(HasChanges));
        }
    }

    public PickerOption SelectedGoal
    {
        get => _selectedGoal;
        set
        {
            if (SetProperty(ref _selectedGoal, value))
                OnPropertyChanged(nameof(HasChanges));
        }
    }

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
    public string NameCounter => $"Введено {Name.Length} из 50";
    public string DescriptionCounter => $"Введено {Description.Length} из 200";
    public string PreviewName => Name.Trim().Length == 0 ? "Название привычки" : Name.Trim();
    public string PreviewGlyph => HabitIcons.GetGlyph(SelectedIcon.Key);
    public string PreviewColorHex => HabitColors.GetHex(SelectedColor.Key);

    public bool HasChanges => Name.Length > 0 || Description.Length > 0
        || SelectedIcon.Key != HabitIcons.Default
        || SelectedColor.Key != HabitColors.Default
        || SelectedGoal.Key != HabitGoals.Default.ToString();

   
    public bool AllowLeave { get; set; }

    
    public void OnNameUnfocused()
    {
        _nameTouched = true;
        ValidateName();
    }

    private void ValidateName()
    {
        string name = HabitValidator.NormalizeName(Name);
        if (name.Length == 0)
            NameError = HabitTexts.NameRequired;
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
        NameError = ex.Kind == HabitErrorKind.DuplicateName
            ? HabitTexts.DuplicateName
            : ex.FieldErrors.GetValueOrDefault("Name", string.Empty);
        DescriptionError = ex.FieldErrors.GetValueOrDefault("Description", string.Empty);
    }

    private async Task SaveAsync()
    {
        _nameTouched = true;
        ValidateName();
        if (HasNameError)
            return;

        SetSaving(true);
        await RunSafeAsync(async () =>
        {
            var habit = await _service.AddAsync(new NewHabit(
                Name, Description, SelectedIcon.Key, SelectedColor.Key, int.Parse(SelectedGoal.Key)));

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