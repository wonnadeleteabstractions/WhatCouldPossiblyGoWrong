using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GrantEmergencyAccess;

/// <summary>
///     Maps the endpoint: takes emergency access to a patient's medical card for 24 hours. Requires a reason and is logged.
/// </summary>
public sealed class GrantEmergencyAccessEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.GrantEmergencyAccess, GrantEmergencyAccessHandler.Handle)
            .WithName(EndpointName.GrantEmergencyAccess)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<AccessGrantResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}