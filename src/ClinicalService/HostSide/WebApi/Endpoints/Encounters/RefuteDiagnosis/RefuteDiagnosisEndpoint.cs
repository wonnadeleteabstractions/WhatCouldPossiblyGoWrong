using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.RefuteDiagnosis;

/// <summary>
///     Maps the endpoint: rules a diagnosis out.
/// </summary>
public sealed class RefuteDiagnosisEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RefuteDiagnosis, RefuteDiagnosisHandler.Handle)
            .WithName(EndpointName.RefuteDiagnosis)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}