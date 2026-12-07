using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;

/// <summary>
///     Defines notification management operations.
/// </summary>
public interface INotificationService
{
    /// <summary>
    ///     Creates a notification for the specified recipient.
    /// </summary>
    Task<NotificationResponse?> CreateAsync(
        Guid recipientUserId,
        Guid sourceId,
        string type,
        IReadOnlyDictionary<string, string> data,
        DateTimeOffset occurredAt,
        string sourceType,
        string? recipientEmail = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a paginated list of recipient notifications.
    /// </summary>
    Task<PagedResponse<NotificationResponse>> GetPageAsync(
        Guid recipientUserId,
        bool unreadOnly,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retrieves the recipient's unread notification count.
    /// </summary>
    Task<UnreadCountResponse> GetUnreadCountAsync(
        Guid recipientUserId,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks a notification as read.
    /// </summary>
    Task MarkAsReadAsync(
        Guid notificationId,
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks multiple notifications as read.
    /// </summary>
    Task MarkManyAsReadAsync(
        IReadOnlyCollection<Guid> notificationIds,
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Marks all recipient notifications as read.
    /// </summary>
    Task MarkAllAsReadAsync(
        Guid recipientUserId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Dismisses a notification.
    /// </summary>
    Task DismissAsync(
        Guid recipientUserId,
        Guid notificationId,
        DateTimeOffset dismissedAt,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Removes a notification.
    /// </summary>
    Task RemoveAsync(
        Guid recipientUserId,
        Guid notificationId,
        DateTimeOffset deletedAt,
        CancellationToken cancellationToken);
}