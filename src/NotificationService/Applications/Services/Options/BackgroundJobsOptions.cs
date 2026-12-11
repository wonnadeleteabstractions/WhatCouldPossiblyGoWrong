namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

/// <summary>
///     Background jobs configuration options.
/// </summary>
public sealed class BackgroundJobsOptions
{
    public const string SectionName = "BackgroundJobsSettings";

    public TimeSpan DeliveryPollInterval { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan DeliveryRetryBaseDelay { get; set; } = TimeSpan.FromSeconds(30);

    public TimeSpan CleanupInterval { get; set; } = TimeSpan.FromHours(1);

    public int CleanupBatchSize { get; set; } = 500;
}