namespace WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;

/// <summary>
///     Represents a short-lived download URL of a stored file.
/// </summary>
public sealed record DownloadUrlResponse(
    Guid FileId,
    string Url,
    DateTimeOffset ExpiresAt,
    string FileName,
    string ContentType,
    long Size);