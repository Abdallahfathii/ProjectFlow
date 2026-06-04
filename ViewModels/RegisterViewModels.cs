using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;
public class RegisterViewModel : ViewModelBase
{
    private readonly AuthService _auth;
    public RegisterViewModel(AuthService auth)
    {
        _auth = auth;
        RegisterCommand = new AsyncRelayCommand(DoRegisterAsync);
        CancelCommand   = new RelayCommand(_ => CloseActiveWindow(false));
    }
    private string _fullName = "";
    public string FullName { get => _fullName; set => Set(ref _fullName, value); }
    private string _email = "";
    public string Email { get => _email; set => Set(ref _email, value); }
    private string _username = "";
    public string Username { get => _username; set => Set(ref _username, value); }
    private string _password = "";
    public string Password { get => _password; set { Set(ref _password, value); OnPropertyChanged(nameof(StrengthLabel)); OnPropertyChanged(nameof(StrengthPercent)); } }
    private string _confirm = "";
    public string Confirm { get => _confirm; set => Set(ref _confirm, value); }
    private bool _agree;
    public bool Agree { get => _agree; set => Set(ref _agree, value); }
    private string? _message;
    public string? Message { get => _message; set => Set(ref _message, value); }
    public int Score
    {
        get
        {
            var p = Password ?? "";
            int s = 0;
            if (p.Length >= 8)  s++;
            if (p.Length >= 12) s++;
            if (Regex.IsMatch(p, "[a-z]") && Regex.IsMatch(p, "[A-Z]")) s++;
            if (Regex.IsMatch(p, "\\d")) s++;
            if (Regex.IsMatch(p, "[^A-Za-z0-9]")) s++;
            return System.Math.Min(s, 4);
        }
    }
    public int StrengthPercent => Score * 25;
    public string StrengthLabel => Score <= 1 ? Strings.Get("Weak")
                                 : Score <= 3 ? Strings.Get("Medium")
                                              : Strings.Get("Strong");
    public ICommand RegisterCommand { get; }
    public ICommand CancelCommand { get; }
    private async Task DoRegisterAsync()
    {
        System.Windows.MessageBox.Show($"Password received: '{Password}' | Score: {Score}");
        Message = null;
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        { Message = Strings.Get("RequiredField"); return; }
        if (!Regex.IsMatch(Email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
        { Message = Strings.Get("InvalidEmail"); return; }
        if (Password != Confirm) { Message = Strings.Get("PasswordMismatch"); return; }
        if (!Agree) { Message = Strings.Get("RequiredField"); return; }
        if (Score < 0) { Message = Strings.Get("WeakPassword"); return; }
        var r = await _auth.RegisterAsync(FullName, Email, Username, Password);
        switch (r)
        {
            case AuthResult.Success:
                Message = Strings.Get("RegisterSuccess");
                await Task.Delay(900);
                CloseActiveWindow(true);
                break;
            case AuthResult.EmailExists:    Message = Strings.Get("EmailExists"); break;
            case AuthResult.UsernameExists: Message = Strings.Get("UsernameExists"); break;
            case AuthResult.WeakPassword:   Message = Strings.Get("WeakPassword"); break;
            default:                        Message = Strings.Get("ErrorOccurred"); break;
        }
    }
    private static void CloseActiveWindow(bool result)
    {
        foreach (Window w in Application.Current.Windows)
            if (w.IsActive) { w.DialogResult = result; w.Close(); return; }
    }
}