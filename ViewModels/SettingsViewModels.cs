using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using ProjectManagementApp.Data;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;
/// <summary>A single swatch shown on the Settings page.</summary>
public class AccentSwatch : ViewModelBase
{
    public string Key { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public Brush Brush { get; set; } = Brushes.Gray;
    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }
}
public class SettingsViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private readonly SessionService _session;
    private readonly ThemeManager _theme;
    public SettingsViewModel(AppDbContext db, SessionService session, ThemeManager theme)
    {
        _db = db;
        _session = session;
        _theme = theme;
        FullName = _session.CurrentUser?.FullName ?? "";
        Email = _session.CurrentUser?.Email ?? "";
        ProfilePhotoPath = _session.CurrentUser?.ProfilePhotoPath;
        // Build the 5 swatches once
        AccentSwatches = new List<AccentSwatch>();
        foreach (var (key, _) in ThemeManager.Accents)
            AccentSwatches.Add(new AccentSwatch
            {
                Key = key,
                DisplayName = key,
                Brush = ThemeManager.GetSwatch(key)
            });
        SaveProfileCommand = new RelayCommand(_ => SaveProfile());
        ChangePasswordCommand = new RelayCommand(_ => ChangePassword());
        SetLanguageCommand = new RelayCommand(p => SetLanguage(p as string ?? "en"));
        SetThemeCommand = new RelayCommand(p => SetTheme(p as string ?? "Light"));
        SetAccentCommand = new RelayCommand(p => SetAccent(p as string ?? "Indigo"));
        ChangePhotoCommand = new RelayCommand(_ => ChangePhoto());
        RemovePhotoCommand = new RelayCommand(_ => RemovePhoto());
    }
    private string _fullName = "";
    public string FullName { get => _fullName; set => Set(ref _fullName, value); }
    private string _email = "";
    public string Email { get => _email; set => Set(ref _email, value); }
    private string _currentPassword = "";
    public string CurrentPassword { get => _currentPassword; set => Set(ref _currentPassword, value); }
    private string _newPassword = "";
    public string NewPassword { get => _newPassword; set => Set(ref _newPassword, value); }
    private string _confirmPassword = "";
    public string ConfirmPassword { get => _confirmPassword; set => Set(ref _confirmPassword, value); }
    private string? _profilePhotoPath;
    public string? ProfilePhotoPath { get => _profilePhotoPath; set => Set(ref _profilePhotoPath, value); }
    public List<AccentSwatch> AccentSwatches { get; }
    public string CurrentLanguage => LocalizationManager.Instance.CurrentLanguage;
    public string CurrentTheme => _theme.CurrentTheme;
    public string CurrentAccent => _theme.CurrentAccent;
    public ICommand SaveProfileCommand { get; }
    public ICommand ChangePasswordCommand { get; }
    public ICommand SetLanguageCommand { get; }
    public ICommand SetThemeCommand { get; }
    public ICommand SetAccentCommand { get; }
    public ICommand ChangePhotoCommand { get; }
    public ICommand RemovePhotoCommand { get; }
    private void SaveProfile()
    {
        if (_session.CurrentUser == null) return;
        var u = _db.Users.Find(_session.CurrentUser.Id);
        if (u == null) return;
        u.FullName = FullName;
        u.Email = Email;
        _db.SaveChanges();
        _session.CurrentUser = u;
        _session.RaiseUserUpdated();
        MessageBox.Show(Strings.Get("SaveSuccess"));
    }
    private void ChangePassword()
    {
        if (_session.CurrentUser == null) return;
        if (NewPassword != ConfirmPassword) { MessageBox.Show(Strings.Get("PasswordMismatch")); return; }
        if (NewPassword.Length < 8) { MessageBox.Show(Strings.Get("WeakPassword")); return; }
        var u = _db.Users.Find(_session.CurrentUser.Id);
        if (u == null) return;
        if (!BCrypt.Net.BCrypt.Verify(CurrentPassword, u.PasswordHash))
        { MessageBox.Show(Strings.Get("LoginFailed")); return; }
        u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(NewPassword);
        _db.SaveChanges();
        CurrentPassword = NewPassword = ConfirmPassword = "";
        MessageBox.Show(Strings.Get("SaveSuccess"));
    }
    private void SetLanguage(string lang)
    {
        LocalizationManager.Instance.SetLanguage(lang);
        if (_session.CurrentUser != null)
        {
            var u = _db.Users.Find(_session.CurrentUser.Id);
            if (u != null) { u.PreferredLanguage = lang; _db.SaveChanges(); _session.CurrentUser = u; }
        }
        OnPropertyChanged(nameof(CurrentLanguage));
    }
    private void SetTheme(string theme)
    {
        _theme.Apply(theme);
        if (_session.CurrentUser != null)
        {
            var u = _db.Users.Find(_session.CurrentUser.Id);
            if (u != null) { u.PreferredTheme = theme; _db.SaveChanges(); _session.CurrentUser = u; }
        }
        OnPropertyChanged(nameof(CurrentTheme));
    }
    private void SetAccent(string accent)
    {
        _theme.SetAccent(accent);
        foreach (var s in AccentSwatches)
            s.IsSelected = s.Key == _theme.CurrentAccent;
        if (_session.CurrentUser != null)
        {
            var u = _db.Users.Find(_session.CurrentUser.Id);
            if (u != null) { u.PreferredAccent = accent; _db.SaveChanges(); _session.CurrentUser = u; }
        }
        OnPropertyChanged(nameof(CurrentAccent));
    }
    private void ChangePhoto()
    {
        if (_session.CurrentUser == null) return;
        var dlg = new OpenFileDialog
        {
            Title = Strings.Get("ChangePhoto"),
            Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (dlg.ShowDialog() != true) return;
        try
        {
            Directory.CreateDirectory(App.PhotosFolder);
            var ext = Path.GetExtension(dlg.FileName);
            var name = $"user_{_session.CurrentUser.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
            var dest = Path.Combine(App.PhotosFolder, name);
            File.Copy(dlg.FileName, dest, overwrite: true);
            var u = _db.Users.Find(_session.CurrentUser.Id);
            if (u == null) return;
            if (!string.IsNullOrWhiteSpace(u.ProfilePhotoPath) &&
                File.Exists(u.ProfilePhotoPath) &&
                !string.Equals(u.ProfilePhotoPath, dest, StringComparison.OrdinalIgnoreCase))
            {
                try { File.Delete(u.ProfilePhotoPath); } catch { }
            }
            u.ProfilePhotoPath = dest;
            _db.SaveChanges();
            _session.CurrentUser = u;
            ProfilePhotoPath = dest;
            _session.RaiseUserUpdated();
            MessageBox.Show(Strings.Get("SaveSuccess"));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"{Strings.Get("ErrorOccurred")}: {ex.Message}");
        }
    }
    private void RemovePhoto()
    {
        if (_session.CurrentUser == null) return;
        var u = _db.Users.Find(_session.CurrentUser.Id);
        if (u == null) return;
        if (!string.IsNullOrWhiteSpace(u.ProfilePhotoPath) && File.Exists(u.ProfilePhotoPath))
            try { File.Delete(u.ProfilePhotoPath); } catch { }
        u.ProfilePhotoPath = null;
        _db.SaveChanges();
        _session.CurrentUser = u;
        ProfilePhotoPath = null;
        _session.RaiseUserUpdated();
    }
}