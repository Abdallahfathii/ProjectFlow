using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.Data;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Models;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;
/// <summary>Card wrapper with pre-computed permissions so XAML stays simple.</summary>
public class TeamMemberItem
{
    public User User { get; }
    public bool CanEdit { get; }
    public bool CanDelete { get; }
    public TeamMemberItem(User user, bool canEdit, bool canDelete)
    {
        User = user; CanEdit = canEdit; CanDelete = canDelete;
    }
    public int Id => User.Id;
    public string FullName => User.FullName;
    public string Email => User.Email;
    public string Username => User.Username;
    public UserRole Role => User.Role;
    public string? ProfilePhotoPath => User.ProfilePhotoPath;
}
public class TeamViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;
    private readonly SessionService _session;
    public TeamViewModel(AppDbContext db, AuthService auth, SessionService session)
    {
        _db = db; _auth = auth; _session = session;
        AddCommand = new RelayCommand(_ => StartAdd(), _ => IsAdmin);
        EditCommand = new RelayCommand(p => StartEdit(p as TeamMemberItem), _ => IsAdmin);
        SaveCommand = new AsyncRelayCommand(SaveAsync, () => Editing != null && IsAdmin);
        CancelCommand = new RelayCommand(_ => { Editing = null; ErrorMessage = null; });
        DeleteCommand = new RelayCommand(async p => await DeleteAsync(p as TeamMemberItem), _ => IsAdmin); RefreshCommand = new RelayCommand(_ => Reload());
        Reload();
    }
    public ObservableCollection<TeamMemberItem> Members { get; } = new();
    public bool IsAdmin => _session.CurrentUser?.Role == UserRole.Admin;
    public bool IsNotAdmin => !IsAdmin;
    public Array AllRoles => Enum.GetValues(typeof(UserRole));
    private MemberForm? _editing;
    public MemberForm? Editing { get => _editing; set => Set(ref _editing, value); }
    /// <summary>Error from the modal form (Add/Edit).</summary>
    private string? _errorMessage;
    public string? ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }
    /// <summary>Error from loading the list (shown on the page itself).</summary>
    private string? _loadErrorMessage;
    public string? LoadErrorMessage { get => _loadErrorMessage; set { Set(ref _loadErrorMessage, value); OnPropertyChanged(nameof(HasLoadError)); } }
    public bool HasLoadError => !string.IsNullOrWhiteSpace(_loadErrorMessage);
    private bool _isEmpty;
    public bool IsEmpty { get => _isEmpty; set => Set(ref _isEmpty, value); }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }
    public void Reload()
    {
        LoadErrorMessage = null;
        Members.Clear();
        try
        {
            var currentId = _session.CurrentUser?.Id ?? 0;
            var admin = IsAdmin;
            // AsNoTracking + ToList so we get a clean snapshot and any schema
            // errors throw HERE where we can catch them, not later during binding.
            var users = _db.Users
                .AsNoTracking()
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .ToList();
            foreach (var u in users)
            {
                Members.Add(new TeamMemberItem(
                    user: u,
                    canEdit: admin,
                    canDelete: admin && u.Id != currentId));
            }
            IsEmpty = Members.Count == 0;
        }
        catch (Exception ex)
        {
            LoadErrorMessage = $"{Strings.Get("ErrorOccurred")}: {ex.Message}";
            IsEmpty = true;
        }
    }
    private void StartAdd()
    {
        if (!IsAdmin) return;
        ErrorMessage = null;
        Editing = new MemberForm { Id = 0, Role = UserRole.Member };
    }
    private void StartEdit(TeamMemberItem? item)
    {
        if (item == null || !IsAdmin) return;
        ErrorMessage = null;
        Editing = new MemberForm
        {
            Id = item.Id,
            FullName = item.FullName,
            Email = item.Email,
            Username = item.Username,
            Role = item.Role,
            Password = ""
        };
    }
    private async Task SaveAsync()
    {
        if (Editing == null || !IsAdmin) return;
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Editing.FullName) ||
            string.IsNullOrWhiteSpace(Editing.Email) ||
            string.IsNullOrWhiteSpace(Editing.Username))
        { ErrorMessage = Strings.Get("RequiredField"); return; }
        AuthResult r;
        if (Editing.IsNew)
        {
            if (string.IsNullOrWhiteSpace(Editing.Password))
            { ErrorMessage = Strings.Get("RequiredField"); return; }
            if (Editing.Password.Length < 8)
            { ErrorMessage = Strings.Get("WeakPassword"); return; }
            r = await _auth.CreateUserAsync(
                Editing.FullName, Editing.Email, Editing.Username, Editing.Password, Editing.Role);
        }
        else
        {
            r = await _auth.UpdateUserAsync(
                Editing.Id, Editing.FullName, Editing.Email, Editing.Username, Editing.Role,
                string.IsNullOrWhiteSpace(Editing.Password) ? null : Editing.Password);
        }
        switch (r)
        {
            case AuthResult.Success:
                if (Editing.Id != 0 && _session.CurrentUser?.Id == Editing.Id)
                {
                    var fresh = _db.Users.Find(Editing.Id);
                    if (fresh != null) { _session.CurrentUser = fresh; _session.RaiseUserUpdated(); }
                }
                Editing = null;
                Reload();
                break;
            case AuthResult.EmailExists: ErrorMessage = Strings.Get("EmailExists"); break;
            case AuthResult.UsernameExists: ErrorMessage = Strings.Get("UsernameExists"); break;
            case AuthResult.WeakPassword: ErrorMessage = Strings.Get("WeakPassword"); break;
            default: ErrorMessage = Strings.Get("ErrorOccurred"); break;
        }
    }
    private async Task DeleteAsync(TeamMemberItem? item)
    {
        if (item == null || !item.CanDelete) return;
        if (MessageBox.Show(
                $"{Strings.Get("DeleteConfirm")}\n\n{item.FullName} ({item.Email})",
                Strings.Get("Confirm"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        if (await _auth.DeleteUserAsync(item.Id)) Reload();
    }
}
/// <summary>Form used by the Add / Edit overlay. Id == 0 means "new member".</summary>
public class MemberForm : ViewModelBase
{
    public int Id { get; set; }
    public bool IsNew => Id == 0;
    public bool IsEdit => Id != 0;
    private string _fullName = "";
    public string FullName { get => _fullName; set => Set(ref _fullName, value); }
    private string _email = "";
    public string Email { get => _email; set => Set(ref _email, value); }
    private string _username = "";
    public string Username { get => _username; set => Set(ref _username, value); }
    private string _password = "";
    public string Password { get => _password; set => Set(ref _password, value); }
    private UserRole _role = UserRole.Member;
    public UserRole Role { get => _role; set => Set(ref _role, value); }
}
