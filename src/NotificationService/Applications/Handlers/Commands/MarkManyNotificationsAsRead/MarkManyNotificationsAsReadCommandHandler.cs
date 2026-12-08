using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkManyNotificationsAsRead;

/// <summary>
///     Handles <see cref="MarkManyNotificationsAsReadCommand"/>.
/// </summary>
public sealed class MarkManyNotificationsAsReadCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<MarkManyNotificationsAsReadCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        MarkManyNotificationsAsReadCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.MarkManyAsReadAsync(
            request.NotificationIds,
            request.RecipientUserId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}