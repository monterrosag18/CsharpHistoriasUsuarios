namespace Firmeza.Infrastructure.Services;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody, string? attachmentPath = null);
}
