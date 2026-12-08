using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkNotificationAsRead;

/// <summary>
///     Command to mark a single notification as read.
/// </summary>
public sealed record MarkNotificationAsReadCommand(
    Guid RecipientUserId,
    Guid NotificationId) : ICommand;