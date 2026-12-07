using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;

/// <summary>
///     Defines real-time notification delivery operations.
/// </summary>
public interface IRealtimeNotifier
{
    /// <summary>
    ///     Sends a notification creation event to the recipient.
    /// </summary>
    Task NotifyCreatedAsync(
        Guid recipientUserId,
        NotificationResponse notification,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Sends an updated unread notification count to the recipient.
    /// </summary>
    Task NotifyUnreadCountChangedAsync(
        Guid recipientUserId,
        long unreadCount,
        CancellationToken cancellationToken);
}