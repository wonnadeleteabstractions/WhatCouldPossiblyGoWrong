using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.TerminateSession;

/// <summary>
///     Maps the endpoint for terminating a session of the current user.
/// </summary>
public sealed class TerminateSessionEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(Routes.Session, TerminateSessionHandler.Handle)
            .WithName(EndpointName.TerminateSession)
            .WithTags(EndpointTag.Sessions)
            .RequireAuthorization();
    }
}
