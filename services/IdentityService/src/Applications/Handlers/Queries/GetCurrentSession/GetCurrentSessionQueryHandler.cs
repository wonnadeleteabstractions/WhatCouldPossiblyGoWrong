using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Queries.GetCurrentSession;

/// <summary>
///     Handles <see cref="GetCurrentSessionQuery"/>.
/// </summary>
public sealed class GetCurrentSessionQueryHandler(
    IUserService userService)
    : IQueryHandler<GetCurrentSessionQuery, UserSessionResponse>
{
    /// <inheritdoc />
    public async Task<UserSessionResponse> Handle(
        GetCurrentSessionQuery request,
        CancellationToken cancellationToken)
    {
        return await userService.GetCurrentSessionAsync(
            request.UserId,
            request.CurrentSessionId,
            cancellationToken);
    }
}