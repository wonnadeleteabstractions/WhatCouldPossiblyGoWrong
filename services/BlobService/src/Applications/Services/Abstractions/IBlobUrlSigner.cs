namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;

/// <summary>
///     Creates pre-signed URLs to objects in blob storage.
/// </summary>
public interface IBlobUrlSigner
{
    /// <summary>
    ///     Returns a URL that lets anyone holding it download the object until it expires.
    /// </summary>
    Task<string> SignDownloadAsync(
        string bucketName,
        string objectKey,
        string fileName,
        TimeSpan lifetime,
        CancellationToken cancellationToken);
}