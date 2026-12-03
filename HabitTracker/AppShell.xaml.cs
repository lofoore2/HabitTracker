using HabitTracker.Pages;

namespace HabitTracker;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("add-habit", typeof(AddHabitPage));
    }

    // Журнал переходов — пригодится для проверки таблицы T1–T8
    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        System.Diagnostics.Debug.WriteLine(
            $"[NAV] {args.Source}: {args.Previous?.Location} -> {args.Current?.Location}");
    }
}