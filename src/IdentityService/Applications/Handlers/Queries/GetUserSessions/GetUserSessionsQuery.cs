using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserSessions;

/// <summary>
///     Query to retrieve all active sessions of a user.
/// </summary>
public sealed record GetUserSessionsQuery(
    Guid UserId,
    string? CurrentSessionId) : IQuery<IReadOnlyList<UserSessionResponse>>;