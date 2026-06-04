using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.Data;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.Services;
public enum AuthResult { Success, InvalidCredentials, Locked, EmailExists, UsernameExists, WeakPassword, EmailNotFound, Error }
public class AuthService
{
    private readonly AppDbContext _db;
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
    public AuthService(AppDbContext db) { _db = db; }
    // ───── Login ─────
    public async Task<(AuthResult Result, User? User, int AttemptsLeft)> LoginAsync(string identifier, string password)
    {
        var id = identifier.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Email.ToLower() == id || u.Username.ToLower() == id);
        if (user == null) return (AuthResult.InvalidCredentials, null, MaxFailedAttempts);
        if (user.LockUntil.HasValue && user.LockUntil > DateTime.UtcNow)
            return (AuthResult.Locked, null, 0);
        bool ok;
        try { ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash); }
        catch { ok = false; }
        if (!ok)
        {
            user.FailedAttempts++;
            if (user.FailedAttempts >= MaxFailedAttempts)
            {
                user.LockUntil = DateTime.UtcNow.Add(LockoutDuration);
                user.FailedAttempts = 0;
                await _db.SaveChangesAsync();
                return (AuthResult.Locked, null, 0);
            }
            await _db.SaveChangesAsync();
            return (AuthResult.InvalidCredentials, null, MaxFailedAttempts - user.FailedAttempts);
        }
        user.FailedAttempts = 0;
        user.LockUntil = null;
        user.LastLogin = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (AuthResult.Success, user, MaxFailedAttempts);
    }
    // ───── Registration (first user becomes Admin, rest are Members) ─────
    public async Task<AuthResult> RegisterAsync(string fullName, string email, string username, string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return AuthResult.WeakPassword;
        if (await _db.Users.AnyAsync(u => u.Email.ToLower()   == email.ToLower()))   return AuthResult.EmailExists;
        if (await _db.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower())) return AuthResult.UsernameExists;
        var isFirstUser = !await _db.Users.AnyAsync();
        var u = new User
        {
            FullName = fullName,
            Email = email,
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = isFirstUser ? UserRole.Admin : UserRole.Member,
            PreferredLanguage = LocalizationManager.Instance.CurrentLanguage
        };
        _db.Users.Add(u);
        await _db.SaveChangesAsync();
        return AuthResult.Success;
    }
    // ───── Admin: create / update / delete ─────
    public async Task<AuthResult> CreateUserAsync(string fullName, string email, string username, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return AuthResult.WeakPassword;
        if (await _db.Users.AnyAsync(u => u.Email.ToLower()   == email.ToLower()))   return AuthResult.EmailExists;
        if (await _db.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower())) return AuthResult.UsernameExists;
        _db.Users.Add(new User
        {
            FullName = fullName, Email = email, Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = role
        });
        await _db.SaveChangesAsync();
        return AuthResult.Success;
    }
    /// <summary>
    /// Admin update of any user. If <paramref name="newPassword"/> is null/empty the password is left unchanged.
    /// </summary>
    public async Task<AuthResult> UpdateUserAsync(int id, string fullName, string email, string username, UserRole role, string? newPassword)
    {
        var u = await _db.Users.FindAsync(id);
        if (u == null) return AuthResult.Error;
        // Uniqueness check (allow current user to keep their own values)
        if (await _db.Users.AnyAsync(x => x.Id != id && x.Email.ToLower()    == email.ToLower()))    return AuthResult.EmailExists;
        if (await _db.Users.AnyAsync(x => x.Id != id && x.Username.ToLower() == username.ToLower())) return AuthResult.UsernameExists;
        u.FullName = fullName;
        u.Email    = email;
        u.Username = username;
        u.Role     = role;
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            if (newPassword.Length < 8) return AuthResult.WeakPassword;
            u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        }
        await _db.SaveChangesAsync();
        return AuthResult.Success;
    }
    public async Task<bool> DeleteUserAsync(int userId)
    {
        var u = await _db.Users.FindAsync(userId);
        if (u == null) return false;
        _db.Users.Remove(u);
        await _db.SaveChangesAsync();
        return true;
    }
    // ───── Forgot-password / Reset ─────
    public async Task<(AuthResult Result, User? User, string? TempPassword)> ResetPasswordByEmailAsync(string email)
    {
        var e = email.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == e);
        if (user == null) return (AuthResult.EmailNotFound, null, null);
        var tempPassword = GenerateTempPassword();
        user.PasswordHash   = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        user.FailedAttempts = 0;
        user.LockUntil      = null;
        await _db.SaveChangesAsync();
        return (AuthResult.Success, user, tempPassword);
    }
    private static string GenerateTempPassword(int length = 10)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
        Span<byte> rnd = stackalloc byte[length];
        RandomNumberGenerator.Fill(rnd);
        Span<char> output = stackalloc char[length];
        for (int i = 0; i < length; i++) output[i] = chars[rnd[i] % chars.Length];
        return new string(output);
    }
}