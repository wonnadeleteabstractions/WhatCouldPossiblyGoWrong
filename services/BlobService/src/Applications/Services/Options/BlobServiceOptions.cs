namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Options;

/// <summary>
///     Blob service configuration options.
/// </summary>
public sealed class BlobServiceOptions
{
    public const string SectionName = "BlobServiceSettings";

    public string Bucket { get; set; } = "wcpgw-files";

    public string? PublicEndpoint { get; set; }

    public bool PublicUseSsl { get; set; }

    public string Region { get; set; } = "us-east-1";

    public TimeSpan DownloadUrlLifetime { get; set; } = TimeSpan.FromMinutes(5);
}