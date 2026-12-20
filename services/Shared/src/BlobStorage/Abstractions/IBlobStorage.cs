namespace WhatCouldPossiblyGoWrong.Shared.BlobStorage.Abstractions;

/// <summary>
///     Defines operations in blob storage.
/// </summary>
public interface IBlobStorage
{
    /// <summary>
    ///     Uploads an object to specified bucket.
    /// </summary>
    Task UploadAsync(
        string bucketName,
        string objectKey,
        Stream payload,
        long? size,
        string contentType,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Download an object into memory.
    /// </summary>
    Task<MemoryStream> DownloadAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Downloads an object into a redeable stream and owned by the caller.
    /// </summary>
    Task<Stream> OpenReadAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns an object metadata.
    /// </summary>
    Task<BlobMetadata?> GetMetadataAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Removes an object idempotently.
    /// </summary>
    Task DeleteAsync(
        string bucketName,
        string objectKey,
        CancellationToken cancellationToken);
}