using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.RemoveNotification;

/// <summary>
///     Handles <see cref="RemoveNotificationCommand"/>.
/// </summary>
public sealed class RemoveNotificationCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<RemoveNotificationCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        RemoveNotificationCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.RemoveAsync(
            request.RecipientUserId,
            request.NotificationId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}