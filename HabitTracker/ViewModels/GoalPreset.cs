namespace HabitTracker.ViewModels;


public class GoalPreset : BaseViewModel
{
    private bool _isActive;

    public GoalPreset(int days)
    {
        Days = days;
        Label = days.ToString();
    }

    public int Days { get; }
    public string Label { get; }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }
}