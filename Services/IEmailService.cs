namespace Panwar.Api.Services;

public sealed record EmailAttachment(string FileName, string ContentType, byte[] Content);

public interface IEmailService
{
    Task SendMagicLinkEmailAsync(string toEmail, string magicLink, CancellationToken cancellationToken = default);
    Task SendHtmlEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
    Task SendHtmlEmailAsync(string toEmail, string subject, string htmlBody, EmailAttachment attachment, CancellationToken cancellationToken = default);
}
