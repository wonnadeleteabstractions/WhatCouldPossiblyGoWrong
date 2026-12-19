using System.Globalization;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Consumers.Clinical;

/// <summary>
///     Formats values shown in clinical notifications.
/// </summary>
public static class ClinicalNotificationFormat
{
    /// <summary>
    ///     Formats a point in time, e.g. "2026-12-19 21:40 UTC".
    /// </summary>
    public static string Format(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);

    /// <summary>
    ///     Formats a calendar date, e.g. "2026-12-19".
    /// </summary>
    public static string FormatDate(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}