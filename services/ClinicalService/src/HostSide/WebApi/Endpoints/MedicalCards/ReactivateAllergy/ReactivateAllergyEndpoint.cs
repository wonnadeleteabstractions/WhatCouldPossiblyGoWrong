using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.ReactivateAllergy;

/// <summary>
///     Maps the endpoint: marks a resolved allergy as active again.
/// </summary>
public sealed class ReactivateAllergyEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ReactivateAllergy, ReactivateAllergyHandler.Handle)
            .WithName(EndpointName.ReactivateAllergy)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}