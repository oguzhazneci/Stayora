using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace Stayora.Settings;

public class EmailSettings
{
    public const string SectionName = "Email";

    public bool Enabled { get; set; }

    public string? Host { get; set; }

    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;

    // Never set in appsettings.json: User Secrets in development, Email__UserName / Email__Password environment variables in production.
    public string? UserName { get; set; }
    public string? Password { get; set; }

    [Required, EmailAddress]
    public string FromAddress { get; set; } = "no-reply@stayora.example";

    [Required]
    public string FromName { get; set; } = "Stayora";

    // Receives new booking requests; also used as Reply-To so guests can answer an e-mail.
    [EmailAddress]
    public string? AdminAddress { get; set; }

    [Required]
    public string AdminLanguage { get; set; } = "tr";

    [Range(5, 120)]
    public int TimeoutSeconds { get; set; } = 20;

    public bool IsConfigured => Enabled && !string.IsNullOrWhiteSpace(Host);
}
