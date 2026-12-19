namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;

/// <summary>
///     Defines the possible outcomes of a delivery attempt.
/// </summary>
public enum DeliveryStatus
{
    Pending,
    Delivered,
    Failed
}