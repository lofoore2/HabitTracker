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

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Window is not null)
            Window.Resumed += OnWindowResumed;
        await _viewModel.LoadAsync();     
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Window is not null)
            Window.Resumed -= OnWindowResumed;   
    }

    
    private async void OnWindowResumed(object? sender, EventArgs e) => await _viewModel.LoadAsync();
}