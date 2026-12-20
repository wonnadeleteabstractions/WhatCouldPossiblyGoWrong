namespace WhatCouldPossiblyGoWrong.Shared.BlobStorage;

/// <summary>
///     Blob metadata.
/// </summary>
public sealed record BlobMetadata(
    long Size,
    string ContentType,
    string ETag,
    DateTimeOffset LastModifiedAt);