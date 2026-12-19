using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.ChangeEmail;

/// <summary>
///     Maps the endpoint for changing the current user's email address.
/// </summary>
public sealed class ChangeEmailEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.Email, ChangeEmailHandler.Handle)
            .WithName(EndpointName.ChangeEmail)
            .WithTags(EndpointTag.Users)
            .Produces<UserResponse>()
            .WithRateLimit(maxRequests: 5)
            .RequireAuthorization();
    }
}
