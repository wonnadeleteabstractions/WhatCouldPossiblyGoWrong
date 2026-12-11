using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Handlers.Queries.GetFile;

/// <summary>
///     Handles <see cref="GetFileQuery"/>.
/// </summary>
public sealed class GetFileQueryHandler(
    IStaticFileService staticFileService) : IQueryHandler<GetFileQuery, StaticFile>
{
    /// <inheritdoc />
    public async Task<StaticFile> Handle(
        GetFileQuery request,
        CancellationToken cancellationToken)
    {
        return await staticFileService.GetAsync(
            request.Collection,
            request.Name,
            cancellationToken);
    }
}