using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.AddDiagnosis;

/// <summary>
///     Maps the endpoint: establishes a diagnosis. The first diagnosis automatically becomes primary.
/// </summary>
public sealed class AddDiagnosisEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.AddDiagnosis, AddDiagnosisHandler.Handle)
            .WithName(EndpointName.AddDiagnosis)
            .WithTags(EndpointTag.Encounters)
            .Produces<DiagnosisResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}