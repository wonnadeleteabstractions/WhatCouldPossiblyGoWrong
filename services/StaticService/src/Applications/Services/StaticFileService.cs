using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

/// <summary>
///     Serves static files from the storage.
/// </summary>
public sealed class StaticFileService(
    IStaticFileStorage storage) : IStaticFileService
{
    /// <inheritdoc />
    public async Task<StaticFile> GetAsync(
        string collectionName,
        string name,
        CancellationToken cancellationToken)
    {
        var content = await storage.ReadAsync(collectionName, name, cancellationToken)
            ?? throw new NotFoundException($"File '{collectionName}/{name}' was not found.");

        return new StaticFile(content, ContentTypeResolver.Resolve(name));
    }
}