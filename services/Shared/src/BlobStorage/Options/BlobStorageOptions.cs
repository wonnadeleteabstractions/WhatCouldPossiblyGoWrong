namespace WhatCouldPossiblyGoWrong.Shared.BlobStorage.Options;

/// <summary>
///     Blob storage configuration options.
/// </summary>
public sealed class BlobStorageOptions
{
    public const string SectionName = "BlobStorageSettings";

    public string Endpoint { get; set; } = "localhost:9000";

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public bool UseSsl { get; set; }

    public long MaxInMemoryDownloadBytes { get; set; } = 16L * 1024 * 1024;
}