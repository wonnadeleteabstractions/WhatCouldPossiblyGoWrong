using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.GetUserSessions;

/// <summary>
///     Maps the endpoint for getting the active sessions of the current user.
/// </summary>
public sealed class GetUserSessionsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Sessions, GetUserSessionsHandler.Handle)
            .WithName(EndpointName.GetUserSessions)
            .WithTags(EndpointTag.Sessions)
            .Produces<IReadOnlyList<UserSessionResponse>>()
            .RequireAuthorization();
    }
}
