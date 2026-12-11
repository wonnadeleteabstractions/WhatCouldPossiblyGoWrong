using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

/// <summary>
///     Reads static files from <c>{RootPath}/{collection}/{name}</c>.
/// </summary>
public sealed class FileSystemStaticFileStorage(
    IOptions<StaticStorageOptions> staticStorageOptions) : IStaticFileStorage
{
    private readonly string _rootPath = Path.GetFullPath(staticStorageOptions.Value.RootPath);

    /// <inheritdoc />
    public async Task<byte[]?> ReadAsync(
        string collection,
        string name,
        CancellationToken cancellationToken)
    {
        if (!StaticFilePathRules.IsSafeSegment(collection) || !StaticFilePathRules.IsSafeSegment(name))
        {
            throw new ArgumentException("Collection or file name contains invalid characters.");
        }

        var path = Path.GetFullPath(Path.Combine(_rootPath, collection, name));

        if (!path.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new ArgumentException("Path is outside of the storage root.");
        }

        return File.Exists(path)
            ? await File.ReadAllBytesAsync(path, cancellationToken)
            : null;
    }
}