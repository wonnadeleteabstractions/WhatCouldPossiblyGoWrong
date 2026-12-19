using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetCurrentSession;

/// <summary>
///     Query to retrieve the current session of a user.
/// </summary>
public sealed record GetCurrentSessionQuery(
    Guid UserId,
    string? CurrentSessionId) : IQuery<UserSessionResponse>;