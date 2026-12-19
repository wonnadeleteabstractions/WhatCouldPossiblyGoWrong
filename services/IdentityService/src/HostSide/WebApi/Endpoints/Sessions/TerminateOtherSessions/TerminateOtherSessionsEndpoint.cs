using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.TerminateOtherSessions;

/// <summary>
///     Maps the endpoint for terminating all sessions of the current user except the current one.
/// </summary>
public sealed class TerminateOtherSessionsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.TerminateOthers, TerminateOtherSessionsHandler.Handle)
            .WithName(EndpointName.TerminateOtherSessions)
            .WithTags(EndpointTag.Sessions)
            .Produces<TerminatedSessionsResponse>()
            .RequireAuthorization();
    }
}
