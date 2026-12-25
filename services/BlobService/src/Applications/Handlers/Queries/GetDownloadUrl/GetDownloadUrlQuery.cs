using WhatCouldPossiblyGoWrong.BlobService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers.Queries.GetDownloadUrl;

/// <summary>
///     Query to get a short-lived download URL of a file of the owner service.
/// </summary>
public sealed record GetDownloadUrlQuery(
    Guid FileId,
    string OwnerService) : IQuery<DownloadUrlResponse>;