using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkNotificationAsRead;

/// <summary>
///     Handles <see cref="MarkNotificationAsReadCommand"/>.
/// </summary>
public sealed class MarkNotificationAsReadCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<MarkNotificationAsReadCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        MarkNotificationAsReadCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.MarkAsReadAsync(
            request.NotificationId,
            request.RecipientUserId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}