using Accounting.Application.Abstractions;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Accounting.Infrastructure.Services;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(
        string recipient,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default,
        IReadOnlyCollection<EmailAttachment>? attachments = null)
    {
        var host = _configuration["Email:Smtp:Host"]
            ?? throw new InvalidOperationException("SMTP host is not configured.");

        var port = _configuration.GetValue<int?>("Email:Smtp:Port")
            ?? throw new InvalidOperationException("SMTP port is not configured.");

        var username = _configuration["Email:Smtp:Username"];
        var password = _configuration["Email:Smtp:Password"];

        var fromAddress = _configuration["Email:FromAddress"]
            ?? throw new InvalidOperationException("Email sender address is not configured.");

        var fromName = _configuration["Email:FromName"]
            ?? "Enterprise Accounting";

        var useSsl = _configuration.GetValue<bool>("Email:Smtp:UseSsl");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(fromName, fromAddress));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = isHtml ? body : null,
            TextBody = isHtml ? null : body
        };

        if (attachments is not null)
        {
            foreach (var attachment in attachments)
            {
                bodyBuilder.Attachments.Add(
                    attachment.FileName,
                    attachment.Content,
                    ContentType.Parse(attachment.ContentType));
            }
        }

        message.Body = bodyBuilder.ToMessageBody();

        using var protocolLogger = new MailKit.ProtocolLogger(Path.Combine(Path.GetTempPath(), "accounting-smtp.log"));

        using var client = new SmtpClient(protocolLogger);

        await client.ConnectAsync(
            host,
            port,
            useSsl
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(username))
        {
            await client.AuthenticateAsync(
                username,
                password ?? string.Empty,
                cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}