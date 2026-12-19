using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Referrals.IssueReferral;

/// <summary>
///     Maps the endpoint: issues a referral to a specialist for the patient.
/// </summary>
public sealed class IssueReferralEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.IssueReferral, IssueReferralHandler.Handle)
            .WithName(EndpointName.IssueReferral)
            .WithTags(EndpointTag.Referrals)
            .Produces<ReferralResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}