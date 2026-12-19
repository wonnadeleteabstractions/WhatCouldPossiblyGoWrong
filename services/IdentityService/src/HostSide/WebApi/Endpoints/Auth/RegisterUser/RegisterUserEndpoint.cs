using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.RegisterUser;

/// <summary>
///     Maps the endpoint for registering a new user.
/// </summary>
public sealed class RegisterUserEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Register, RegisterUserHandler.Handle)
            .WithName(EndpointName.RegisterUser)
            .WithTags(EndpointTag.Auth)
            .Produces<UserResponse>()
            .WithRateLimit(maxRequests: 5)
            .AllowAnonymous();
    }
}
