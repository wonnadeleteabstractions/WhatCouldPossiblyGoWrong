namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Requests;

/// <summary>
///     Request to mark several notifications as read.
/// </summary>
public sealed record MarkManyNotificationsAsReadRequest(
    IReadOnlyCollection<Guid> NotificationIds);