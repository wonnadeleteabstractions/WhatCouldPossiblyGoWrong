using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.GetReferral;

/// <summary>
///     Maps the endpoint: returns a referral.
/// </summary>
public sealed class GetReferralEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetReferral, GetReferralHandler.Handle)
            .WithName(EndpointName.GetReferral)
            .WithTags(EndpointTag.Referrals)
            .Produces<ReferralResponse>()
            .RequireAuthorization();
    }
}