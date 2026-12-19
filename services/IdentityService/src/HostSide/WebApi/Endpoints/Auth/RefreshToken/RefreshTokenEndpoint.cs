using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Auth.RefreshToken;

/// <summary>
///     Maps the endpoint for renewing the access and refresh tokens.
/// </summary>
/// <remarks>
///     Anonymous: the access token is usually already expired when this endpoint is called.
/// </remarks>
public sealed class RefreshTokenEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.Refresh, RefreshTokenHandler.Handle)
            .WithName(EndpointName.RefreshToken)
            .WithTags(EndpointTag.Auth)
            .Produces<TokensPairResponse>()
            .WithRateLimit(maxRequests: 30)
            .AllowAnonymous();
    }
}
