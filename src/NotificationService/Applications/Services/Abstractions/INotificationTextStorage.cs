using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;

/// <summary>
///     Source of notification texts.
/// </summary>
public interface INotificationTextStorage
{
    /// <summary>
    ///     Renders the title and content of a notification type.
    /// </summary>
    ValueTask<NotificationText> RenderAsync(
        string type,
        IReadOnlyDictionary<string, string> data,
        CancellationToken cancellationToken);
}