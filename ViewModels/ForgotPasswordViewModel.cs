using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;

public class ForgotPasswordViewModel : ViewModelBase
{
    private readonly AuthService _auth;
    private readonly EmailService _emailService;
    public ForgotPasswordViewModel(AuthService auth, EmailService email)
    {
        _auth = auth;
        _emailService = email;
        ResetCommand = new AsyncRelayCommand(SendAsync);
        CancelCommand = new RelayCommand(_ => CloseActiveWindow());
    }
    private string _email = "";
    public string Email { get => _email; set => Set(ref _email, value); }
    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set => Set(ref _isBusy, value); }
    private string? _errorMessage;
    public string? ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }
    private string? _successMessage;
    public string? SuccessMessage { get => _successMessage; set => Set(ref _successMessage, value); }
    public ICommand ResetCommand { get; }
    public ICommand CancelCommand { get; }
    private async Task SendAsync()
    {
        ErrorMessage = null;
        SuccessMessage = null;
        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = Strings.Get("RequiredField");
            return;
        }
        if (!Regex.IsMatch(Email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
        {
            ErrorMessage = Strings.Get("InvalidEmail");
            return;
        }
        IsBusy = true;
        var (result, user, tempPassword) = await _auth.ResetPasswordByEmailAsync(Email);
        IsBusy = false;
        if (result != AuthResult.Success || user == null || tempPassword == null)
        {
            ErrorMessage = Strings.Get("EmailNotFound");
            return;
        }
        if (EmailSettings.IsConfigured)
        {
            var (ok, err) = await _emailService.SendPasswordResetAsync(user.Email, user.FullName, tempPassword);
            if (ok)
            {
                SuccessMessage = string.Format(Strings.Get("ResetEmailSent"), user.Email);
            }
            else
            {
                // SMTP failed → fall back to showing the password
                MessageBox.Show(
                    $"{Strings.Get("EmailSendFailed")}\n\n{err}\n\n{Strings.Get("YourNewPasswordIs")}\n\n{tempPassword}",
                    Strings.Get("ForgotPasswordTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                SuccessMessage = Strings.Get("PasswordResetDone");
            }
        }
        else
        {
            // Developer mode (no SMTP configured): show the new password in a dialog
            MessageBox.Show(
                $"{Strings.Get("EmailNotConfigured")}\n\n{Strings.Get("YourNewPasswordIs")}\n\n{tempPassword}",
                Strings.Get("ForgotPasswordTitle"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            SuccessMessage = Strings.Get("PasswordResetDone");
        }
    }
    private static void CloseActiveWindow()
    {
        foreach (Window w in Application.Current.Windows)
            if (w.IsActive) { w.Close(); return; }
    }
}
