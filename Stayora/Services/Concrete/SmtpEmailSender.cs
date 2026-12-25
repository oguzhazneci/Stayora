using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class SmtpEmailSender(IOptions<EmailSettings> options) : IEmailSender
{
    private readonly EmailSettings _settings = options.Value;

    // One connection per message: the volume is a handful of e-mails per booking, so pooling would add state without benefit.
    public async Task SendAsync(MimeMessage message, CancellationToken cancellationToken = default)
    {
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        if (!string.IsNullOrWhiteSpace(_settings.AdminAddress)) message.ReplyTo.Add(new MailboxAddress(_settings.FromName, _settings.AdminAddress));

        using var client = new SmtpClient { Timeout = _settings.TimeoutSeconds * 1000 };
        await client.ConnectAsync(_settings.Host!, _settings.Port, _settings.Security, cancellationToken);
        if (!string.IsNullOrWhiteSpace(_settings.UserName)) await client.AuthenticateAsync(_settings.UserName, _settings.Password ?? string.Empty, cancellationToken);
        await client.SendAsync(new SendRequest(message), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
