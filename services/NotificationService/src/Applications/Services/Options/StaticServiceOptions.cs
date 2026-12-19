namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

/// <summary>
///     Static service configuration options.
/// </summary>
public sealed class StaticServiceOptions
{
    public const string SectionName = "StaticServiceSettings";

    public string Address { get; set; } = string.Empty;

    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan CacheDuration { get; set; } = TimeSpan.FromMinutes(10);
}