namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Endpoints.Notifications;

internal static class Routes
{
    public const string Notifications = "notifications";
    public const string Notification = "notifications/{notificationId:guid}";
    public const string UnreadCount = "notifications/unread-count";
    public const string MarkAsRead = "notifications/{notificationId:guid}/read";
    public const string MarkManyAsRead = "notifications/read";
    public const string MarkAllAsRead = "notifications/read-all";
    public const string Dismiss = "notifications/{notificationId:guid}/dismiss";
}