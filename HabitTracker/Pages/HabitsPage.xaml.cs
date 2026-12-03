using HabitTracker.ViewModels;

namespace HabitTracker.Pages;

public partial class HabitsPage : ContentPage
{
    private readonly HabitsViewModel _viewModel;

    public HabitsPage(HabitsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Страница вкладки переиспользуется, поэтому данные читаем при каждом показе
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Window is not null)
            Window.Resumed += OnWindowResumed;
        await _viewModel.LoadAsync();     // метод защищён RunSafeAsync
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Window is not null)
            Window.Resumed -= OnWindowResumed;   // отписка обязательна
    }

    // Возврат из фона: могла смениться дата
    private async void OnWindowResumed(object? sender, EventArgs e) => await _viewModel.LoadAsync();
}