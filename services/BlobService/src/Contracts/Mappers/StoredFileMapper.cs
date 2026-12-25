using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.BlobService.Contracts.Mappers;

/// <summary>
///     Maps stored files to their response representation.
/// </summary>
public static class StoredFileMapper
{
    /// <summary>
    ///     Maps a stored file to its response representation.
    /// </summary>
    public static StoredFileResponse ToResponse(this StoredFile storedFile) =>
        new(
            storedFile.Id.Value,
            storedFile.OwnerService.Value,
            storedFile.FileName.Value,
            storedFile.ContentType.Value,
            (storedFile.ActualSize ?? storedFile.DeclaredSize).Value,
            storedFile.Status.ToString(),
            storedFile.UploadedBy.Value,
            storedFile.CreatedAt.Value,
            storedFile.UploadedAt?.Value);
}