using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions.GetCurrentSession;

/// <summary>
///     Maps the endpoint for getting the current session.
/// </summary>
public sealed class GetCurrentSessionEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.CurrentSession, GetCurrentSessionHandler.Handle)
            .WithName(EndpointName.GetCurrentSession)
            .WithTags(EndpointTag.Sessions)
            .Produces<UserSessionResponse>()
            .RequireAuthorization();
    }
}
