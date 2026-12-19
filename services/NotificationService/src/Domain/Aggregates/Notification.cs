using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;

/// <summary>
///     Represents a notification aggregate.
/// </summary>
public sealed class Notification
{
    /// <summary>Default lifetime of a notification before it expires.</summary>
    public static readonly TimeSpan DefaultLifetime = TimeSpan.FromDays(30);

    /// <summary>Unique identifier of the notification.</summary>
    public NotificationId Id { get; }

    /// <summary>Identifier of the recipient user.</summary>
    public RecipientUserId RecipientUserId { get; }

    /// <summary>Optional identifier of the source entity that triggered the notification.</summary>
    public NotificationSourceId SourceId { get; }

    /// <summary>Optional type of the source entity.</summary>
    public NotificationSourceType SourceType { get; }

    /// <summary>Optional template key used for rendering.</summary>
    public NotificationTemplateKey TemplateKey { get; }

    /// <summary>Notification title.</summary>
    public NotificationTitle Title { get; }

    /// <summary>Notification body content.</summary>
    public NotificationContent Content { get; }

    /// <summary>Additional metadata payload for templates or clients.</summary>
    public IReadOnlyDictionary<string, string> Data { get; } = new Dictionary<string, string>();

    /// <summary>Relative route of the client that opens the subject of the notification.</summary>
    public NotificationLink? Link { get; private set; }

    /// <summary>Current lifecycle status of the notification.</summary>
    public NotificationStatus Status { get; set; }

    /// <summary>Severity level of the notification.</summary>
    public NotificationSeverity Severity { get; }

    /// <summary>Date and time when the notification was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Date and time when the notification expires (UTC).</summary>
    public UtcTimestamp ExpiresAt { get; }

    /// <summary>Date and time when the notification was read (UTC).</summary>
    public UtcTimestamp? ReadAt { get; private set; }

    /// <summary>Indicates whether the notification has been read.</summary>
    public bool IsRead => ReadAt.HasValue;

    /// <summary>Date and time when the notification was dismissed (UTC).</summary>
    public UtcTimestamp? DismissedAt { get; private set; }

    /// <summary>Date and time when the notification was soft-deleted (UTC).</summary>
    public UtcTimestamp? DeletedAt { get; private set; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Notification()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Notification(
        NotificationId id,
        RecipientUserId recipientUserId,
        NotificationTitle title,
        NotificationContent content,
        NotificationSeverity severity,
        UtcTimestamp createdAt,
        NotificationSourceId sourceId,
        NotificationSourceType sourceType,
        NotificationTemplateKey templateKey,
        NotificationLink? link,
        IReadOnlyDictionary<string, string> data)
    {
        Id = id;
        RecipientUserId = recipientUserId;
        Title = title;
        Content = content;
        Severity = severity;
        CreatedAt = createdAt;
        ExpiresAt = CalculateExpiration(createdAt);
        SourceId = sourceId;
        SourceType = sourceType;
        TemplateKey = templateKey;
        Link = link;
        Data = data;
        Status = NotificationStatus.Active;
    }

    /// <summary>
    ///     Creates a new notification.
    /// </summary>
    public static Notification Create(
        Guid id,
        Guid recipientUserId,
        string title,
        string content,
        NotificationSeverity severity,
        DateTimeOffset createdAt,
        Guid sourceId,
        string sourceType,
        string templateKey,
        string? link = null,
        IReadOnlyDictionary<string, string>? data = null)
    {
        var metadata = data is null
            ? new Dictionary<string, string>()
            : new Dictionary<string, string>(data);

        return new Notification(
            NotificationId.Of(id),
            RecipientUserId.Of(recipientUserId),
            NotificationTitle.Of(title),
            NotificationContent.Of(content),
            severity,
            UtcTimestamp.Of(createdAt),
            NotificationSourceId.Of(sourceId),
            NotificationSourceType.Of(sourceType),
            NotificationTemplateKey.Of(templateKey),
            link is not null ? NotificationLink.Of(link) : null,
            metadata);
    }

    /// <summary>
    ///     Updates the relative client route of the notification.
    /// </summary>
    public void SetLink(string? link)
    {
        if (Status is NotificationStatus.Removed)
        {
            throw new NotificationException(
                "This notification has been deleted and its link can no longer be changed.");
        }

        Link = link is not null ? NotificationLink.Of(link) : null;
    }

    /// <summary>
    ///     Marks the notification as read.
    /// </summary>
    public void MarkAsRead(DateTimeOffset readAt)
    {
        if (Status is NotificationStatus.Removed)
        {
            throw new NotificationException(
                "This notification has been deleted and can no longer be marked as read.");
        }

        if (IsRead)
        {
            return;
        }

        var timestamp = UtcTimestamp.Of(readAt);

        if (timestamp < CreatedAt)
        {
            throw new NotificationException(
                "The read time cannot be earlier than the time the notification was created.");
        }

        ReadAt = timestamp;
    }

    /// <summary>
    ///     Dismisses the notification so it no longer appears in active lists.
    /// </summary>
    public void Dismiss(DateTimeOffset dismissedAt)
    {
        if (Status is NotificationStatus.Removed)
        {
            throw new NotificationException(
                "This notification has been deleted and cannot be dismissed.");
        }

        if (Status is NotificationStatus.Dismissed)
        {
            return;
        }

        var timestamp = UtcTimestamp.Of(dismissedAt);

        if (timestamp < CreatedAt)
        {
            throw new NotificationException(
                "The dismissal time cannot be earlier than the time the notification was created.");
        }

        DismissedAt = timestamp;
        Status = NotificationStatus.Dismissed;
    }

    /// <summary>
    ///     Soft-deletes the notification.
    /// </summary>
    public void Remove(DateTimeOffset deletedAt)
    {
        if (Status is NotificationStatus.Removed)
        {
            return;
        }

        var timestamp = UtcTimestamp.Of(deletedAt);

        if (timestamp < CreatedAt)
        {
            throw new NotificationException(
                "The deletion time cannot be earlier than the time the notification was created.");
        }

        DeletedAt = timestamp;
        Status = NotificationStatus.Removed;
    }

    /// <summary>
    ///     Checks whether the notification has expired at the specified UTC time.
    /// </summary>
    public bool IsExpired(DateTimeOffset now) =>
        UtcTimestamp.Of(now) >= ExpiresAt;

    /// <summary>
    ///     Checks whether the notification can be permanently removed.
    /// </summary>
    public bool IsEligibleForCleanup(DateTimeOffset now) =>
        Status is NotificationStatus.Removed || IsExpired(now);

    private static UtcTimestamp CalculateExpiration(UtcTimestamp createdAt) =>
        UtcTimestamp.Of(createdAt.Value.Add(DefaultLifetime));
}