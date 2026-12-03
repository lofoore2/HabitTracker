using HabitTracker.ViewModels;

namespace HabitTracker.Pages;

public partial class AddHabitPage : ContentPage
{
    private readonly AddHabitViewModel _viewModel;

    public AddHabitPage(AddHabitViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        NameEntry.Unfocused += OnNameUnfocused;
    }

    private void OnNameUnfocused(object? sender, FocusEventArgs e) => _viewModel.OnNameUnfocused();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Shell.Current.Navigating += OnShellNavigating;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Shell.Current.Navigating -= OnShellNavigating;
    }

    // Системная «Назад» ведёт себя так же, как кнопка «Отмена»
    private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (_viewModel.AllowLeave)
            return;
        if (e.Source is not (ShellNavigationSource.Pop or ShellNavigationSource.PopToRoot))
            return;

        e.Cancel();
        if (await _viewModel.ConfirmLeaveAsync())   // метод защищён try/catch
        {
            _viewModel.AllowLeave = true;
            await Shell.Current.GoToAsync("..");
        }
    }
}