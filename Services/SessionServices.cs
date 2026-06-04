using System;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.Services;
public class SessionService
{
    public User? CurrentUser { get; set; }
    public bool RememberMe { get; set; }
    public string? Token { get; set; }
    public bool IsAuthenticated => CurrentUser != null;
    /// <summary>Raised after the current user object is mutated (e.g. profile or photo updated).</summary>
    public event Action? UserUpdated;
    public void RaiseUserUpdated() => UserUpdated?.Invoke();
}