using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
namespace ProjectManagementApp.Services;
/// <summary>
/// SMTP configuration. To enable real email sending via Gmail:
///   1. Turn on 2-Step Verification on the Gmail account.
///   2. Create an "App Password" at https://myaccount.google.com/apppasswords
///   3. Put the Gmail address in <see cref="FromAddress"/> and the 16-char app password in <see cref="AppPassword"/>.
///
/// If left empty, the app falls back to "developer mode" and shows the
/// generated reset password in a MessageBox instead of emailing it.
/// </summary>
public static class EmailSettings
{
    public static string SmtpHost = "smtp.gmail.com";
    public static int SmtpPort = 587;
    public static string FromAddress = "iifathii17@gmail.com";
    public static string AppPassword = "whjh rkxv karr xeub";
    public static string FromName = "ProjectFlow";
    public static bool IsConfigured =>
        !string.IsNullOrWhiteSpace(FromAddress) && !string.IsNullOrWhiteSpace(AppPassword);
}
public class EmailService
{
    public async Task<(bool Ok, string? Error)> SendAsync(string to, string subject, string body)
    {
        if (!EmailSettings.IsConfigured)
            return (false, "SMTP not configured.");
        try
        {
            using var msg = new MailMessage
            {
                From = new MailAddress(EmailSettings.FromAddress, EmailSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            msg.To.Add(to);
            using var smtp = new SmtpClient(EmailSettings.SmtpHost, EmailSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(EmailSettings.FromAddress, EmailSettings.AppPassword),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            await smtp.SendMailAsync(msg);
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
    public Task<(bool Ok, string? Error)> SendPasswordResetAsync(string to, string fullName, string newPassword)
    {
        var subject = "ProjectFlow — your new password";
        var body = $@"
            <div style='font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#0f172a'>
              <h2 style='color:#4F46E5'>Password reset</h2>
              <p>Hi {WebUtility(fullName)},</p>
              <p>Your password has been reset. Use the temporary password below to sign in,
                 then change it from <b>Settings → Change Password</b>.</p>
              <div style='font-size:22px;font-weight:bold;letter-spacing:2px;
                          background:#EEF2FF;color:#3730A3;padding:14px 20px;border-radius:10px;
                          display:inline-block;margin:12px 0'>
                {WebUtility(newPassword)}
              </div>
              <p style='color:#64748b;font-size:12px'>If you didn't request this, please contact your administrator.</p>
              <hr style='border:none;border-top:1px solid #e2e8f0;margin:18px 0' />
              <p style='color:#94a3b8;font-size:11px'>ProjectFlow · automated message</p>
            </div>";
        return SendAsync(to, subject, body);
    }
    private static string WebUtility(string s) => System.Net.WebUtility.HtmlEncode(s ?? "");
}