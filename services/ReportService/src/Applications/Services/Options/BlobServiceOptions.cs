namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;

/// <summary>
///     Blob service configuration options.
/// </summary>
public sealed class BlobServiceOptions
{
    public const string SectionName = "BlobServiceSettings";

    public string Address { get; set; } = string.Empty;

    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

    public string OwnerService { get; set; } = "report-service";
}