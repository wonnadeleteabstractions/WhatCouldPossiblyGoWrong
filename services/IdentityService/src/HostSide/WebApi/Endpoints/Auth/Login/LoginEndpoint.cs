using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.Login;

/// <summary>
///     Maps the endpoint for authenticating a user.
/// </summary>
public sealed class LoginEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Login, LoginHandler.Handle)
            .WithName(EndpointName.Login)
            .WithTags(EndpointTag.Auth)
            .Produces<TokensPairResponse>()
            .WithRateLimit(maxRequests: 10)
            .AllowAnonymous();
    }
}
