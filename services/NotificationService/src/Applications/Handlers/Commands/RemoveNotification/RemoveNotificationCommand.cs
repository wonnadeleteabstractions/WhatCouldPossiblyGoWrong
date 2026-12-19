using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.RemoveNotification;

/// <summary>
///     Command to remove a notification.
/// </summary>
public sealed record RemoveNotificationCommand(
    Guid RecipientUserId,
    Guid NotificationId) : ICommand;