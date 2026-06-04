using System;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectManagementApp.Data;
using ProjectManagementApp.Services;
using ProjectManagementApp.ViewModels;
using ProjectManagementApp.Views;
namespace ProjectManagementApp;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    public static string AppDataFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ProjectManagementApp");
    public static string PhotosFolder { get; } = Path.Combine(AppDataFolder, "photos");
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (s, ex) =>
        {
            System.Windows.MessageBox.Show(ex.Exception.ToString(), "ERROR");
            ex.Handled = true;
        };
        Directory.CreateDirectory(AppDataFolder);
        Directory.CreateDirectory(PhotosFolder);
        // ---------- Dependency Injection ----------
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite($"Data Source={Path.Combine(AppDataFolder, "app.db")}"),
            ServiceLifetime.Singleton);
        services.AddSingleton<LocalizationManager>(_ => LocalizationManager.Instance);
        services.AddSingleton<ThemeManager>();
        services.AddSingleton<SessionService>();
        services.AddSingleton<EmailService>();
        services.AddTransient<AuthService>();
        // View-models
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<ForgotPasswordViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<ProjectsViewModel>();
        services.AddTransient<TasksViewModel>();
        services.AddTransient<NotesViewModel>();
        services.AddTransient<CalendarViewModel>();
        services.AddTransient<TeamViewModel>();
        services.AddTransient<SettingsViewModel>();
        Services = services.BuildServiceProvider();
        // ---------- Database init ----------
        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            DbMigrator.EnsureSchema(db);
            DbInitializer.Seed(db);
        }
        // ---------- Theme & culture ----------
        LocalizationManager.Instance.SetLanguage(AppSettings.DefaultLanguage);
        var theme = Services.GetRequiredService<ThemeManager>();
        theme.SetAccent(AppSettings.DefaultAccent);
        theme.Apply(AppSettings.DefaultTheme);
        // ---------- Start at LoginWindow ----------
        var login = new LoginWindow { DataContext = Services.GetRequiredService<LoginViewModel>() };
        login.Show();
    }
}
internal static class AppSettings
{
    public static string DefaultLanguage { get; set; } = "en";
    public static string DefaultTheme { get; set; } = "Light";
    public static string DefaultAccent { get; set; } = "Indigo";
}
