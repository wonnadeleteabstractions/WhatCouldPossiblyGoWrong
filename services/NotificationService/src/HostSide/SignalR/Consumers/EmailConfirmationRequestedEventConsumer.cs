using MassTransit;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Events;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Helpers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers;

/// <summary>
///     Sends login alert emails
/// </summary>
public sealed class EmailConfirmationRequestedEventConsumer(
    IEmailNotifier emailNotifier,
    TimeProvider timeProvider,
    IOptions<EmailBrandingOptions> brandingOptions)
    : IEventConsumer<EmailConfirmationRequestedEvent>
{
    private readonly EmailBrandingOptions _brandingOptions = brandingOptions.Value;

    /// <inheritdoc />
    public async Task Consume(ConsumeContext<EmailConfirmationRequestedEvent> context)
    {
        var message = context.Message;
        var currentTime = timeProvider.GetUtcNow();

        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["UserName"] = $"{message.FirstName} {message.LastName}".Trim(),
            ["AppName"] = _brandingOptions.AppName,
            ["Email"] = message.Email,
            ["ExpiresIn"] = DurationFormatter.Humanize(message.ExpiresAt - currentTime),
            ["ActionUrl"] = message.Link
        };

        await emailNotifier.SendAsync(
            message.Email,
            EmailTemplates.EmailConfirmation,
            data,
            context.CancellationToken);
    }
}