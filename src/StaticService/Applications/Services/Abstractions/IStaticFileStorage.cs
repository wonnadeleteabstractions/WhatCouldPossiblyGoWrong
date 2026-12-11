namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;

/// <summary>
///     Physical storage of static files.
/// </summary>
public interface IStaticFileStorage
{
    /// <summary>
    ///     Returns the file content, or null when the file does not exist.
    /// </summary>
    Task<byte[]?> ReadAsync(
        string collection,
        string name,
        CancellationToken cancellationToken);
}