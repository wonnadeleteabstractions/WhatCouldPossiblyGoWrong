using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.ResolveAllergy;

/// <summary>
///     Maps the endpoint: marks an allergy as resolved.
/// </summary>
public sealed class ResolveAllergyEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.ResolveAllergy, ResolveAllergyHandler.Handle)
            .WithName(EndpointName.ResolveAllergy)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}