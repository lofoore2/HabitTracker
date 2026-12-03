using System.Diagnostics;
using HabitTracker.Core;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;


public abstract class PageViewModel : BaseViewModel
{
    private readonly IDialogService _dialog;
    private CancellationTokenSource? _statusCts;
    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private string _statusMessage = string.Empty;

    protected PageViewModel(IDialogService dialog) => _dialog = dialog;
    protected IDialogService Dialog => _dialog;

    public bool IsLoading
    {
        get => _isLoading;
        protected set => SetProperty(ref _isLoading, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        protected set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => ErrorMessage.Length > 0;

    public string StatusMessage
    {
        get => _statusMessage;
        protected set
        {
            if (SetProperty(ref _statusMessage, value))
                OnPropertyChanged(nameof(HasStatus));
        }
    }

    public bool HasStatus => StatusMessage.Length > 0;
    
    protected async Task<HabitErrorKind?> RunSafeAsync(Func<Task> action,
        string storageError = HabitTexts.SaveFailed)
    {
        ErrorMessage = string.Empty;
        try
        {
            await action();
            return null;
        }
        catch (HabitException ex)
        {
            switch (ex.Kind)
            {
                case HabitErrorKind.ValidationFailed:
                case HabitErrorKind.DuplicateName:
                    ShowFieldErrors(ex);
                    break;
                case HabitErrorKind.LimitReached:
                    await _dialog.AlertAsync("Лимит привычек", HabitTexts.LimitReached);
                    break;
                case HabitErrorKind.ClockMovedBack:
                    await _dialog.AlertAsync("Неверная дата", HabitTexts.ClockBack);
                    break;
                case HabitErrorKind.NotFound:
                    ShowStatus(HabitTexts.NotFound);
                    break;
                default:
                    Debug.WriteLine($"[VM] {ex}");
                    ErrorMessage = storageError;
                    break;
            }
            return ex.Kind;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Непредвиденная ошибка: {ex}");
            ErrorMessage = storageError;
            return HabitErrorKind.Storage;
        }
    }

    
    protected virtual void ShowFieldErrors(HabitException ex)
        => ErrorMessage = HabitTexts.SaveFailed;

    
    protected void ShowStatus(string text)
    {
        _statusCts?.Cancel();
        _statusCts = new CancellationTokenSource();
        StatusMessage = text;
        _ = HideStatusAsync(_statusCts.Token);
    }

    private async Task HideStatusAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(3000, token);
            StatusMessage = string.Empty;
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Debug.WriteLine(ex); }
    }
}