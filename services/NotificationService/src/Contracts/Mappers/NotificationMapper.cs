using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Mappers;

/// <summary>
///     Provides mappings between notification domain entities and response contracts.
/// </summary>
public static class NotificationMapper
{
    /// <summary>
    ///     Maps a notification to its response representation.
    /// </summary>
    public static NotificationResponse ToResponse(this Notification notification) =>
        new(
            notification.Id.Value,
            notification.RecipientUserId.Value,
            notification.Title.Value,
            notification.Content.Value,
            notification.Severity.ToString(),
            notification.Status.ToString(),
            notification.SourceId.Value,
            notification.SourceType.Value,
            notification.TemplateKey.Value,
            notification.Data,
            notification.IsRead,
            notification.CreatedAt.Value,
            notification.ExpiresAt.Value,
            notification.ReadAt?.Value,
            notification.DismissedAt?.Value);
}