using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
using ProjectManagementApp.Views;
namespace ProjectManagementApp.ViewModels;
public class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth;
    private readonly SessionService _session;
    private readonly ThemeManager _theme;
    public LoginViewModel(AuthService auth, SessionService session, ThemeManager theme)
    {
        _auth = auth;
        _session = session;
        _theme = theme;
        LoginCommand          = new AsyncRelayCommand(LoginAsync);
        GoRegisterCommand     = new RelayCommand(_ => GoRegister());
        TogglePasswordCommand = new RelayCommand(_ => ShowPassword = !ShowPassword);
        SwitchLanguageCommand = new RelayCommand(p => LocalizationManager.Instance.SetLanguage(p as string ?? "en"));
        ForgotPasswordCommand = new RelayCommand(_ => OpenForgotPassword());
    }
    private string _identifier = "";
    public string Identifier { get => _identifier; set => Set(ref _identifier, value); }
    private string _password = "";
    public string Password { get => _password; set => Set(ref _password, value); }
    private bool _rememberMe = true;
    public bool RememberMe { get => _rememberMe; set => Set(ref _rememberMe, value); }
    private bool _showPassword;
    public bool ShowPassword { get => _showPassword; set => Set(ref _showPassword, value); }
    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set => Set(ref _isBusy, value); }
    private string? _errorMessage;
    public string? ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }
    public ICommand LoginCommand { get; }
    public ICommand GoRegisterCommand { get; }
    public ICommand TogglePasswordCommand { get; }
    public ICommand SwitchLanguageCommand { get; }
    public ICommand ForgotPasswordCommand { get; }
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Identifier) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = Strings.Get("RequiredField");
            return;
        }
        IsBusy = true;
        var (result, user, left) = await _auth.LoginAsync(Identifier, Password);
        IsBusy = false;
        switch (result)
        {
            case AuthResult.Success:
                _session.CurrentUser = user;
                _session.RememberMe = RememberMe;
                if (!string.IsNullOrWhiteSpace(user!.PreferredLanguage))
                    LocalizationManager.Instance.SetLanguage(user.PreferredLanguage);
                if (!string.IsNullOrWhiteSpace(user.PreferredAccent))
                    _theme.SetAccent(user.PreferredAccent);
                if (!string.IsNullOrWhiteSpace(user.PreferredTheme))
                    _theme.Apply(user.PreferredTheme);
                var main = new MainWindow { DataContext = App.Services.GetRequiredService<MainViewModel>() };
                Application.Current.MainWindow = main;
                main.Show();
                foreach (Window w in Application.Current.Windows)
                    if (w is LoginWindow) w.Close();
                break;
            case AuthResult.Locked:
                ErrorMessage = Strings.Get("AccountLocked");
                // ✗ Do NOT clear password — user shouldn't have to retype it
                break;
            default:
                ErrorMessage = $"{Strings.Get("LoginFailed")}  ·  {Strings.Get("AttemptsLeft")}: {left}";
                // ✗ Do NOT clear password — let the user just correct it and retry
                break;
        }
    }
    private void GoRegister()
    {
        var w = new RegisterWindow
        {
            DataContext = App.Services.GetRequiredService<RegisterViewModel>(),
            Owner = Application.Current.MainWindow
        };
        w.ShowDialog();
    }
    private void OpenForgotPassword()
    {
        var w = new ForgotPasswordWindow
        {
            DataContext = App.Services.GetRequiredService<ForgotPasswordViewModel>(),
            Owner = Application.Current.MainWindow
        };
        w.ShowDialog();
    }
}