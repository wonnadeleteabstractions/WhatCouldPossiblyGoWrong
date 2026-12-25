namespace WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;

/// <summary>
///     Represents a stored file.
/// </summary>
public sealed record StoredFileResponse(
    Guid Id,
    string OwnerService,
    string FileName,
    string ContentType,
    long Size,
    string Status,
    Guid UploadedBy,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UploadedAt);