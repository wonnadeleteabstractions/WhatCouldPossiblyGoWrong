using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;
using WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Handlers.Queries.GetFile;

/// <summary>
///     Query to get a static file.
/// </summary>
public sealed record GetFileQuery(
    string Collection,
    string Name) : IQuery<StaticFile>;