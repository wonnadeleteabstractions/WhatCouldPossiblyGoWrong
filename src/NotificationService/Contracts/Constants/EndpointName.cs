namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;

/// <summary>
///     Defines notification API endpoint names.
/// </summary>
public static class EndpointName
{
    public const string GetNotifications = nameof(GetNotifications);
    public const string GetUnreadNotificationsCount = nameof(GetUnreadNotificationsCount);
    public const string MarkNotificationAsRead = nameof(MarkNotificationAsRead);
    public const string MarkManyNotificationsAsRead = nameof(MarkManyNotificationsAsRead);
    public const string MarkAllNotificationsAsRead = nameof(MarkAllNotificationsAsRead);
    public const string DismissNotification = nameof(DismissNotification);
    public const string RemoveNotification = nameof(RemoveNotification);
}