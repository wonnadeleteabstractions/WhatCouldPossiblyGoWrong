using MassTransit;
using Microsoft.Extensions.Options;
using System.Globalization;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers;

/// <summary>
///     Sends confirmation emails.
/// </summary
public sealed class UserLoggedInEventConsumer(
    IEmailNotifier emailNotifier,
    IOptions<EmailBrandingOptions> brandingOptions)
    : IEventConsumer<UserLoggedInEvent>
{
    private readonly EmailBrandingOptions _brandingOptions = brandingOptions.Value;

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<UserLoggedInEvent> context)
    {
        var message = context.Message;

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["UserName"] = $"{message.FirstName} {message.LastName}".Trim(),
            ["AppName"] = _brandingOptions.AppName,
            ["LoginTime"] = FormatLoginTime(message.LoggedInAt),
            ["UserAgent"] = string.IsNullOrWhiteSpace(message.UserAgent) ? "Unknown UserAgent" : message.UserAgent,
            ["IpAddress"] = string.IsNullOrWhiteSpace(message.IpAddress) ? "Unknown IP" : message.IpAddress,
            ["SecureAccountUrl"] = _brandingOptions.SecureAccountUrl
        };

        await emailNotifier.SendAsync(
            message.Email,
            EmailTemplates.NewLoginAlert,
            data,
            context.CancellationToken);
    }

    private static string FormatLoginTime(DateTimeOffset loggedInAt) =>
        loggedInAt.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture);
}