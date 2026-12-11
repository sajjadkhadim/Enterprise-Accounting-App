namespace Accounting.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default,
        IReadOnlyCollection<EmailAttachment>? attachments = null);
}