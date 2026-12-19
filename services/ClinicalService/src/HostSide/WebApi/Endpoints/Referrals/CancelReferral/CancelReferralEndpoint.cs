using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.CancelReferral;

/// <summary>
///     Maps the endpoint: cancels an unused referral issued by the current doctor.
/// </summary>
public sealed class CancelReferralEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.CancelReferral, CancelReferralHandler.Handle)
            .WithName(EndpointName.CancelReferral)
            .WithTags(EndpointTag.Referrals)
            .Produces<ReferralResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}