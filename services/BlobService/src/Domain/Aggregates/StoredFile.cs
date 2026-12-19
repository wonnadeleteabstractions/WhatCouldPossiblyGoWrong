using WhatCouldPossiblyGoWrong.BlobService.Domain.Enums;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.Aggregates;

/// <summary>
///     Represents a file kept in blob storage, together with its metadata and upload lifecycle.
/// </summary>
public sealed class StoredFile
{
    /// <summary>Unique identifier of the file.</summary>
    public StoredFileId Id { get; }

    /// <summary>Bucket the file's content is stored in.</summary>
    public BucketName Bucket { get; }

    /// <summary>Key the file's content is stored under inside the bucket.</summary>
    public ObjectKey ObjectKey { get; }

    /// <summary>Original name of the file.</summary>
    public FileName FileName { get; }

    /// <summary>MIME type of the file's content.</summary>
    public ContentType ContentType { get; }

    /// <summary>Size of the content declared by the client when the upload was initiated.</summary>
    public FileSize DeclaredSize { get; }

    /// <summary>Size of the content actually stored; set when the upload is confirmed.</summary>
    public FileSize? ActualSize { get; private set; }

    /// <summary>Service that owns the file.</summary>
    public OwnerService OwnerService { get; }

    /// <summary>Identifier of the user who uploaded the file.</summary>
    public UserId UploadedBy { get; }

    /// <summary>Current lifecycle status of the file.</summary>
    public StoredFileStatus Status { get; private set; }

    /// <summary>Date and time when the upload was initiated (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Date and time when the upload was confirmed (UTC).</summary>
    public UtcTimestamp? UploadedAt { get; private set; }

    /// <summary>Date and time when the file was deleted (UTC).</summary>
    public UtcTimestamp? DeletedAt { get; private set; }

    /// <summary>Whether the file's content is uploaded and can be downloaded.</summary>
    public bool IsAvailable => Status is StoredFileStatus.Uploaded;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private StoredFile()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private StoredFile(
        StoredFileId id,
        BucketName bucket,
        ObjectKey objectKey,
        FileName fileName,
        ContentType contentType,
        FileSize declaredSize,
        OwnerService ownerService,
        UserId uploadedBy,
        UtcTimestamp createdAt)
    {
        Id = id;
        Bucket = bucket;
        ObjectKey = objectKey;
        FileName = fileName;
        ContentType = contentType;
        DeclaredSize = declaredSize;
        OwnerService = ownerService;
        UploadedBy = uploadedBy;
        CreatedAt = createdAt;
        Status = StoredFileStatus.Pending;
    }

    /// <summary>
    ///     Registers a new file whose content is about to be uploaded.
    /// </summary>
    public static StoredFile Initiate(
        Guid id,
        string bucket,
        string objectKey,
        string fileName,
        string contentType,
        long declaredSizeBytes,
        string ownerService,
        Guid uploadedBy,
        DateTimeOffset createdAt)
    {
        return new StoredFile(
            StoredFileId.Of(id),
            BucketName.Of(bucket),
            ObjectKey.Of(objectKey),
            FileName.Of(fileName),
            ContentType.Of(contentType),
            FileSize.Of(declaredSizeBytes),
            OwnerService.Of(ownerService),
            UserId.Of(uploadedBy),
            UtcTimestamp.Of(createdAt));
    }

    /// <summary>
    ///     Confirms that the file's content has been uploaded, verifying its actual size against the declared one.
    /// </summary>
    public void ConfirmUpload(long actualSizeBytes, DateTimeOffset uploadedAt)
    {
        if (Status is StoredFileStatus.Deleted)
        {
            throw new BlobException("This file has been deleted and its upload can no longer be confirmed.");
        }

        if (Status is StoredFileStatus.Uploaded)
        {
            throw new BlobException("The upload of this file has already been confirmed.");
        }

        var timestamp = UtcTimestamp.Of(uploadedAt);

        if (timestamp < CreatedAt)
        {
            throw new BlobException(
                "The upload confirmation time cannot be earlier than the time the upload was initiated.");
        }

        var actualSize = FileSize.Of(actualSizeBytes);

        if (actualSize != DeclaredSize)
        {
            throw new BlobException(
                $"The uploaded content is {actualSize.Value} bytes, but {DeclaredSize.Value} bytes were declared.");
        }

        ActualSize = actualSize;
        UploadedAt = timestamp;
        Status = StoredFileStatus.Uploaded;
    }

    /// <summary>
    ///     Deletes the file. Deleting an already deleted file has no effect.
    /// </summary>
    public void Delete(DateTimeOffset deletedAt)
    {
        if (Status is StoredFileStatus.Deleted)
        {
            return;
        }

        var timestamp = UtcTimestamp.Of(deletedAt);

        if (timestamp < CreatedAt)
        {
            throw new BlobException("The deletion time cannot be earlier than the time the upload was initiated.");
        }

        DeletedAt = timestamp;
        Status = StoredFileStatus.Deleted;
    }
}