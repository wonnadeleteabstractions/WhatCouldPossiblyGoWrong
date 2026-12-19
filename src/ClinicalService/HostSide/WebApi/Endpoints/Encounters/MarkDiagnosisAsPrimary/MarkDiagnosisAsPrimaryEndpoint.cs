using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.MarkDiagnosisAsPrimary;

/// <summary>
///     Maps the endpoint: makes the diagnosis the main diagnosis of the encounter.
/// </summary>
public sealed class MarkDiagnosisAsPrimaryEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkDiagnosisAsPrimary, MarkDiagnosisAsPrimaryHandler.Handle)
            .WithName(EndpointName.MarkDiagnosisAsPrimary)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}