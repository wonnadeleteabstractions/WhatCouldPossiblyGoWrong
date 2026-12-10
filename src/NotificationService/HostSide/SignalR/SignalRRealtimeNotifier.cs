using Microsoft.AspNetCore.SignalR;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Hubs;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR;

/// <summary>
///     Pushes notifications to connected clients through SignalR.
/// </summary>
public sealed class SignalRRealtimeNotifier(
    IHubContext<NotificationHub> hubContext,
    ILogger<SignalRRealtimeNotifier> logger) : IRealtimeNotifier
{
    /// <inheritdoc />
    public async Task NotifyCreatedAsync(
        Guid recipientUserId,
        NotificationResponse notification,
        CancellationToken cancellationToken)
    {
        await SendAsync(
            recipientUserId,
            NotificationHubEvents.NotificationCreated,
            notification,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task NotifyUnreadCountChangedAsync(
        Guid recipientUserId,
        long unreadCount,
        CancellationToken cancellationToken)
    {
        await SendAsync(
            recipientUserId,
            NotificationHubEvents.UnreadCountChanged,
            unreadCount,
            cancellationToken);
    }

    private async Task SendAsync(
        Guid recipientUserId,
        string method,
        object payload,
        CancellationToken cancellationToken)
    {
        try
        {
            await hubContext.Clients
                .User(recipientUserId.ToString())
                .SendAsync(method, payload, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception,
                "Real-time event {Method} could not be sent to user {UserId}", method, recipientUserId);
        }
    }
}