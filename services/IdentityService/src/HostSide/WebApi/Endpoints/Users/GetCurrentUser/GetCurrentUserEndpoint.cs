using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GetCurrentUser;

/// <summary>
///     Maps the endpoint for getting the current user.
/// </summary>
public sealed class GetCurrentUserEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.CurrentUser, GetCurrentUserHandler.Handle)
            .WithName(EndpointName.GetCurrentUser)
            .WithTags(EndpointTag.Users)
            .Produces<UserResponse>()
            .RequireAuthorization();
    }
}
