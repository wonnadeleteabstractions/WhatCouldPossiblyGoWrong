using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetUserSessions;

/// <summary>
///     Handles <see cref="GetUserSessionsQuery"/>.
/// </summary>
public sealed class GetUserSessionsQueryHandler(
    IUserService userService)
    : IQueryHandler<GetUserSessionsQuery, IReadOnlyList<UserSessionResponse>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<UserSessionResponse>> Handle(
        GetUserSessionsQuery request,
        CancellationToken cancellationToken)
    {
        return await userService.GetUserSessionsAsync(
            request.UserId,
            request.CurrentSessionId,
            cancellationToken);
    }
}