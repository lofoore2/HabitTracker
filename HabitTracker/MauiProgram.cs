using Microsoft.Extensions.Logging;
using HabitTracker.Core;
using HabitTracker.Data;
using HabitTracker.Pages;
using HabitTracker.Services;
using HabitTracker.ViewModels;

namespace HabitTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        SQLitePCL.Batteries_V2.Init();      // нативный SQLite — до создания приложения

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ---- Core ----
        builder.Services.AddSingleton<IClock, SystemClock>();
        builder.Services.AddSingleton<IHabitRepository, SqliteHabitRepository>();
        builder.Services.AddSingleton<IHabitService, HabitService>();

        // ---- Службы приложения ----
        builder.Services.AddSingleton<IDialogService, DialogService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<AppState>();

        // ---- ViewModel ----
        builder.Services.AddTransient<HabitsViewModel>();
        builder.Services.AddTransient<AddHabitViewModel>();
        builder.Services.AddTransient<StatisticsViewModel>();

        // ---- Страницы ----
        builder.Services.AddTransient<HabitsPage>();
        builder.Services.AddTransient<AddHabitPage>();
        builder.Services.AddTransient<StatisticsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}