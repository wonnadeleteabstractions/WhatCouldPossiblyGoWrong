using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services;

/// <summary>
///     In-app notifications: storage, reading and real-time delivery.
/// </summary>
public sealed class NotificationService(
    IRepository<Notification, Guid> notificationRepository,
    IRepository<NotificationDelivery, Guid> deliveryRepository,
    INotificationTextStorage textStorage,
    IRealtimeNotifier realtimeNotifier,
    ILogger<NotificationService> logger) : INotificationService
{
    /// <inheritdoc />
    public async Task<NotificationResponse?> CreateAsync(
        Guid recipientUserId,
        Guid sourceId,
        string type,
        IReadOnlyDictionary<string, string> data,
        DateTimeOffset occurredAt,
        string sourceType,
        string? recipientEmail = null,
        CancellationToken cancellationToken = default)
    {
        var notificationExists = await notificationRepository.ExistsAsync(
            n => n.RecipientUserId.Value == recipientUserId && n.SourceId.Value == sourceId,
            cancellationToken);

        if (notificationExists)
        {
            return null;
        }

        var text = await textStorage.RenderAsync(type, data, cancellationToken);
        var definition = NotificationCatalog.GetDefinition(type);

        var notification = Notification.Create(
            Guid.CreateVersion7(),
            recipientUserId,
            text.Title,
            text.Content,
            definition.Severity,
            occurredAt,
            sourceId,
            sourceType,
            definition.TemplateKey,
            link: definition.Link,
            data: data);

        await notificationRepository.CreateAsync(notification, cancellationToken);

        logger.LogInformation(
            "Notification {NotificationId} with type {NotificationType} and template {TemplateKey} created for user {UserId}",
            notification.Id, type, definition.TemplateKey, recipientUserId);

        if (!string.IsNullOrWhiteSpace(recipientEmail))
        {
            var delivery = NotificationDelivery.Create(
                Guid.CreateVersion7(),
                notification.Id.Value,
                NotificationChannel.Email,
                occurredAt,
                recipientEmail.Trim());

            await deliveryRepository.CreateAsync(delivery, cancellationToken);

            logger.LogInformation(
                "Email delivery {DeliveryId} scheduled for notification {NotificationId}",
                delivery.Id, notification.Id);
        }

        var response = notification.ToResponse();

        await realtimeNotifier.NotifyCreatedAsync(recipientUserId, response, cancellationToken);
        await PushUnreadCountAsync(recipientUserId, cancellationToken);

        return response;
    }

    /// <inheritdoc />
    public async Task<PagedResponse<NotificationResponse>> GetPageAsync(
        Guid recipientUserId,
        bool unreadOnly,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = notificationRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(n => n.RecipientUserId.Value == recipientUserId);

        if (unreadOnly)
        {
            query = query.Where(n => n.ReadAt == null);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = await query
            .OrderByDescending(n => n.CreatedAt.Value)
            .Skip(PagedResponse<NotificationResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<NotificationResponse>(
            page.Select(n => n.ToResponse()).ToList(),
            pageNumber,
            pageSize,
            totalCount);
    }

    /// <inheritdoc />
    public async Task<UnreadCountResponse> GetUnreadCountAsync(
        Guid recipientUserId,
        CancellationToken cancellationToken)
    {
        var unreadCount = await CountUnreadAsync(recipientUserId, cancellationToken);
        return new UnreadCountResponse(unreadCount);
    }

    /// <inheritdoc />
    public async Task MarkAsReadAsync(
        Guid notificationId,
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken)
    {
        var notification = await FindNotificationAsync(notificationId, recipientUserId, cancellationToken);

        notification.MarkAsRead(readAt);
        await notificationRepository.UpdateAsync(notification, cancellationToken);

        logger.LogInformation(
            "Notification {NotificationId} marked as read at {ReadAt} by user {UserId}",
            notificationId, readAt, recipientUserId);

        await PushUnreadCountAsync(recipientUserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task MarkManyAsReadAsync(
        IReadOnlyCollection<Guid> notificationIds,
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken)
    {
        var identifiers = notificationIds
            .Distinct()
            .Select(NotificationId.Of)
            .ToList();

        if (identifiers.Count == 0)
        {
            return;
        }

        var rid = RecipientUserId.Of(recipientUserId);
        var timestamp = UtcTimestamp.Of(readAt);

        var count = await notificationRepository
            .Where(n => identifiers.Contains(n.Id)
                && n.RecipientUserId == rid)
            .Where(CanBeMarkedAsRead(timestamp))
            .ExecuteUpdateAsync(
                update => update.SetProperty(n => n.ReadAt, timestamp),
                cancellationToken);

        logger.LogInformation(
            "Marked {Count} notifications as read at {ReadAt} by user {UserId}",
            count, readAt, recipientUserId);

        await PushUnreadCountAsync(recipientUserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task MarkAllAsReadAsync(
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken)
    {
        var rid = RecipientUserId.Of(recipientUserId);
        var timestamp = UtcTimestamp.Of(readAt);

        var count = await notificationRepository
            .Where(n => n.RecipientUserId == rid)
            .Where(CanBeMarkedAsRead(timestamp))
            .ExecuteUpdateAsync(
                update => update.SetProperty(n => n.ReadAt, timestamp),
                cancellationToken);

        logger.LogInformation(
            "Marked all notifications ({Count}) as read at {ReadAt} by user {UserId}",
            count, readAt, recipientUserId);

        await PushUnreadCountAsync(recipientUserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DismissAsync(
        Guid recipientUserId,
        Guid notificationId,
        DateTimeOffset dismissedAt,
        CancellationToken cancellationToken)
    {
        var notification = await FindNotificationAsync(notificationId, recipientUserId, cancellationToken);
        notification.Dismiss(dismissedAt);

        await notificationRepository.UpdateAsync(notification, cancellationToken);

        logger.LogInformation(
            "Notification {NotificationId} dismissed at {DismissedAt} by user {UserId}",
            notificationId, dismissedAt, recipientUserId);

        await PushUnreadCountAsync(recipientUserId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveAsync(
        Guid recipientUserId,
        Guid notificationId,
        DateTimeOffset deletedAt,
        CancellationToken cancellationToken)
    {
        var notification = await FindNotificationAsync(notificationId, recipientUserId, cancellationToken);
        notification.Remove(deletedAt);

        await notificationRepository.UpdateAsync(notification, cancellationToken);

        logger.LogInformation(
            "Notification {NotificationId} removed at {DeletedAt} by user {UserId}",
            notificationId, deletedAt, recipientUserId);

        await PushUnreadCountAsync(recipientUserId, cancellationToken);
    }

    private async Task<long> CountUnreadAsync(Guid recipientUserId, CancellationToken cancellationToken) =>
        await notificationRepository.CountAsync(
            n => n.RecipientUserId.Value == recipientUserId 
                && n.ReadAt == null,
            cancellationToken);

    private async Task PushUnreadCountAsync(Guid recipientUserId, CancellationToken cancellationToken)
    {
        var unreadCount = await CountUnreadAsync(recipientUserId, cancellationToken);
        await realtimeNotifier.NotifyUnreadCountChangedAsync(recipientUserId, unreadCount, cancellationToken);
    }

    private async Task<Notification> FindNotificationAsync(
        Guid notificationId,
        Guid recipientUserId,
        CancellationToken cancellationToken)
    {
        var nid = NotificationId.Of(notificationId);
        var rid = RecipientUserId.Of(recipientUserId);

        return await notificationRepository
            .Where(n => n.Id == nid && n.RecipientUserId == rid)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Notification {notificationId} was not found.");
    }

    private static Expression<Func<Notification, bool>> CanBeMarkedAsRead(UtcTimestamp readAt) =>
        n => n.Status != NotificationStatus.Removed
            && n.ReadAt == null
            && n.CreatedAt.Value <= readAt.Value;
}