using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;

/// <summary>
///     Represents a delivery attempt record.
/// </summary>
public sealed class NotificationDelivery
{
    /// <summary>Maximum number of delivery attempts before marking the delivery as permanently failed.</summary>
    public const int MaxAttempts = 5;

    /// <summary>Unique identifier of the delivery record.</summary>
    public NotificationDeliveryId Id { get; }

    /// <summary>Identifier of the associated notification.</summary>
    public NotificationId NotificationId { get; }

    /// <summary>Optional identifier assigned by an external delivery provider.</summary>
    public ExternalMessageId? ExternalMessageId { get; private set; }

    /// <summary>Delivery channel.</summary>
    public NotificationChannel Channel { get; }

    /// <summary>Current delivery status.</summary>
    public DeliveryStatus Status { get; private set; }

    /// <summary>Optional destination address.</summary>
    public DeliveryDestination? DestinationAddress { get; }

    /// <summary>Total number of delivery attempts made so far.</summary>
    public int AttemptCount { get; private set; }

    /// <summary>Date and time of the most recent delivery attempt (UTC).</summary>
    public UtcTimestamp? LastAttemptedAt { get; private set; }

    /// <summary>Error message from the most recent failed attempt.</summary>
    public DeliveryErrorMessage? LastErrorMessage { get; private set; }

    /// <summary>Date and time when the notification was successfully delivered (UTC).</summary>
    public UtcTimestamp? DeliveredAt { get; private set; }

    /// <summary>Date and time when the delivery permanently failed (UTC).</summary>
    public UtcTimestamp? FailedAt { get; private set; }

    /// <summary>Date and time when the delivery record was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Indicates whether another delivery attempt can be made.</summary>
    public bool CanRetry => Status is DeliveryStatus.Pending && AttemptCount < MaxAttempts;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private NotificationDelivery()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private NotificationDelivery(
        NotificationDeliveryId id,
        NotificationId notificationId,
        NotificationChannel channel,
        UtcTimestamp createdAt,
        DeliveryDestination? destinationAddress)
    {
        if (channel is NotificationChannel.Email && !destinationAddress.HasValue)
        {
            throw new NotificationException(
                "A destination address is required to deliver a notification via email.");
        }

        Id = id;
        NotificationId = notificationId;
        Channel = channel;
        CreatedAt = createdAt;
        DestinationAddress = destinationAddress;
        Status = DeliveryStatus.Pending;
        AttemptCount = 0;
    }

    /// <summary>
    ///     Creates a new notification delivery record.
    /// </summary>
    public static NotificationDelivery Create(
        Guid id,
        Guid notificationId,
        NotificationChannel channel,
        DateTimeOffset createdAt,
        string? destinationAddress = null)
    {
        return new NotificationDelivery(
            NotificationDeliveryId.Of(id),
            NotificationId.Of(notificationId),
            channel,
            UtcTimestamp.Of(createdAt),
            destinationAddress is not null 
                ? DeliveryDestination.Of(destinationAddress) 
                : null);
    }

    /// <summary>
    ///     Marks the delivery as successfully completed.
    /// </summary>
    public void MarkAsDelivered(DateTimeOffset deliveredAt, string? externalMessageId = null)
    {
        if (Status is DeliveryStatus.Delivered)
        {
            return;
        }

        if (Status is DeliveryStatus.Failed)
        {
            throw new NotificationException(
                "This notification delivery has already failed and cannot be marked as delivered.");
        }

        var timestamp = UtcTimestamp.Of(deliveredAt);

        if (timestamp < CreatedAt)
        {
            throw new NotificationException(
                "The delivery time cannot be earlier than the time the delivery was created.");
        }

        AttemptCount++;
        LastAttemptedAt = timestamp;
        DeliveredAt = timestamp;
        LastErrorMessage = null;
        ExternalMessageId = externalMessageId is not null
            ? ValueObjects.ExternalMessageId.Of(externalMessageId)
            : null;
        Status = DeliveryStatus.Delivered;
    }

    /// <summary>
    ///     Records a failed delivery attempt and transitions to failed status once the maximum attempts are reached.
    /// </summary>
    public void RecordFailure(DateTimeOffset attemptedAt, string errorMessage)
    {
        if (Status is DeliveryStatus.Delivered)
        {
            throw new NotificationException(
                "This notification has already been delivered and cannot be marked as failed.");
        }

        if (Status is DeliveryStatus.Failed)
        {
            throw new NotificationException(
                "This notification delivery has already failed and cannot be retried.");
        }

        var timestamp = UtcTimestamp.Of(attemptedAt);

        if (timestamp < CreatedAt)
        {
            throw new NotificationException(
                "The attempt time cannot be earlier than the time the delivery was created.");
        }

        AttemptCount++;
        LastAttemptedAt = timestamp;
        LastErrorMessage = DeliveryErrorMessage.Of(errorMessage);

        if (AttemptCount >= MaxAttempts)
        {
            FailedAt = timestamp;
            Status = DeliveryStatus.Failed;
        }
    }
}