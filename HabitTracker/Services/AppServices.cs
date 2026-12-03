namespace HabitTracker.Services;

public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
    Task AlertAsync(string title, string message, string close = "OK");
}

public interface INavigationService
{
    Task GoToAddHabitAsync();
    Task GoBackAsync();
    Task GoToHabitsAsync();
}

// Сообщение, которое переживает переход между страницами (N01)
public class AppState
{
    public string? PendingStatus { get; set; }
}

public class DialogService : IDialogService
{
    private readonly SemaphoreSlim _gate = new(1, 1);   // не больше одного диалога
    private static Page CurrentPage => Application.Current!.Windows[0].Page!;

    public async Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        await _gate.WaitAsync();
        try { return await CurrentPage.DisplayAlertAsync(title, message, accept, cancel); }
        finally { _gate.Release(); }
    }

    public async Task AlertAsync(string title, string message, string close = "OK")
    {
        await _gate.WaitAsync();
        try { await CurrentPage.DisplayAlertAsync(title, message, close); }
        finally { _gate.Release(); }
    }
}

public class NavigationService : INavigationService
{
    public Task GoToAddHabitAsync() => Shell.Current.GoToAsync("add-habit");
    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
    public Task GoToHabitsAsync() => Shell.Current.GoToAsync("//habits");
}