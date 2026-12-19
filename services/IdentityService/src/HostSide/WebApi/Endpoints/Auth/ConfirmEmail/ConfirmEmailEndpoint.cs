using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.ConfirmEmail;

/// <summary>
///     Maps the endpoint for confirming a user's email address.
/// </summary>
public sealed class ConfirmEmailEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ConfirmEmail, ConfirmEmailHandler.Handle)
            .WithName(EndpointName.ConfirmEmail)
            .WithTags(EndpointTag.Auth)
            .Produces<UserResponse>()
            .WithRateLimit(maxRequests: 10)
            .AllowAnonymous();
    }
}
