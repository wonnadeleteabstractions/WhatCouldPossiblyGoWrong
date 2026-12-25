using WhatCouldPossiblyGoWrong.BlobService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Queries.GetDownloadUrl;

/// <summary>
///     Handles <see cref="GetDownloadUrlQuery"/>.
/// </summary>
public sealed class GetDownloadUrlQueryHandler(
    IStoredFileService storedFileService,
    TimeProvider timeProvider) : IQueryHandler<GetDownloadUrlQuery, DownloadUrlResponse>
{
    /// <inheritdoc />
    public async Task<DownloadUrlResponse> Handle(
        GetDownloadUrlQuery request,
        CancellationToken cancellationToken)
    {
        return await storedFileService.GetDownloadUrlAsync(
            request.FileId,
            request.OwnerService,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}