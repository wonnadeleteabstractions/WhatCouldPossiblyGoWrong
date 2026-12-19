using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RecordVaccination;

/// <summary>
///     Maps the endpoint: records an administered vaccination.
/// </summary>
public sealed class RecordVaccinationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RecordVaccination, RecordVaccinationHandler.Handle)
            .WithName(EndpointName.RecordVaccination)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<VaccinationResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor),
                nameof(UserRole.Nurse)));
    }
}