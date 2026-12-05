using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;

public sealed class Notification
{
    public Guid Id { get; private set; }

    public Guid RecipientUserId { get; private set; }

    public Guid? SourceId { get; private set; }

    public string SourceType { get; private set; }

    public string? TemplateKey { get; private set; }

    public string Title { get; private set; }

    public string Content { get; private set; }

    public IReadOnlyDictionary<string, string> Data { get; private set; }

    public NotificationStatus Status { get; private set; }

    public NotificationSeverity Severity { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ExpiresAt { get; private set; }

    public DateTimeOffset? ReadAt { get; private set; }

    public bool IsRead => ReadAt.HasValue;

    public DateTimeOffset? DismissedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }
}