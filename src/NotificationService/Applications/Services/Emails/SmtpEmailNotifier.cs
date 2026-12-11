using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net.Sockets;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;

/// <summary>
///     Renders templated notifications and delivers them through the configured SMTP server.
/// </summary>
public sealed class SmtpEmailNotifier(
    IEmailTemplateStorage templateStorage,
    IOptions<SmtpOptions> options,
    ILogger<SmtpEmailNotifier> logger) : IEmailNotifier
{
    private readonly SmtpOptions _smtpOptions = options.Value;

    /// <inheritdoc />
    public async Task<string?> SendAsync(
        string to,
        string template,
        IReadOnlyDictionary<string, string> model,
        CancellationToken cancellationToken)
    {
        var emailTemplate = await templateStorage.GetAsync(template, cancellationToken);
        var emailContent = EmailTemplateRenderer.Render(emailTemplate, model);

        using var message = CreateMessage(to, emailContent);

        try
        {
            await DeliverAsync(message, cancellationToken);
        }
        catch (AuthenticationException exception)
        {
            logger.LogError(exception, "Email {Template} could not be delivered over SMTP.", template);
            throw new ExternalAuthException("SMTP server rejected the credentials.");
        }
        catch (TimeoutException exception)
        {
            logger.LogError(exception, "Email {Template} could not be delivered over SMTP.", template);
            throw new ExternalTimeoutException("SMTP server did not respond in time.");
        }
        catch (Exception exception) when (exception is CommandException
            or ProtocolException
            or SslHandshakeException
            or SocketException
            or IOException)
        {
            logger.LogError(exception, "Email {Template} could not be delivered over SMTP.", template);
            throw new ExternalUnavailableException("SMTP server is unavailable or rejected the email.");
        }

        logger.LogInformation("Email {Template} sent with message {MessageId}", template, message.MessageId);
        return message.MessageId;
    }

    private MimeMessage CreateMessage(
        string to,
        RenderedEmail renderedEmail)
    {
        var body = new BodyBuilder
        {
            HtmlBody = renderedEmail.HtmlBody,
            TextBody = renderedEmail.TextBody
        };

        var message = new MimeMessage
        {
            Subject = renderedEmail.Subject,
            Body = body.ToMessageBody()
        };

        message.From.Add(new MailboxAddress(_smtpOptions.SenderName, _smtpOptions.SenderAddress));
        message.To.Add(MailboxAddress.Parse(to));

        return message;
    }

    private async Task DeliverAsync(
        MimeMessage message,
        CancellationToken cancellationToken)
    {
        using var client = new SmtpClient();
        client.Timeout = (int)_smtpOptions.Timeout.TotalMilliseconds;

        await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, _smtpOptions.Security, cancellationToken);

        if (!string.IsNullOrEmpty(_smtpOptions.Username))
        {
            await client.AuthenticateAsync(_smtpOptions.Username, _smtpOptions.Password ?? string.Empty, cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}