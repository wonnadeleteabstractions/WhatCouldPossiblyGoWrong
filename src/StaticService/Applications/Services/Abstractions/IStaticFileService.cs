namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;

/// <summary>
///     Serves static files.
/// </summary>
public interface IStaticFileService
{
    /// <summary>
    ///     Returns the file or throws when it does not exist.
    /// </summary>
    Task<StaticFile> GetAsync(
        string collectionName,
        string name,
        CancellationToken cancellationToken);
}