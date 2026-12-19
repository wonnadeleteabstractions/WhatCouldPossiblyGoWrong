using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkAllNotificationsAsRead;

/// <summary>
///     Command to mark all notifications of a user as read.
/// </summary>
public sealed record MarkAllNotificationsAsReadCommand(Guid RecipientUserId) : ICommand;