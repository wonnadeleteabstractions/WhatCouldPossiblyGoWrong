using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RecordAllergy;

/// <summary>
///     Maps the endpoint: records an allergy in the patient's medical card.
/// </summary>
public sealed class RecordAllergyEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RecordAllergy, RecordAllergyHandler.Handle)
            .WithName(EndpointName.RecordAllergy)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<AllergyResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}