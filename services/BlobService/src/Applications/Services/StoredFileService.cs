using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.BlobStorage.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Services;

/// <summary>
///     Stored files.
/// </summary>
public sealed class StoredFileService(
    IRepository<StoredFile, Guid> storedFileRepository,
    IBlobStorage blobStorage,
    IBlobUrlSigner blobUrlSigner,
    IOptions<BlobServiceOptions> blobServiceOptions,
    ILogger<StoredFileService> logger) : IStoredFileService
{
    private readonly BlobServiceOptions _options = blobServiceOptions.Value;

    /// <inheritdoc />
    public async Task<StoredFileResponse> UploadAsync(
        string ownerService,
        string fileName,
        string contentType,
        long size,
        Guid uploadedBy,
        Stream content,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var id = Guid.CreateVersion7();

        var storedFile = StoredFile.Initiate(
            id,
            _options.Bucket,
            BuildObjectKey(ownerService, id, fileName, now),
            fileName,
            contentType,
            size,
            ownerService,
            uploadedBy,
            now);

        var bucket = storedFile.Bucket.Value;
        var objectKey = storedFile.ObjectKey.Value;

        await blobStorage.UploadAsync(
            bucket,
            objectKey,
            content,
            storedFile.DeclaredSize.Value,
            storedFile.ContentType.Value,
            cancellationToken);

        try
        {
            var metadata = await blobStorage.GetMetadataAsync(bucket, objectKey, cancellationToken)
                ?? throw new InvalidOperationException($"Object '{objectKey}' was not found right after its upload.");

            storedFile.ConfirmUpload(metadata.Size, now);
            await storedFileRepository.CreateAsync(storedFile, cancellationToken);
        }
        catch
        {
            await blobStorage.DeleteAsync(bucket, objectKey, CancellationToken.None);
            throw;
        }

        logger.LogInformation(
            "File {FileId} with {Size} bytes uploaded by {OwnerService} on behalf of user {UserId}",
            storedFile.Id, size, ownerService, uploadedBy);

        return storedFile.ToResponse();
    }

    /// <inheritdoc />
    public async Task<DownloadUrlResponse> GetDownloadUrlAsync(
        Guid fileId,
        string ownerService,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var storedFile = await FindOwnedFileAsync(fileId, ownerService, tracking: false, cancellationToken);

        if (!storedFile.IsAvailable)
        {
            throw FileNotFound(fileId);
        }

        var lifetime = _options.DownloadUrlLifetime;

        var url = await blobUrlSigner.SignDownloadAsync(
            storedFile.Bucket.Value,
            storedFile.ObjectKey.Value,
            storedFile.FileName.Value,
            lifetime,
            cancellationToken);

        return new DownloadUrlResponse(
            storedFile.Id.Value,
            url,
            now.Add(lifetime),
            storedFile.FileName.Value,
            storedFile.ContentType.Value,
            (storedFile.ActualSize ?? storedFile.DeclaredSize).Value);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(
        Guid fileId,
        string ownerService,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var storedFile = await FindOwnedFileAsync(fileId, ownerService, tracking: true, cancellationToken);

        storedFile.Delete(now);
        await storedFileRepository.UpdateAsync(storedFile, cancellationToken);

        await blobStorage.DeleteAsync(
            storedFile.Bucket.Value,
            storedFile.ObjectKey.Value,
            cancellationToken);

        logger.LogInformation(
            "File {FileId} deleted by {OwnerService}",
            fileId, ownerService);
    }

    /// <summary>
    ///     Loads a file of the owner service.
    /// </summary>
    private async Task<StoredFile> FindOwnedFileAsync(
        Guid fileId,
        string ownerService,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var id = StoredFileId.Of(fileId);
        var owner = OwnerService.Of(ownerService);
        var query = storedFileRepository.AsQueryable();

        query = tracking 
            ? query.AsTracking() 
            : query.AsNoTracking();

        var storedFile = await query
            .Where(f => f.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        return storedFile is not null && storedFile.OwnerService == owner
            ? storedFile
            : throw FileNotFound(fileId);
    }

    /// <summary>
    ///     Builds "{owner}/{yyyy}/{MM}/{id}{extension}".
    /// </summary>
    private static string BuildObjectKey(
        string ownerService,
        Guid id,
        string fileName,
        DateTimeOffset now)
    {
        var extension = FileName.Of(fileName).Extension;
        var month = now.ToString("yyyy/MM", CultureInfo.InvariantCulture);

        return $"{OwnerService.Of(ownerService).Value}/{month}/{id:N}{extension}";
    }

    private static NotFoundException FileNotFound(Guid fileId) =>
        new($"File {fileId} was not found.");
}