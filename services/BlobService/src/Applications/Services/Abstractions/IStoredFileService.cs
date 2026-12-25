using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;

/// <summary>
///     Defines stored file operations.
/// </summary>
public interface IStoredFileService
{
    /// <summary>
    ///     Uploads the content to blob storage and registers the file.
    /// </summary>
    Task<StoredFileResponse> UploadAsync(
        string ownerService,
        string fileName,
        string contentType,
        long size,
        Guid uploadedBy,
        Stream content,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Returns a short-lived download URL of an uploaded file of the owner service.
    /// </summary>
    Task<DownloadUrlResponse> GetDownloadUrlAsync(
        Guid fileId,
        string ownerService,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Deletes a file of the owner service.
    /// </summary>
    Task DeleteAsync(
        Guid fileId,
        string ownerService,
        DateTimeOffset now,
        CancellationToken cancellationToken);
}