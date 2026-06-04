using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Services;
using ProjectManagementApp.Views;
namespace ProjectManagementApp.ViewModels;
public class MainViewModel : ViewModelBase
{
    private readonly SessionService _session;
    private readonly ThemeManager _theme;
    public MainViewModel(SessionService session, ThemeManager theme)
    {
        _session = session;
        _theme = theme;
        NavigateCommand       = new RelayCommand(p => Navigate(p as string ?? "Dashboard"));
        LogoutCommand         = new RelayCommand(_ => Logout());
        ToggleThemeCommand    = new RelayCommand(_ => _theme.Toggle());
        SwitchLanguageCommand = new RelayCommand(p => LocalizationManager.Instance.SetLanguage(p as string ?? "en"));
        _session.UserUpdated += OnSessionUserUpdated;
        Navigate("Dashboard");
    }
    private void OnSessionUserUpdated()
    {
        OnPropertyChanged(nameof(UserName));
        OnPropertyChanged(nameof(UserRole));
        OnPropertyChanged(nameof(ProfilePhotoPath));
    }
    public string  UserName         => _session.CurrentUser?.FullName ?? "";
    public string  UserRole         => _session.CurrentUser?.Role.ToString() ?? "";
    public string? ProfilePhotoPath => _session.CurrentUser?.ProfilePhotoPath;
    private object? _currentView;
    public object? CurrentView { get => _currentView; set => Set(ref _currentView, value); }
    private string _currentPage = "Dashboard";
    public string CurrentPage { get => _currentPage; set => Set(ref _currentPage, value); }
    public ICommand NavigateCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand SwitchLanguageCommand { get; }
    private void Navigate(string page)
    {
        CurrentPage = page;
        CurrentView = page switch
        {
            "Dashboard" => App.Services.GetRequiredService<DashboardViewModel>(),
            "Projects"  => App.Services.GetRequiredService<ProjectsViewModel>(),
            "Tasks"     => App.Services.GetRequiredService<TasksViewModel>(),
            "Calendar"  => App.Services.GetRequiredService<CalendarViewModel>(),
            "Notes"     => App.Services.GetRequiredService<NotesViewModel>(),
            "Team"      => App.Services.GetRequiredService<TeamViewModel>(),
            "Settings"  => App.Services.GetRequiredService<SettingsViewModel>(),
            _           => new PlaceholderViewModel(page)
        };
    }
    private void Logout()
    {
        _session.UserUpdated -= OnSessionUserUpdated;
        _session.CurrentUser = null;
        var login = new LoginWindow { DataContext = App.Services.GetRequiredService<LoginViewModel>() };
        Application.Current.MainWindow = login;
        login.Show();
        foreach (Window w in Application.Current.Windows)
            if (w is MainWindow) w.Close();
    }
}
public class PlaceholderViewModel
{
    public string Page { get; }
    public PlaceholderViewModel(string page) { Page = page; }
}