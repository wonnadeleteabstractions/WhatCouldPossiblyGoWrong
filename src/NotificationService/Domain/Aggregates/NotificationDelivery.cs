using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;

public sealed class NotificationDelivery
{
    public Guid Id { get; private set; }

    public Guid NotificationId { get; private set; }

    public string? ExternalMessageId { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public DeliveryStatus Status { get; private set; }

    public string? DestinationAddress { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset? LastAttemptedAt { get; private set; }

    public string? LastErrorMessage { get; private set; }

    public DateTimeOffset? DeliveredAt { get; private set; }

    public DateTimeOffset? FailedAt { get; private set; }

    public DateTimeOffset? CreatedAt { get; private set; }
}