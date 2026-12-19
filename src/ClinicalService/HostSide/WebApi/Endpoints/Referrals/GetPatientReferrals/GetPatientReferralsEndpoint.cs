using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.GetPatientReferrals;

/// <summary>
///     Maps the endpoint: returns a page of the patient's referrals, newest first.
/// </summary>
public sealed class GetPatientReferralsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetPatientReferrals, GetPatientReferralsHandler.Handle)
            .WithName(EndpointName.GetPatientReferrals)
            .WithTags(EndpointTag.Referrals)
            .Produces<PagedResponse<ReferralResponse>>()
            .RequireAuthorization();
    }
}