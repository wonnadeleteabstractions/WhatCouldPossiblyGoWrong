using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GenerateEmailVerificationLink;

/// <summary>
///     Maps the endpoint for sending a new email verification link.
/// </summary>
public sealed class GenerateEmailVerificationLinkEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.EmailVerification, GenerateEmailVerificationLinkHandler.Handle)
            .WithName(EndpointName.GenerateEmailVerificationLink)
            .WithTags(EndpointTag.Users)
            .WithRateLimit(maxRequests: 3)
            .RequireAuthorization();
    }
}
