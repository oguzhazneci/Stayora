using MimeKit;

namespace Stayora.Services.Abstract;

public interface IEmailSender
{
    Task SendAsync(MimeMessage message, CancellationToken cancellationToken = default);
}
