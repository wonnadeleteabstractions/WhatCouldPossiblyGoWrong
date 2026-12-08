using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.DismissNotification;

/// <summary>
///     Handles <see cref="DismissNotificationCommand"/>.
/// </summary>
public sealed class DismissNotificationCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<DismissNotificationCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        DismissNotificationCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.DismissAsync(
            request.RecipientUserId,
            request.NotificationId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}