using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;

/// <summary>
///     Handles <see cref="CreateNotificationCommand"/>.
/// </summary>
public sealed class CreateNotificationCommandHandler(
    INotificationService notificationService,
    TimeProvider timeProvider) : ICommandHandler<CreateNotificationCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        CreateNotificationCommand request,
        CancellationToken cancellationToken)
    {
        await notificationService.CreateAsync(
            request.RecipientUserId,
            request.SourceId,
            request.Type,
            request.Data,
            timeProvider.GetUtcNow(),
            request.SourceType,
            request.RecipientEmail,
            cancellationToken);
    }
}