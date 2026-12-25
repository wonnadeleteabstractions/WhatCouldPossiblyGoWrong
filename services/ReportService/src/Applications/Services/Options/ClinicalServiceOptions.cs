namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;

/// <summary>
///     Clinical service REST API configuration options.
/// </summary>
public sealed class ClinicalServiceOptions
{
    public const string SectionName = "ClinicalServiceSettings";

    public string Address { get; set; } = string.Empty;

    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);

    public int RetryCount { get; set; } = 3;
}