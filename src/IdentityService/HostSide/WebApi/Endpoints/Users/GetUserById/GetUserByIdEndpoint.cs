using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users.GetUserById;

/// <summary>
///     Maps the endpoint for getting a user by identifier.
/// </summary>
/// <remarks>
///     Exposes another user's personal data, so it is restricted to platform staff.
/// </remarks>
public sealed class GetUserByIdEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.User, GetUserByIdHandler.Handle)
            .WithName(EndpointName.GetUserById)
            .WithTags(EndpointTag.Users)
            .Produces<UserResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.PlatformAdministrator),
                nameof(UserRole.PlatformSupport)));
    }
}
