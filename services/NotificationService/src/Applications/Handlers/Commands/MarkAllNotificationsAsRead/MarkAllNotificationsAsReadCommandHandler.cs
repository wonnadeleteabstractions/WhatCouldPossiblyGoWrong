using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkAllNotificationsAsRead;

/// <summary>
///     Handles <see cref="MarkAllNotificationsAsReadCommand"/>.
/// </summary>
public sealed class MarkAllNotificationsAsReadCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<MarkAllNotificationsAsReadCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        MarkAllNotificationsAsReadCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.MarkAllAsReadAsync(
            request.RecipientUserId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}