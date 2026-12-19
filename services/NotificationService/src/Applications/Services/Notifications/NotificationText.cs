namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

/// <summary>
///     Represents the rendered title and content of a notification.
/// </summary>
public sealed record NotificationText(
    string Title,
    string Content);