namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Helpers;

/// <summary>
///     Provides human-readable duration formatting.
/// </summary>
public static class DurationFormatter
{
    /// <summary>
    ///     Converts a time span into a human-readable duration.
    /// </summary>
    public static string Humanize(TimeSpan duration)
    {
        if (duration >= TimeSpan.FromHours(1))
        {
            var hours = (int)Math.Round(duration.TotalHours);
            return hours == 1 ? "1 hour" : $"{hours} hours";
        }

        var minutes = Math.Max(1, (int)Math.Round(duration.TotalMinutes));
        return minutes == 1 ? "1 minute" : $"{minutes} minutes";
    }
}