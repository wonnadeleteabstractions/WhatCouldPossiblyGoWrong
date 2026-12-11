using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

/// <summary>
///     Notifier used without real-time connections (for WebApi host).
/// </summary>
public sealed class EmptyRealtimeNotifier : IRealtimeNotifier
{
    /// <inheritdoc />
    public Task NotifyCreatedAsync(
        Guid recipientUserId,
        NotificationResponse notification,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task NotifyUnreadCountChangedAsync(
        Guid recipientUserId,
        long unreadCount,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}