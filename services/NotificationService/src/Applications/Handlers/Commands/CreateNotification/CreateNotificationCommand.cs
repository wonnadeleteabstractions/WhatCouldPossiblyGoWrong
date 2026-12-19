using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;

/// <summary>
///     Command to create a new notification.
/// </summary>
public sealed record CreateNotificationCommand(
    Guid RecipientUserId,
    Guid SourceId,
    string Type,
    IReadOnlyDictionary<string, string> Data,
    DateTimeOffset OccurredAt,
    string SourceType,
    string? RecipientEmail = null) : ICommand;