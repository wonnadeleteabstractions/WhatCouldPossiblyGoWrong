using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkManyNotificationsAsRead;

/// <summary>
///     Command to mark several notifications as read.
/// </summary>
public sealed record MarkManyNotificationsAsReadCommand(
    Guid RecipientUserId,
    IReadOnlyCollection<Guid> NotificationIds) : ICommand;