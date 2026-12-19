using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.DismissNotification;

/// <summary>
///     Command to dismiss a notification.
/// </summary>
public sealed record DismissNotificationCommand(
    Guid RecipientUserId,
    Guid NotificationId) : ICommand;